using ExpenseTrackerApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseTrackerApp.Services
{
    public interface ICategoryService
    {
        List<Category> GetAvailableCategories(bool isIncome);
        void SaveCategories(List<Category> categories);
        void AddCustomCategory(string name, bool isIncome);
        void UpdateCustomCategory(int id, string newName);
        void DeleteCustomCategory(int id);
        void InitializeDefaultCategories();

        int GetExpenseCountByCategory(string categoryName);

        int GetIncomeCountByCategory(string categoryName);

        void DeleteExpensesByCategory(string categoryName);

        void DeleteIncomesByCategory(string categoryName);

        void UpdateCategoryName(string oldName, string newName, bool isIncome);

    }
}
