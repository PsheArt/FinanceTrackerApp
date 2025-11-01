using ExpenseTrackerApp.Data;
using ExpenseTrackerApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseTrackerApp.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly FinanceDatabase _db;
        private static readonly string[] DefaultExpenseCategories = { "Еда", "Транспорт", "Развлечения", "Одежда", "Здоровье", "Другое" };
        private static readonly string[] DefaultIncomeCategories = { "Зарплата", "Подарок", "Возврат", "Инвестиции", "Другое" };

        public CategoryService(FinanceDatabase db)
        {
            _db = db;
            InitializeDefaultCategories();
        }

        public void InitializeDefaultCategories()
        {
            var hasExpenses = _db.GetCategories(isIncome: false).Any();
            var hasIncomes = _db.GetCategories(isIncome: true).Any();

            if (!hasExpenses)
            {
                foreach (var name in DefaultExpenseCategories)
                    _db.SaveCategory(new Category { Name = name, IsIncome = false, IsCustom = false, IsSelected = true });
            }
            if (!hasIncomes)
            {
                foreach (var name in DefaultIncomeCategories)
                    _db.SaveCategory(new Category { Name = name, IsIncome = true, IsCustom = false, IsSelected = true });
            }
        }

        public List<Category> GetAvailableCategories(bool isIncome)
        {
            return _db.GetCategories(isIncome);
        }

        public void SaveCategories(List<Category> categories)
        {
            foreach (var cat in categories)
                _db.SaveCategory(cat);
        }

        public void AddCustomCategory(string name, bool isIncome)
        {
            _db.SaveCategory(new Category { Name = name, IsIncome = isIncome, IsCustom = true, IsSelected = true });
        }

        public void UpdateCustomCategory(int id, string newName)
        {
            var existing = _db.GetCategories(isIncome: false).Concat(_db.GetCategories(isIncome: true)).FirstOrDefault(c => c.Id == id);
            if (existing != null && existing.IsCustom)
            {
                existing.Name = newName;
                _db.SaveCategory(existing);
            }
        }

        public int GetExpenseCountByCategory(string categoryName)
        {
            return _db.GetExpenses().Count(e => e.Category == categoryName);
        }

        public int GetIncomeCountByCategory(string categoryName)
        {
            return _db.GetIncomes().Count(i => i.Category == categoryName);
        }

        public void DeleteExpensesByCategory(string categoryName)
        {
            _db.DeleteExpensesByCategory(categoryName);
        }

        public void DeleteIncomesByCategory(string categoryName)
        {
            _db.DeleteIncomesByCategory(categoryName);
        }

        public void DeleteCustomCategory(int id)
        {
            _db.DeleteCategory(id);
        }
        public void UpdateCategoryName(string oldName, string newName, bool isIncome)
        {
            _db.UpdateCategoryNameInTransactions(oldName, newName, isIncome);
        }
    }
}
