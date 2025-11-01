using ExpenseTrackerApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseTrackerApp.Services
{
    public interface IExportService
    {
        Task<string?> ExportToCsvAsync(ExportMode mode);
    }
}
