using ExpenseTrackerApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseTrackerApp.Services
{
    public class ChartService : IChartService
    {
        private readonly IFinanceService _financeService;

        public ChartService(IFinanceService financeService)
        {
            _financeService = financeService;
        }

        public List<ChartDataPoint> GetMonthlyData(int months = 6)
        {
            var now = DateTime.Now;
            var data = new List<ChartDataPoint>();

            for (int i = months - 1; i >= 0; i--)
            {
                var monthStart = new DateTime(now.Year, now.Month, 1).AddMonths(-i);
                var monthEnd = monthStart.AddMonths(1).AddTicks(-1);
                var amount = _financeService.GetTotalExpenses(monthStart, monthEnd);

                data.Add(new ChartDataPoint
                {
                    Period = monthStart.ToString("MMM yyyy"),
                    Value = (double)amount
                });
            }
            return data;
        }

        public List<ChartDataPoint> GetWeeklyData(int weeks = 8)
        {
            var now = DateTime.Now;
            var data = new List<ChartDataPoint>();

            var startOfWeek = now.AddDays(-(int)now.DayOfWeek + 1);
            if (now.DayOfWeek == DayOfWeek.Sunday) startOfWeek = now.AddDays(-6);

            for (int i = weeks - 1; i >= 0; i--)
            {
                var weekStart = startOfWeek.AddDays(-i * 7);
                var weekEnd = weekStart.AddDays(7).AddTicks(-1);
                var amount = _financeService.GetTotalExpenses(weekStart, weekEnd);

                data.Add(new ChartDataPoint
                {
                    Period = $"{weekStart:dd.MM}–{weekEnd:dd.MM}",
                    Value = (double)amount
                });
            }
            return data;
        }
    }
}
