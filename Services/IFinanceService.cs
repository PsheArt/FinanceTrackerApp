using ExpenseTrackerApp.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseTrackerApp.Services
{
    public interface IFinanceService
    {
        ObservableCollection<Expense> GetExpenses();
        ObservableCollection<Income> GetIncomes();
        void SaveExpense(Expense e);
        void SaveIncome(Income i);
        void DeleteExpense(int id);
        void DeleteIncome(int id);
        decimal GetTotalExpenses(DateTime start, DateTime end);
        decimal GetTotalIncomes(DateTime start, DateTime end);
        decimal GetTotalExpensesByCategory(string category, DateTime start, DateTime end);
    }
}
