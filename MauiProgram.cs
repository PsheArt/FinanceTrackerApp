using CommunityToolkit.Maui;
using ExpenseTrackerApp.Data;
using ExpenseTrackerApp.Services;
using ExpenseTrackerApp.ViewModels;
using ExpenseTrackerApp.Views;
using SQLitePCL;

namespace ExpenseTrackerApp
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            Batteries_V2.Init();
            var builder = MauiApp.CreateBuilder();
            builder.UseMauiApp<App>().ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
            }).UseMauiCommunityToolkit();
            builder.Services.AddSingleton<FinanceDatabase>(sp =>
            {
                string dbPath = Path.Combine(FileSystem.AppDataDirectory, "expenses.db3");
                return new FinanceDatabase(dbPath);
            });
            builder.Services.AddSingleton<IFinanceService, FinanceService>();
            builder.Services.AddSingleton<INotificationService, NotificationService>();
            builder.Services.AddSingleton<IThemeService, ThemeService>();
            builder.Services.AddSingleton<IBudgetService, BudgetService>();
            builder.Services.AddSingleton<IExportService, ExportService>();
            builder.Services.AddSingleton<ICategoryService, CategoryService>();
            builder.Services.AddSingleton<IForecastService, ForecastService>();
            builder.Services.AddSingleton<IChartService, ChartService>();
            builder.Services.AddTransient<ForecastViewModel>();
            builder.Services.AddTransient<ExpensesViewModel>();
            builder.Services.AddTransient<BudgetPage>();
            builder.Services.AddTransient<BudgetViewModel>();
            builder.Services.AddTransient<IncomesViewModel>();
            builder.Services.AddTransient<SummaryViewModel>();

            builder.Services.AddTransient<BudgetPage>();
            builder.Services.AddTransient<ExpensesPage>();
            builder.Services.AddTransient<ForecastPage>();
            builder.Services.AddTransient<IncomesPage>();
            builder.Services.AddTransient<SummaryPage>();
            return builder.Build();
        }
    }
}