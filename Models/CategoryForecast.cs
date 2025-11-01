using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseTrackerApp.Models
{
    public class CategoryForecast
    {
        public string Category { get; set; } = string.Empty;
        public decimal ForecastAmount { get; set; }
        public string Method { get; set; } = "Среднее"; 
    }
}
