using CommunityToolkit.Maui.Views;
using ExpenseTrackerApp.Models;
using ExpenseTrackerApp.Services;
using ExpenseTrackerApp.ViewModels;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseTrackerApp.Views.Popups
{
    public class ManageCategoriesPopup : Popup
    {
        private readonly ICategoryService _categoryService;
        private readonly INotificationService _notificationService;
        private readonly bool _isIncome;
        private readonly ObservableCollection<CategoryItemViewModel> _categories;
        private readonly Entry _newCategoryEntry;
        private readonly ScrollView _scrollView;

        public ManageCategoriesPopup(ICategoryService categoryService, INotificationService notificationService, bool isIncome)
        {
            _categoryService = categoryService;
            _isIncome = isIncome;
            _notificationService = notificationService;

            var title = isIncome ? "Управление категориями доходов" : "Управление категориями расходов";

            var categories = _categoryService.GetAvailableCategories(isIncome);
            _categories = new ObservableCollection<CategoryItemViewModel>(
                categories.Select(c => new CategoryItemViewModel(c))
            );

            var categoriesList = new VerticalStackLayout { Spacing = 8, Padding = new Thickness(0, 0, 0, 16) };
            foreach (var item in _categories)
            {
                categoriesList.Children.Add(CreateCategoryRow(item));
            }

            _scrollView = new ScrollView { Content = categoriesList };

            _newCategoryEntry = new Entry { Placeholder = "Новая категория", Margin = new Thickness(0, 0, 0, 12) };

            var addButton = new Button
            {
                Text = "➕",
                FontSize = 14,
                WidthRequest = 44,
                HeightRequest = 44,
                CornerRadius = 22,
                BackgroundColor = Colors.Green,
                TextColor = Colors.White,
                Margin = new Thickness(0, 0, 0, 0)
            };
            addButton.Clicked += OnAddCustomCategoryClicked;

            var addLayout = new HorizontalStackLayout
            {
                Spacing = 8,
                Children = { _newCategoryEntry, addButton }
            };
            var saveButton = new Button
            {
                Text = "Сохранить",
                BackgroundColor = Colors.Blue,
                TextColor = Colors.White,
                CornerRadius = 8,
                Margin = new Thickness(0, 12, 0, 0),
                WidthRequest = 120
            };
            saveButton.Clicked += OnSaveClicked;

            var cancelButton = new Button
            {
                Text = "Отмена",
                BackgroundColor = Colors.Transparent,
                TextColor = Application.Current?.RequestedTheme == AppTheme.Dark ? Colors.LightGray : Colors.Gray,
                Margin = new Thickness(0, 8, 0, 0),
                WidthRequest = 120
            };
            cancelButton.Clicked += (s, e) => CloseAsync();

            var buttonLayout = new HorizontalStackLayout
            {
                Spacing = 12,
                HorizontalOptions = LayoutOptions.Center,
                Children = { cancelButton, saveButton }
            };

            var layout = new Grid
            {
                RowDefinitions = new RowDefinitionCollection
                {
                    new RowDefinition { Height = GridLength.Auto },
                    new RowDefinition { Height = new GridLength(1, GridUnitType.Star) }, 
                    new RowDefinition { Height = GridLength.Auto } 
                },
                Padding = 20
            };
            var titleLabel = new Label
            {
                Text = title,
                FontSize = 20,
                FontAttributes = FontAttributes.Bold,
                HorizontalOptions = LayoutOptions.Center
            };
            layout.Add(titleLabel, 0, 0);
            layout.Add(_scrollView, 0, 1);

            var bottomLayout = new VerticalStackLayout
            {
                Spacing = 12,
                Children =
                {
                    new Label { Text = "Добавить новую категорию:", FontAttributes = FontAttributes.Bold, Margin = new Thickness(0, 12, 0, 0) },
                    addLayout,
                    buttonLayout
                }
            };
            layout.Add(bottomLayout, 0, 2);

            Content = layout;
            Size = new Size(360, 650);
            Color = Application.Current?.RequestedTheme == AppTheme.Dark ? Colors.Black : Colors.White;
        }


        private View CreateCategoryRow(CategoryItemViewModel item)
        {
            var checkBox = new CheckBox { IsChecked = item.IsSelected };
            checkBox.CheckedChanged += (s, e) => item.IsSelected = e.Value;
            var nameLabel = new Label
            {
                Text = item.Name, 
                VerticalOptions = LayoutOptions.Center
            };


            var editButton = new Button
            {
                Text = "✏️",
                FontSize = 14,
                WidthRequest = 40,
                HeightRequest = 40,
                CornerRadius = 20,
                BackgroundColor = Colors.LightGray,
                TextColor = Colors.Black
            };

            var deleteButton = new Button
            {
                Text = "🗑️",
                FontSize = 14,
                WidthRequest = 40,
                HeightRequest = 40,
                CornerRadius = 20,
                BackgroundColor = Colors.LightGray,
                TextColor = Colors.Black
            };

            if (item.IsCustom)
            {
                editButton.Clicked += (s, e) => OnEditCategory(item);
                deleteButton.Clicked += (s, e) => OnDeleteCategory(item);
            }
            else
            {
                editButton.IsEnabled = false;
                deleteButton.IsEnabled = false;
                editButton.Opacity = 0.5;
                deleteButton.Opacity = 0.5;
            }

            var actionsLayout = new HorizontalStackLayout { Spacing = 4, Children = { editButton, deleteButton } };
            var typeIndicator = new Label
            {
                Text = item.IsCustom ? "👤" : "🔒",
                VerticalOptions = LayoutOptions.Center,
                HorizontalOptions = LayoutOptions.End,
                TextColor = item.IsCustom ? Colors.Blue : Colors.Gray
            };

            var row = new Grid
            {
                ColumnDefinitions = new ColumnDefinitionCollection
                {
                    new ColumnDefinition { Width = GridLength.Star },
                    new ColumnDefinition { Width = GridLength.Auto },
                    new ColumnDefinition { Width = GridLength.Auto }
                },
                Padding = new Thickness(0, 8),
                BindingContext = item
            };

            var checkboxAndName = new HorizontalStackLayout { Spacing = 12, Children = { checkBox, nameLabel } };
            row.Add(checkboxAndName, 0);
            row.Add(actionsLayout, 1);
            row.Add(typeIndicator, 2);
            item.Label = nameLabel;
            return row;
        }

        private async void OnEditCategory(CategoryItemViewModel item)
        {
            var newName = await Application.Current.MainPage.DisplayPromptAsync("Редактировать", "Новое название:", "OK", "Отмена", item.Name);
            if (!string.IsNullOrWhiteSpace(newName) && newName != item.Name)
            {
                var oldName = item.Name;
                _categoryService.UpdateCategoryName(oldName, newName, _isIncome);
                _categoryService.UpdateCustomCategory(item.Id, newName);

                item.Name = newName;
                if (item.Label != null)
                {
                    item.Label.Text = newName;
                }

                _notificationService?.NotifyDataChanged();
            }
        }

        private async void OnDeleteCategory(CategoryItemViewModel item)
        {
            var expenseCount = _categoryService.GetExpenseCountByCategory(item.Name);
            var incomeCount = _categoryService.GetIncomeCountByCategory(item.Name);
            var totalCount = expenseCount + incomeCount;

            string message;
            if (totalCount > 0)
            {
                message = $"Удалить категорию «{item.Name}»?\n\nБудут удалены все связанные записи ({totalCount} шт.).";
            }
            else
            {
                message = $"Удалить категорию «{item.Name}»?";
            }

            var confirmed = await Application.Current.MainPage.DisplayAlert("Подтверждение", message, "Да", "Нет");
            if (confirmed)
            {
                if (expenseCount > 0)
                    _categoryService.DeleteExpensesByCategory(item.Name);
                if (incomeCount > 0)
                    _categoryService.DeleteIncomesByCategory(item.Name);

                _categoryService.DeleteCustomCategory(item.Id);

                var layout = (VerticalStackLayout)_scrollView.Content;
                var rowToRemove = layout.Children.Cast<View>().FirstOrDefault(v =>
                    v is Grid grid && grid.BindingContext == item);
                if (rowToRemove != null)
                {
                    layout.Children.Remove(rowToRemove);
                }
                _categories.Remove(item);
            }
            _notificationService?.NotifyDataChanged();
        }


        private void OnAddCustomCategoryClicked(object sender, EventArgs e)
        {
            var name = _newCategoryEntry.Text?.Trim();
            if (string.IsNullOrWhiteSpace(name)) return;

            _categoryService.AddCustomCategory(name, _isIncome);
            var newCategory = _categoryService.GetAvailableCategories(_isIncome).Last(c => c.Name == name && c.IsCustom);
            var newItem = new CategoryItemViewModel(newCategory);
            _categories.Add(newItem);

            var layout = (VerticalStackLayout)_scrollView.Content;
            layout.Children.Add(CreateCategoryRow(newItem));
            _newCategoryEntry.Text = string.Empty;
        }


        private void OnSaveClicked(object sender, EventArgs e)
        {
            var categories = _categories.Select(vm => new Category
            {
                Id = vm.Id,
                Name = vm.Name,
                IsIncome = _isIncome,
                IsCustom = vm.IsCustom,
                IsSelected = vm.IsSelected
            }).ToList();

            _categoryService.SaveCategories(categories);
            CloseAsync();
            _notificationService?.NotifyDataChanged();
        }
    }
}
