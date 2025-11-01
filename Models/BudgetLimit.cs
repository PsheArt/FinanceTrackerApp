using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseTrackerApp.Models
{
    public class BudgetLimit
    {
        public int Id { get; set; }
        public string Category { get; set; } = string.Empty; // "Еда", "Транспорт"
        public decimal MonthlyLimit { get; set; } // 15000
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
