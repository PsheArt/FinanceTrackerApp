using ExpenseTrackerApp.Data;
using ExpenseTrackerApp.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseTrackerApp.Services
{
    public class FinanceService : IFinanceService
    {
        private readonly FinanceDatabase _db;
        private readonly INotificationService _notificationService;

        public FinanceService(FinanceDatabase db, INotificationService notificationService)
        {
            _db = db;
            _notificationService = notificationService;
        }

        public ObservableCollection<Expense> GetExpenses() => _db.GetExpenses();
        public ObservableCollection<Income> GetIncomes() => _db.GetIncomes();
        public void SaveExpense(Expense e)
        {
            _db.SaveExpense(e);
            _notificationService.NotifyDataChanged(); 
        }

        public void DeleteExpense(int id)
        {
            _db.DeleteExpense(id);
            _notificationService.NotifyDataChanged();
        }

        public void SaveIncome(Income i)
        {
            _db.SaveIncome(i);
            _notificationService.NotifyDataChanged();
        }

        public void DeleteIncome(int id)
        {
            _db.DeleteIncome(id);
            _notificationService.NotifyDataChanged();
        }

        public decimal GetTotalExpenses(DateTime s, DateTime e) => _db.GetTotalExpenses(s, e);
        public decimal GetTotalIncomes(DateTime s, DateTime e) => _db.GetTotalIncomes(s, e);
        public decimal GetTotalExpensesByCategory(string category, DateTime start, DateTime end)
        {
            return _db.GetTotalExpensesByCategory(category, start, end);
        }
    }
}
