using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseTrackerApp.Models
{
    public class FinanceSummary
    {
        public string Today { get; set; } = "0 ₽";
        public string Week { get; set; } = "0 ₽";
        public string Month { get; set; } = "0 ₽";
        public string Year { get; set; } = "0 ₽";
        public string CustomPeriod { get; set; } = "0 ₽";
        public string CustomPeriodTitle { get; set; } = "Выбранный период";
        public string AllTime { get; set; } = "0 ₽";
    }
}
