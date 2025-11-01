using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseTrackerApp.Services
{
    public interface INotificationService
    {
        event Action? DataChanged;
        void NotifyDataChanged();
    }
}
