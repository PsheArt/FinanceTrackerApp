using ExpenseTrackerApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseTrackerApp.Services
{
    public interface IChartService
    {
        List<ChartDataPoint> GetMonthlyData(int months = 6);
        List<ChartDataPoint> GetWeeklyData(int weeks = 8);
    }
}
