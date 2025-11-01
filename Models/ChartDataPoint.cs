using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseTrackerApp.Models
{
    public class ChartDataPoint
    {
        public string Period { get; set; } = string.Empty; // "янв 2025", "01–07 апр"
        public double Value { get; set; } // расходы
    }
}
