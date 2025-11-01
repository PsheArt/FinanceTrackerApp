using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseTrackerApp.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public bool IsIncome { get; set; } // true = доход, false = расход
        public bool IsCustom { get; set; } 
        public bool IsSelected { get; set; } 
    }
}
