using ExpenseTrackerApp.Services;

namespace ExpenseTrackerApp.Views
{
    public partial class AppShell : Shell
    {
        private readonly IThemeService _themeService;

        public AppShell(IThemeService themeService)
        {
            InitializeComponent();
            _themeService = themeService;
        }

        private void OnThemeToggleClicked(object sender, ToggledEventArgs e)
        {
            _themeService?.SetTheme(e.Value);
        }
    }
}
