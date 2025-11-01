using ExpenseTrackerApp.Helpers;
using ExpenseTrackerApp.Models;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseTrackerApp.Data
{
    public class FinanceDatabase
    {
        private readonly string _dbPath;

        public FinanceDatabase(string dbPath)
        {
            if (string.IsNullOrEmpty(dbPath))
                throw new ArgumentException("DB path is null or empty", nameof(dbPath));
            _dbPath = dbPath;
            CreateTables();
        }

        private void CreateTables()
        {
            using var connection = new SqliteConnection($"Data Source={_dbPath}");
            connection.Open();

            var commandExpenses = connection.CreateCommand();
            commandExpenses.CommandText = @"
            CREATE TABLE IF NOT EXISTS Expenses (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Date TEXT NOT NULL,
                Amount REAL NOT NULL,
                Category TEXT NOT NULL,
                Description TEXT
            )";
            commandExpenses.ExecuteNonQuery();

            var commandIncomes = connection.CreateCommand();
            commandIncomes.CommandText = @"
            CREATE TABLE IF NOT EXISTS Incomes (
            Id INTEGER PRIMARY KEY AUTOINCREMENT, 
            Date TEXT, 
            Amount REAL, 
            Category TEXT, 
            Description TEXT
            )";
            commandIncomes.ExecuteNonQuery();

            var commandLimit = connection.CreateCommand();
            commandLimit.CommandText = @"
            CREATE TABLE IF NOT EXISTS BudgetLimits (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            Category TEXT NOT NULL,
            MonthlyLimit REAL NOT NULL,
            CreatedAt TEXT NOT NULL
            )";
            commandLimit.ExecuteNonQuery();

            var commandCategory = connection.CreateCommand();
            commandCategory.CommandText = @"
            CREATE TABLE IF NOT EXISTS Categories (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            Name TEXT NOT NULL,
            IsIncome INTEGER NOT NULL,
            IsCustom INTEGER NOT NULL,
            IsSelected INTEGER NOT NULL
            )";
            commandCategory.ExecuteNonQuery();
        }

        public ObservableCollection<Expense> GetExpenses() => LoadItems<Expense>("Expenses");
        public void SaveExpense(Expense e) => SaveItem(e, "Expenses");
        public void DeleteExpense(int id) => DeleteItem(id, "Expenses");

        public ObservableCollection<Income> GetIncomes() => LoadItems<Income>("Incomes");
        public void SaveIncome(Income i) => SaveItem(i, "Incomes");
        public void DeleteIncome(int id) => DeleteItem(id, "Incomes");

        private ObservableCollection<T> LoadItems<T>(string table) where T : Transaction, new()
        {
            var list = new ObservableCollection<T>();
            using var conn = new SqliteConnection($"Data Source={_dbPath}");
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = $"SELECT Id, Date, Amount, Category, Description FROM {table} ORDER BY Date DESC";
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                var amount = Convert.ToDecimal(reader.GetDouble(2));
                list.Add(new T
                {
                    Id = reader.GetInt32(0),
                    Date = DateTime.Parse(reader.GetString(1)),
                    Amount = amount,
                    Category = reader.GetString(3),
                    Description = reader.IsDBNull(4) ? "" : reader.GetString(4)
                });
            }
            return list;
        }

    
        public void SaveItem<T>(T item, string table) where T : Transaction
        {
            using var connection = new SqliteConnection($"Data Source={_dbPath}");
            connection.Open();

            if (item.Id == 0)
            {
                var command = connection.CreateCommand();
                command.CommandText = $"INSERT INTO {table}  (Date, Amount, Category, Description) VALUES ($date, $amount, $category, $description)";
                command.WithParameter("$date", item.Date.ToString("o"));
                command.WithParameter("$amount", item.Amount);
                command.WithParameter("$category", item.Category);
                command.WithParameter("$description", item.Description);
                command.ExecuteNonQuery();
            }
            else
            {
                var command = connection.CreateCommand();
                command.CommandText = $"UPDATE {table}  SET Date = $date, Amount = $amount, Category = $category, Description = $description WHERE Id = $id";
                command.WithParameter("$id", item.Id);
                command.WithParameter("$date", item.Date.ToString("o"));
                command.WithParameter("$amount", item.Amount);
                command.WithParameter("$category", item.Category);
                command.WithParameter("$description", item.Description);
                command.ExecuteNonQuery();
            }
        }

        private void DeleteItem(int id, string table)
        {
            using var conn = new SqliteConnection($"Data Source={_dbPath}");
            conn.Open();
            var command = conn.CreateCommand();
            command.CommandText = $"DELETE FROM {table} WHERE Id = $id";
            command.WithParameter("$id", id);
            command.ExecuteNonQuery();
        }
        public decimal GetTotalExpenses(DateTime start, DateTime end) => GetTotal("Expenses", start, end);
        public decimal GetTotalIncomes(DateTime start, DateTime end) => GetTotal("Incomes", start, end);

        private decimal GetTotal(string table, DateTime start, DateTime end)
        {
            using var conn = new SqliteConnection($"Data Source={_dbPath}");
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = $"SELECT SUM(Amount) FROM {table} WHERE Date BETWEEN $start AND $end";
            cmd.WithParameter("$start", start.ToString("o"));
            cmd.WithParameter("$end", end.ToString("o"));
            var result = cmd.ExecuteScalar();
            return result == DBNull.Value ? 0 : Convert.ToDecimal(Convert.ToDouble(result));
        }
        public List<BudgetLimit> GetBudgetLimits()
        {
            var list = new List<BudgetLimit>();
            using var conn = new SqliteConnection($"Data Source={_dbPath}");
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = $"SELECT Id, Category, MonthlyLimit, CreatedAt FROM BudgetLimits";
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new BudgetLimit
                {
                    Id = reader.GetInt32(0),
                    Category = reader.GetString(1),
                    MonthlyLimit = reader.GetDecimal(2),
                    CreatedAt = DateTime.Parse(reader.GetString(3))
                });
            }
            return list;
        }

        public void SaveBudgetLimit(BudgetLimit limit)
        {
            using var conn = new SqliteConnection($"Data Source={_dbPath}");
            conn.Open();
            if (limit.Id == 0)
            {
                var cmd = conn.CreateCommand();
                cmd.CommandText = @"INSERT INTO BudgetLimits (Category, MonthlyLimit, CreatedAt) VALUES ($cat, $limit, $date)";
                cmd.WithParameter("$cat", limit.Category);
                cmd.WithParameter("$limit", limit.MonthlyLimit);
                cmd.WithParameter("$date", limit.CreatedAt.ToString("o"));
                cmd.ExecuteNonQuery();
            }
            else
            {
                var cmd = conn.CreateCommand();
                cmd.CommandText = "UPDATE BudgetLimits SET Category = $cat, MonthlyLimit = $limit WHERE Id = $id";
                cmd.WithParameter("$id", limit.Id);
                cmd.WithParameter("$cat", limit.Category);
                cmd.WithParameter("$limit", limit.MonthlyLimit);
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteBudgetLimit(int id)
        {
            using var conn = new SqliteConnection($"Data Source={_dbPath}");
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM BudgetLimits WHERE Id = $id";
            cmd.WithParameter("$id", id);
            cmd.ExecuteNonQuery();
        }

        public decimal GetTotalExpensesByCategory(string category, DateTime start, DateTime end)
        {
            using var conn = new SqliteConnection($"Data Source={_dbPath}");
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT SUM(Amount) FROM Expenses WHERE Category = $cat AND Date BETWEEN $start AND $end";
            cmd.WithParameter("$cat", category);
            cmd.WithParameter("$start", start.ToString("o"));
            cmd.WithParameter("$end", end.ToString("o"));
            var result = cmd.ExecuteScalar();
            return result == DBNull.Value ? 0 : Convert.ToDecimal(Convert.ToDouble(result));
        }

        public List<Category> GetCategories(bool isIncome)
        {
            var list = new List<Category>();
            using var conn = new SqliteConnection($"Data Source={_dbPath}");
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT Id, Name, IsIncome, IsCustom, IsSelected FROM Categories WHERE IsIncome = $isIncome";
            cmd.WithParameter("$isIncome", isIncome);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Category
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    IsIncome = reader.GetBoolean(2),
                    IsCustom = reader.GetBoolean(3),
                    IsSelected = reader.GetBoolean(4)
                });
            }
            return list;
        }
        public void SaveCategory(Category category)
        {
            using var conn = new SqliteConnection($"Data Source={_dbPath}");
            conn.Open();
            if (category.Id == 0)
            {
                var cmd = conn.CreateCommand();
                cmd.CommandText = "INSERT INTO Categories (Name, IsIncome, IsCustom, IsSelected) VALUES ($name, $isIncome, $isCustom, $isSelected)";
                cmd.WithParameter("$name", category.Name);
                cmd.WithParameter("$isIncome", category.IsIncome);
                cmd.WithParameter("$isCustom", category.IsCustom);
                cmd.WithParameter("$isSelected", category.IsSelected);
                cmd.ExecuteNonQuery();
            }
            else
            {
                var cmd = conn.CreateCommand();
                cmd.CommandText = "UPDATE Categories SET Name = $name, IsSelected = $isSelected WHERE Id = $id";
                cmd.WithParameter("$id", category.Id);
                cmd.WithParameter("$name", category.Name);
                cmd.WithParameter("$isSelected", category.IsSelected);
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteCategory(int id)
        {
            using var conn = new SqliteConnection($"Data Source={_dbPath}");
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Categories WHERE Id = $id AND IsCustom = 1";
            cmd.WithParameter("$id", id); 
            cmd.ExecuteNonQuery();
        }

        public void DeleteExpensesByCategory(string categoryName)
        {
            using var conn = new SqliteConnection($"Data Source={_dbPath}");
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Expenses WHERE Category = $cat";
            cmd.WithParameter("$cat", categoryName);
            cmd.ExecuteNonQuery();
        }

        public void DeleteIncomesByCategory(string categoryName)
        {
            using var conn = new SqliteConnection($"Data Source={_dbPath}");
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Incomes WHERE Category = $cat";
            cmd.WithParameter("$cat", categoryName);
            cmd.ExecuteNonQuery();
        }

        public void UpdateCategoryNameInTransactions(string oldName, string newName, bool isIncome)
        {
            using var conn = new SqliteConnection($"Data Source={_dbPath}");
            conn.Open();
            var cmd = conn.CreateCommand();

            var table = isIncome ? "Incomes" : "Expenses";

            cmd.CommandText = $"UPDATE {table} SET Category = $newName WHERE Category = $oldName";
            cmd.WithParameter("$oldName", oldName);
            cmd.WithParameter("$newName", newName);
            cmd.ExecuteNonQuery();
        }
    }
}
