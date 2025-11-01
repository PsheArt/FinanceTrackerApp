using ExpenseTrackerApp.Models;
using ExpenseTrackerApp.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseTrackerApp.ViewModels
{
    public class ForecastViewModel : INotifyPropertyChanged
    {
        private readonly IForecastService _forecastService;
        private readonly INotificationService _notificationService;

        public ObservableCollection<CategoryForecast> Forecasts { get; private set; } = new();

        public ForecastViewModel(IForecastService forecastService, INotificationService notificationService)
        {
            _forecastService = forecastService;
            _notificationService = notificationService;
            _notificationService.DataChanged += OnDataChanged;
            LoadForecasts();
        }

        private void OnDataChanged() => LoadForecasts();

        private void LoadForecasts()
        {
            var forecasts = _forecastService.GetCategoryForecasts();
            Forecasts = new ObservableCollection<CategoryForecast>(forecasts);
            OnPropertyChanged(nameof(Forecasts));
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string? name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
