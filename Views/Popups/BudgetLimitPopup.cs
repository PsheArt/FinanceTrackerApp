using CommunityToolkit.Maui.Views;
using ExpenseTrackerApp.Models;
using ExpenseTrackerApp.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseTrackerApp.Views.Popups
{
    public class BudgetLimitPopup : Popup
    {
        private readonly Action<BudgetLimitFormModel> _onSaved;
        private readonly Action _onCancelled;
        private readonly Entry _limitEntry;
        private readonly Picker _categoryPicker;
        private readonly ICategoryService _categoryService;

        public BudgetLimitPopup(Action<BudgetLimitFormModel> onSaved, Action onCancelled, ICategoryService categoryService, BudgetLimitFormModel? existingData = null)
        {
            _onSaved = onSaved;
            _onCancelled = onCancelled;
            _categoryService = categoryService;

            var categories = _categoryService.GetAvailableCategories(isIncome: false).Where(c => c.IsSelected).Select(c => c.Name).OrderBy(name => name) .ToList();

            _categoryPicker = new Picker { Title = "Категория" };
            foreach (var cat in categories) _categoryPicker.Items.Add(cat);

            if (existingData?.Category != null)
            {
                var idx = categories.IndexOf(existingData.Category);
                if (idx >= 0) _categoryPicker.SelectedIndex = idx;
            }
            _limitEntry = new Entry { Keyboard = Keyboard.Numeric, Placeholder = "Лимит в ₽" };
            if (existingData != null)
                _limitEntry.Text = existingData.MonthlyLimit.ToString("F0");

            var saveButton = new Button
            {
                Text = existingData == null ? "Добавить" : "Сохранить",
                BackgroundColor = Colors.Purple,
                TextColor = Colors.White,
                CornerRadius = 8
            };
            saveButton.Clicked += OnSaveClicked;

            var cancelButton = new Button
            {
                Text = "Отмена",
                BackgroundColor = Colors.Transparent,
                TextColor = Application.Current?.RequestedTheme == AppTheme.Dark ? Colors.LightGray : Colors.Gray
            };
            cancelButton.Clicked += OnCancelClicked;

            var layout = new VerticalStackLayout
            {
                Padding = 20,
                Spacing = 16,
                Children =
            {
                new Label { Text = existingData == null ? "Новый лимит" : "Редактировать лимит", FontSize = 20, FontAttributes = FontAttributes.Bold, HorizontalOptions = LayoutOptions.Center },
                new Label { Text = "Категория", FontAttributes = FontAttributes.Bold },
                _categoryPicker,
                new Label { Text = "Месячный лимит", FontAttributes = FontAttributes.Bold },
                _limitEntry,
                new HorizontalStackLayout
                {
                    Spacing = 12,
                    HorizontalOptions = LayoutOptions.Center,
                    Children = { cancelButton, saveButton }
                }
            }
            };

            Content = new ScrollView { Content = layout };
            Size = new Size(340, 400);
            Color = Application.Current?.RequestedTheme == AppTheme.Dark ? Colors.Black : Colors.White;
        }

        private async void OnSaveClicked(object sender, EventArgs e)
        {
            if (_categoryPicker.SelectedIndex < 0)
            {
                await ShowAlert("Ошибка", "Выберите категорию.");
                return;
            }

            if (!decimal.TryParse(_limitEntry.Text, out var limit) || limit <= 0)
            {
                await ShowAlert("Ошибка", "Введите корректный лимит.");
                return;
            }

            var model = new BudgetLimitFormModel
            {
                Id = null,
                Category = _categoryPicker.Items[_categoryPicker.SelectedIndex],
                MonthlyLimit = limit
            };

            _onSaved(model);
            await CloseAsync();
        }

        private async void OnCancelClicked(object sender, EventArgs e)
        {
            _onCancelled();
            await CloseAsync();
        }

        private async Task ShowAlert(string title, string message)
        {
            var mainPage = Application.Current?.MainPage;
            if (mainPage != null)
                await mainPage.DisplayAlert(title, message, "OK");
        }
    }
}
