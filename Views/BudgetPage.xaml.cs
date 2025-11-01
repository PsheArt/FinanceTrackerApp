using CommunityToolkit.Maui.Views;
using ExpenseTrackerApp.ViewModels;
using ExpenseTrackerApp.Views.Popups;

namespace ExpenseTrackerApp.Views;

public partial class BudgetPage : ContentPage
{
    private readonly BudgetViewModel _viewModel;

    public BudgetPage(BudgetViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    private async void OnAddClicked(object sender, EventArgs e) => await _viewModel.AddLimit();
    private async void OnEditClicked(object sender, EventArgs e)
    {
        if (sender is Button button && button.BindingContext is BudgetItemViewModel item)
        {
            await _viewModel.EditLimit(item);
        }
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        if (sender is Button button && button.BindingContext is BudgetItemViewModel item)
        {
            await _viewModel.DeleteLimit(item.Category);
        }
    }

}