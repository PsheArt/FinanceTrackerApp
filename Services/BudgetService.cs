using ExpenseTrackerApp.Data;
using ExpenseTrackerApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseTrackerApp.Services
{
    public class BudgetService : IBudgetService
    {
        private readonly FinanceDatabase _db;
        private readonly IFinanceService _financeService;

        public BudgetService(FinanceDatabase db, IFinanceService financeService)
        {
            _db = db;
            _financeService = financeService;
        }

        public List<BudgetLimit> GetLimits() => _db.GetBudgetLimits();
        public void SaveLimit(BudgetLimit limit) => _db.SaveBudgetLimit(limit);
        public void DeleteLimit(int id) => _db.DeleteBudgetLimit(id);

        public Dictionary<string, (decimal Spent, decimal Limit)> GetLimitsWithSpent(DateTime monthStart, DateTime monthEnd)
        {
            var limits = _db.GetBudgetLimits().ToDictionary(l => l.Category, l => l.MonthlyLimit);
            var result = new Dictionary<string, (decimal, decimal)>();

            foreach (var kvp in limits)
            {
                var category = kvp.Key;
                var limit = kvp.Value;
                var spent = _financeService.GetTotalExpensesByCategory(category, monthStart, monthEnd);
                result[category] = (spent, limit);
            }

            return result;
        }
    }
}
