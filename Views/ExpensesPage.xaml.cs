using CommunityToolkit.Maui.Views;
using ExpenseTrackerApp.Models;
using ExpenseTrackerApp.Services;
using ExpenseTrackerApp.ViewModels;
using ExpenseTrackerApp.Views.Popups;

namespace ExpenseTrackerApp.Views;

public partial class ExpensesPage : ContentPage
{
    private readonly ExpensesViewModel _viewModel;
    private readonly ICategoryService _categoryService;
    private readonly INotificationService _notificationService;
    public ExpensesPage(ExpensesViewModel viewModel, ICategoryService categoryService, INotificationService notificationService)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;
        _categoryService = categoryService;
        _notificationService = notificationService;
    }

    private async void OnAddExpenseClicked(object sender, EventArgs e)
    {
        await _viewModel.AddExpenseAsync();
    }

    private async void OnEditExpenseInvoked(object sender, EventArgs e)
    {
        if (sender is SwipeItem item && item.CommandParameter is Expense expense)
            await _viewModel.EditExpenseAsync(expense);
    }

    private async void OnDeleteExpenseInvoked(object sender, EventArgs e)
    {
        if (sender is SwipeItem item && item.CommandParameter is Expense expense)
            await _viewModel.DeleteExpenseAsync(expense.Id);
    }
    private async void OnManageCategoriesClicked(object sender, EventArgs e)
    {
        var popup = new ManageCategoriesPopup(_categoryService, _notificationService, isIncome: false);
        await this.ShowPopupAsync(popup);
    }
}