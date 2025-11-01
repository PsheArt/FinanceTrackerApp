using ExpenseTrackerApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseTrackerApp.Services
{
    public class ForecastService : IForecastService
    {
        private readonly IFinanceService _financeService;

        public ForecastService(IFinanceService financeService)
        {
            _financeService = financeService;
        }

        public List<CategoryForecast> GetCategoryForecasts(int monthsHistory = 6)
        {
            var now = DateTime.Now;
            var categories = GetExpenseCategories();

            var forecasts = new List<CategoryForecast>();

            foreach (var category in categories)
            {
                var monthlyData = GetMonthlyExpenses(category, monthsHistory);
                var forecast = CalculateForecast(monthlyData);
                forecasts.Add(new CategoryForecast
                {
                    Category = category,
                    ForecastAmount = forecast.amount,
                    Method = forecast.method
                });
            }

            return forecasts.OrderBy(f => f.Category).ToList();
        }

        private string[] GetExpenseCategories()
        {
            var expenses = _financeService.GetExpenses();
            return expenses
                .Where(e => !string.IsNullOrWhiteSpace(e.Category))
                .Select(e => e.Category)
                .Distinct()
                .ToArray();
        }

        private List<(DateTime month, decimal amount)> GetMonthlyExpenses(string category, int monthsHistory)
        {
            var now = DateTime.Now;
            var data = new List<(DateTime, decimal)>();
            for (int i = monthsHistory - 1; i >= 0; i--)
            {
                var monthStart = new DateTime(now.Year, now.Month, 1).AddMonths(-i);
                var monthEnd = monthStart.AddMonths(1).AddTicks(-1);

                var amount = _financeService.GetTotalExpensesByCategory(category, monthStart, monthEnd);
                data.Add((monthStart, amount));
            }

            return data;
        }

        private (decimal amount, string method) CalculateForecast(List<(DateTime month, decimal amount)> data)
        {
            // Убираем нулевые значения в конце (если текущий месяц ещё не завершён)
            // Но оставляем 0 для пустых месяцев в середине

            if (data.Count == 0)
                return (0, "Нет данных");

            // Если данных < 3 — используем последнее ненулевое или среднее
            if (data.Count < 3)
            {
                for (int i = data.Count - 1; i >= 0; i--)
                {
                    if (data[i].amount > 0)
                        return (data[i].amount, "Последнее");
                }
                // Если все нули — среднее
                var avg = data.Average(d => d.amount);
                return (avg, "Среднее");
            }

            // Проверяем корреляцию
            var x = Enumerable.Range(0, data.Count).Select(i => (double)i).ToArray();
            var y = data.Select(d => (double)d.amount).ToArray();

            var r = PearsonCorrelation(x, y);

            if (Math.Abs(r) >= 0.6)
            {
                // Линейная регрессия
                var (slope, intercept) = LinearRegression(x, y);
                var nextX = data.Count; // следующий месяц
                var forecast = slope * nextX + intercept;
                return ((decimal)Math.Max(0, forecast), "Регрессия");
            }
            else
            {
                // Среднее за последние 3 месяца
                var last3 = data.TakeLast(3).ToList();
                var avg = last3.Average(d => d.amount);
                return ((decimal)avg, "Среднее");
            }
        }

        // Коэффициент корреляции Пирсона
        private double PearsonCorrelation(double[] x, double[] y)
        {
            if (x.Length != y.Length || x.Length == 0) return 0;

            var n = x.Length;
            var sumX = x.Sum();
            var sumY = y.Sum();
            var sumXY = x.Zip(y, (a, b) => a * b).Sum();
            var sumX2 = x.Sum(a => a * a);
            var sumY2 = y.Sum(a => a * a);

            var numerator = n * sumXY - sumX * sumY;
            var denominator = Math.Sqrt((n * sumX2 - sumX * sumX) * (n * sumY2 - sumY * sumY));

            if (Math.Abs(denominator) < 1e-10) return 0;
            return numerator / denominator;
        }
        private (double slope, double intercept) LinearRegression(double[] x, double[] y)
        {
            if (x.Length != y.Length || x.Length == 0) return (0, 0);

            var n = x.Length;
            var sumX = x.Sum();
            var sumY = y.Sum();
            var sumXY = x.Zip(y, (a, b) => a * b).Sum();
            var sumX2 = x.Sum(a => a * a);

            var denominator = n * sumX2 - sumX * sumX;
            if (Math.Abs(denominator) < 1e-10) return (0, sumY / n);

            var slope = (n * sumXY - sumX * sumY) / denominator;
            var intercept = (sumY - slope * sumX) / n;

            return (slope, intercept);
        }
    }
}
