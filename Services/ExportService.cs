using ExpenseTrackerApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseTrackerApp.Services
{
    public class ExportService : IExportService
    {
        private readonly IFinanceService _financeService;

        public ExportService(IFinanceService financeService)
        {
            _financeService = financeService;
        }

        public async Task<string?> ExportToCsvAsync(ExportMode mode)
        {
            var expenses = _financeService.GetExpenses().ToList();
            var incomes = _financeService.GetIncomes().ToList();

            var csv = new StringBuilder();
            csv.AppendLine("Тип,Категория,Сумма,Дата,Описание");

            if (mode == ExportMode.ByCategory)
            {
                var allTransactions = incomes.Select(i => new { Type = "Доход", i.Category, i.Amount, i.Date, i.Description })
                    .Concat(expenses.Select(e => new { Type = "Расход", e.Category, e.Amount, e.Date, e.Description }))
                    .OrderBy(t => t.Type)
                    .ThenBy(t => t.Category)
                    .ThenByDescending(t => t.Date);

                foreach (var t in allTransactions)
                {
                    csv.AppendLine($"\"{t.Type}\",\"{t.Category}\",\"{t.Amount:F2}\",\"{t.Date:yyyy-MM-dd}\",\"{t.Description}\"");
                }
            }
            else
            {
                var allTransactions = incomes.Select(i => new { Type = "Доход", i.Category, i.Amount, i.Date, i.Description })
                    .Concat(expenses.Select(e => new { Type = "Расход", e.Category, e.Amount, e.Date, e.Description }))
                    .OrderByDescending(t => t.Date)
                    .ThenBy(t => t.Type);

                foreach (var t in allTransactions)
                {
                    csv.AppendLine($"\"{t.Type}\",\"{t.Category}\",\"{t.Amount:F2}\",\"{t.Date:yyyy-MM-dd}\",\"{t.Description}\"");
                }
            }

            var fileName = $"finance_export_{DateTime.Now:yyyyMMdd_HHmm}.csv";
            var filePath = Path.Combine(FileSystem.CacheDirectory, fileName);

            await File.WriteAllTextAsync(filePath, csv.ToString(), Encoding.UTF8);
            try
            {
                var publicPath = Path.Combine(FileSystem.AppDataDirectory, fileName);
                File.Copy(filePath, publicPath, overwrite: true);
                return publicPath;
            }
            catch
            {
                return filePath;
            }
        }
    }
}
