using ExpenseTrackerApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseTrackerApp.Services
{
    public interface IBudgetService
    {
        List<BudgetLimit> GetLimits();
        void SaveLimit(BudgetLimit limit);
        void DeleteLimit(int id);
        Dictionary<string, (decimal Spent, decimal Limit)> GetLimitsWithSpent(DateTime monthStart, DateTime monthEnd);
    }
}
