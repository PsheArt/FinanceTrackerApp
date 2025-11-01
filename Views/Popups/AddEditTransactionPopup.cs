using CommunityToolkit.Maui.Views;
using ExpenseTrackerApp.Converters;
using ExpenseTrackerApp.Models;
using ExpenseTrackerApp.Services;
using ExpenseTrackerApp.ViewModels;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseTrackerApp.Views.Popups
{
    public class AddEditTransactionPopup : Popup
    {
        private readonly AddEditTransactionViewModel _vm;
        private readonly Entry _amountEntry;
        private readonly Button _saveButton;

        public AddEditTransactionPopup(bool isIncome, Action<TransactionFormData> onSaved, Action onCancelled, ICategoryService categoryService, TransactionFormData? existingData = null)
        {
            _vm = new AddEditTransactionViewModel(isIncome, onSaved, onCancelled, categoryService, existingData);
            _vm.SaveRequested += async () => await CloseAsync();
            _vm.CancelRequested += async () => await CloseAsync();

            var titleLabel = new Label { FontSize = 20, FontAttributes = FontAttributes.Bold };
            titleLabel.SetBinding(Label.TextProperty, new Binding("DisplayTitle", source: _vm, converter: new DisplayTitleConverter()));

            var datePicker = new DatePicker();
            datePicker.SetBinding(DatePicker.DateProperty, new Binding(nameof(_vm.Date), source: _vm));

            _amountEntry = new Entry { Keyboard = Keyboard.Numeric, Placeholder = "Сумма" };
            _amountEntry.SetBinding(Entry.TextProperty, new Binding(nameof(_vm.AmountText), source: _vm));

            var categoryPicker = new Picker();
            categoryPicker.SetBinding(Picker.ItemsSourceProperty, new Binding(nameof(_vm.Categories), source: _vm));
            categoryPicker.SetBinding(Picker.SelectedItemProperty, new Binding(nameof(_vm.Category), source: _vm));

            var descriptionEditor = new Editor { AutoSize = EditorAutoSizeOption.TextChanges };
            descriptionEditor.SetBinding(Editor.TextProperty, new Binding(nameof(_vm.Description), source: _vm));

            _saveButton = new Button
            {
                FontAttributes = FontAttributes.Bold,
                CornerRadius = 8,
                BackgroundColor = isIncome ? Colors.Green : Colors.Orange,
                TextColor = Colors.White
            };
            _saveButton.SetBinding(Button.TextProperty, new Binding(nameof(_vm.SaveButtonText), source: _vm));
            _saveButton.Clicked += (s, e) => _vm.Save();

            var cancelButton = new Button
            {
                Text = "Отмена", BackgroundColor = Colors.Transparent, TextColor = Application.Current?.RequestedTheme == AppTheme.Dark
              ? Colors.LightGray
              : Colors.Gray
            };
            cancelButton.Clicked += (s, e) => _vm.Cancel();

            _vm.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == nameof(_vm.AmountValid) || e.PropertyName == nameof(_vm.Category))
                {
                    _saveButton.IsEnabled = _vm.AmountValid && !string.IsNullOrWhiteSpace(_vm.Category);
                }
            };

            var layout = new VerticalStackLayout
            {
                Padding = 20,
                Spacing = 16,
                Children =
                {
                    new Label { Text = _vm.Id.HasValue ? $"Редактировать {_vm.DisplayTitle.ToLower()}" : $"Новый {_vm.DisplayTitle.ToLower()}", FontSize = 20, FontAttributes = FontAttributes.Bold, HorizontalOptions = LayoutOptions.Center },
                    new Label { Text = "Дата", FontAttributes = FontAttributes.Bold },
                    datePicker,
                    new Label { Text = "Сумма", FontAttributes = FontAttributes.Bold },
                    _amountEntry,
                    new Label { Text = "Категория", FontAttributes = FontAttributes.Bold },
                    categoryPicker,
                    new Label { Text = "Описание", FontAttributes = FontAttributes.Bold },
                    descriptionEditor,
                    new HorizontalStackLayout
                    {
                        Spacing = 12,
                        HorizontalOptions = LayoutOptions.Center,
                        Children = { cancelButton, _saveButton }
                    }
                }
            };
            _amountEntry = new Entry
            {
                Keyboard = Keyboard.Numeric,
                Placeholder = "Сумма"
            };
            _amountEntry.SetBinding(Entry.TextProperty, new Binding(nameof(_vm.AmountText), source: _vm));

            Content = new ScrollView { Content = layout };
            Size = new Size(340, 500);
            Color = Application.Current?.RequestedTheme == AppTheme.Dark ? Colors.Black : Colors.White;
        }

    }
}
