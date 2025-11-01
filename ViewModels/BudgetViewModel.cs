using CommunityToolkit.Maui.Views;
using ExpenseTrackerApp.Models;
using ExpenseTrackerApp.Services;
using ExpenseTrackerApp.Views.Popups;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseTrackerApp.ViewModels
{
    public class BudgetViewModel : INotifyPropertyChanged
    {
        private readonly IBudgetService _budgetService;
        private readonly IFinanceService _financeService;
        private readonly INotificationService _notificationService;
        private readonly ICategoryService _categoryService;

        private string _currentMonthTitle;
        public string CurrentMonthTitle
        {
            get => _currentMonthTitle;
            private set { _currentMonthTitle = value; }
        }

        public ObservableCollection<BudgetItemViewModel> Limits { get; private set; } = new();

        public BudgetViewModel(IBudgetService budgetService, IFinanceService financeService, INotificationService notificationService, ICategoryService categoryService)
        {
            _budgetService = budgetService;
            _financeService = financeService;
            _notificationService = notificationService;
            _notificationService.DataChanged += OnDataChanged;
            _categoryService = categoryService;
            LoadLimits();
        }

        public async Task AddLimit()
        {
            var popup = new BudgetLimitPopup(
        onSaved: (model) =>
        {
            _budgetService.SaveLimit(new BudgetLimit
            {
                Category = model.Category,
                MonthlyLimit = model.MonthlyLimit
            });
            LoadLimits();
        },
        onCancelled: () => { },
        categoryService: _categoryService
    );
            await Shell.Current.ShowPopupAsync(popup);
        }



        public async Task EditLimit(BudgetItemViewModel item)
        {
            var existing = _budgetService.GetLimits().FirstOrDefault(l => l.Category == item.Category);
            if (existing == null) return;

            var popup = new BudgetLimitPopup(
                onSaved: (model) =>
                {
                    _budgetService.SaveLimit(new BudgetLimit
                    {
                        Id = existing.Id,
                        Category = model.Category,
                        MonthlyLimit = model.MonthlyLimit
                    });
                    LoadLimits();
                },
                onCancelled: () => { },
                categoryService: _categoryService, 
                existingData: new BudgetLimitFormModel
                {
                    Id = existing.Id,
                    Category = existing.Category,
                    MonthlyLimit = existing.MonthlyLimit
                }
            );
            await Shell.Current.ShowPopupAsync(popup);
        }

        public async Task DeleteLimit(string category)
        {
            var confirmed = await Shell.Current.DisplayAlert("Удалить?", $"Удалить лимит для «{category}»?", "Да", "Нет");
            if (confirmed)
            {
                var limit = _budgetService.GetLimits().FirstOrDefault(l => l.Category == category);
                if (limit != null)
                {
                    _budgetService.DeleteLimit(limit.Id);
                    LoadLimits();
                }
            }
        }

        private void LoadLimits()
        {
            var now = DateTime.Now;
            var monthStart = new DateTime(now.Year, now.Month, 1);
            var monthEnd = monthStart.AddMonths(1).AddTicks(-1);

            var limits = _budgetService.GetLimitsWithSpent(monthStart, monthEnd);
            CurrentMonthTitle = $"Лимиты на {GetMonthName(now.Month)} {now.Year}";

            Limits = new ObservableCollection<BudgetItemViewModel>(
                limits.Select(kvp =>
                {
                    var (spent, limit) = kvp.Value;
                    return new BudgetItemViewModel
                    {
                        Category = kvp.Key,
                        Limit = limit,
                        Spent = spent,
                        Progress = limit > 0 ? Math.Min(1.0, (double)(spent / limit)) : 0.0,
                        DisplayText = $"{spent:F0} / {limit:F0} ₽"
                    };
                }).ToList()
            );

            OnPropertyChanged(nameof(Limits));
        }
        private void OnDataChanged() => LoadLimits(); 
        public void Dispose()
        {
            _notificationService.DataChanged -= OnDataChanged;
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string? name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        private static string GetMonthName(int month)
        {
            return month switch
            {
                1 => "январь",
                2 => "февраль",
                3 => "март",
                4 => "апрель",
                5 => "май",
                6 => "июнь",
                7 => "июль",
                8 => "август",
                9 => "сентябрь",
                10 => "октябрь",
                11 => "ноябрь",
                12 => "декабрь",
                _ => "неизвестно"
            };
        }

    }

    public class BudgetItemViewModel
    {
        public string Category { get; set; } = string.Empty;
        public decimal Limit { get; set; }
        public decimal Spent { get; set; }
        public double Progress { get; set; }
        public string DisplayText { get; set; } = string.Empty;
    }
}
