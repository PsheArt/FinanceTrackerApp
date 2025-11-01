using ExpenseTrackerApp.Data;
using ExpenseTrackerApp.Services;
using ExpenseTrackerApp.Views;

namespace ExpenseTrackerApp
{
    public partial class App : Application
    {
        IThemeService _themeService;
        public App(IThemeService themeService)
        {
            InitializeComponent();
            _themeService = themeService;
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell(_themeService));
        }

    }
}