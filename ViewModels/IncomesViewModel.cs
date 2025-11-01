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
    public class IncomesViewModel : INotifyPropertyChanged
    {
        private readonly IFinanceService _financeService;
        private readonly ICategoryService _categoryService;
        private readonly INotificationService _notificationService;
        public ObservableCollection<Income> Incomes { get; private set; } = new();

        public IncomesViewModel(IFinanceService financeService, ICategoryService categoryService, INotificationService notificationService)
        {
            _financeService = financeService;
            _categoryService = categoryService;
            _notificationService = notificationService;
            LoadIncomes();
            _notificationService.DataChanged += OnDataChanged;
        }

        public void LoadIncomes()
        {
            var list = _financeService.GetIncomes();
            Incomes = new ObservableCollection<Income>(list);
            OnPropertyChanged(nameof(Incomes));
        }

        public async Task AddIncomeAsync()
        {
            var formData = await ShowPopupAsync(isIncome: true);
            if (formData != null)
            {
                var income = new Income
                {
                    Id = formData.Id ?? 0,
                    Date = formData.Date,
                    Amount = formData.Amount,
                    Category = formData.Category,
                    Description = formData.Description
                };
                _financeService.SaveIncome(income);
                LoadIncomes();
            }
        }

        public async Task EditIncomeAsync(Income income)
        {
            var formData = await ShowPopupAsync(true, new TransactionFormData
            {
                Id = income.Id,
                IsIncome = true,
                Date = income.Date,
                Amount = income.Amount,
                Category = income.Category,
                Description = income.Description
            });

            if (formData != null)
            {
                var updated = new Income
                {
                    Id = formData.Id ?? income.Id,
                    Date = formData.Date,
                    Amount = formData.Amount,
                    Category = formData.Category,
                    Description = formData.Description
                };
                _financeService.SaveIncome(updated);
                LoadIncomes();
            }
        }

        public async Task DeleteIncomeAsync(int id)
        {
            var confirmed = await Shell.Current.DisplayAlert("Удалить?", "Вы уверены?", "Да", "Нет");
            if (confirmed)
            {
                _financeService.DeleteIncome(id);
                LoadIncomes();
            }
        }
        public void Dispose()
        {
            _notificationService.DataChanged -= OnDataChanged;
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
        private void OnDataChanged() => LoadIncomes(); 

        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string? name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
