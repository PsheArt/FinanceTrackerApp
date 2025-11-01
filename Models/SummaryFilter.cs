using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace ExpenseTrackerApp.Models;

public class SummaryFilter
{
    public string? SelectedCategory { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }

    public bool IsEmpty => string.IsNullOrEmpty(SelectedCategory) && StartDate == null && EndDate == null;

    public void Reset()
    {
        SelectedCategory = null;
        StartDate = null;
        EndDate = null;
    }
}
