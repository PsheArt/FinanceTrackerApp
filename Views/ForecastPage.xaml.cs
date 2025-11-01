using ExpenseTrackerApp.ViewModels;

namespace ExpenseTrackerApp.Views;

public partial class ForecastPage : ContentPage
{
    public ForecastPage(ForecastViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}