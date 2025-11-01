using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseTrackerApp.Services
{
    public class NotificationService : INotificationService
    {
        public event Action? DataChanged;
        public void NotifyDataChanged() => DataChanged?.Invoke();
    }
}
