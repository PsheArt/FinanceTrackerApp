using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseTrackerApp.Models
{
    /// <summary>
    /// Режимы экспорта данных в CSV.
    /// </summary>
    public enum ExportMode
    {
        /// <summary>
        /// Группировка записей по категориям (сначала доходы, потом расходы, внутри — по алфавиту категорий).
        /// </summary>
        ByCategory,

        /// <summary>
        /// Группировка записей по дате (хронологический порядок, свежие — первыми).
        /// </summary>
        ByDate
    }
}
