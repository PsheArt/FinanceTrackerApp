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
    public class ExpensesViewModel : INotifyPropertyChanged
    {
        private readonly IFinanceService _financeService;
        private readonly ICategoryService _categoryService;
        private readonly INotificationService _notificationService;

        public ObservableCollection<Expense> Expenses { get; private set; } = new();

        public ExpensesViewModel(IFinanceService financeService, ICategoryService categoryService, INotificationService notificationService)
        {
            _financeService = financeService;
            _categoryService = categoryService;
            _notificationService = notificationService;
            LoadExpenses();
            _notificationService.DataChanged += OnDataChanged;
        }

        public void LoadExpenses()
        {
            var list = _financeService.GetExpenses();
            Expenses = new ObservableCollection<Expense>(list);
            OnPropertyChanged(nameof(Expenses));
        }

        public async Task AddExpenseAsync()
        {
            var formData = await ShowPopupAsync(isIncome: false);
            if (formData != null)
            {
                var expense = new Expense
                {
                    Id = formData.Id ?? 0,
                    Date = formData.Date,
                    Amount = formData.Amount,
                    Category = formData.Category,
                    Description = formData.Description
                };
                _financeService.SaveExpense(expense);
                LoadExpenses();
            }
        }

        public async Task EditExpenseAsync(Expense expense)
        {
            var formData = await ShowPopupAsync(false, new TransactionFormData
            {
                Id = expense.Id,
                IsIncome = false,
                Date = expense.Date,
                Amount = expense.Amount,
                Category = expense.Category,
                Description = expense.Description
            });

            if (formData != null)
            {
                var updated = new Expense
                {
                    Id = formData.Id ?? expense.Id,
                    Date = formData.Date,
                    Amount = formData.Amount,
                    Category = formData.Category,
                    Description = formData.Description
                };
                _financeService.SaveExpense(updated);
                LoadExpenses();
            }
        }

        public async Task DeleteExpenseAsync(int id)
        {
            var confirmed = await Shell.Current.DisplayAlert("Удалить?", "Вы уверены?", "Да", "Нет");
            if (confirmed)
            {
                _financeService.DeleteExpense(id);
                LoadExpenses();
            }
        }

        private Task<TransactionFormData?> ShowPopupAsync(bool isIncome, TransactionFormData? initial = null)
        {
            var tcs = new TaskCompletionSource<TransactionFormData?>();
            var popup = new AddEditTransactionPopup(isIncome,
                onSaved: (data) => tcs.SetResult(data),
                onCancelled: () => tcs.SetResult(null),
                categoryService: _categoryService,
                existingData: initial);
            _ = Shell.Current.ShowPopupAsync(popup);

            return tcs.Task;
        }
        private void OnDataChanged() => LoadExpenses();
        public void Dispose()
        {
            _notificationService.DataChanged -= OnDataChanged;
        }
        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string? name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}