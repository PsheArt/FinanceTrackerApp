using CommunityToolkit.Maui.Views;
using ExpenseTrackerApp.Models;
using ExpenseTrackerApp.Services;
using ExpenseTrackerApp.ViewModels;
using ExpenseTrackerApp.Views.Popups;

namespace ExpenseTrackerApp.Views;

public partial class IncomesPage : ContentPage
{
    private readonly IncomesViewModel _viewModel;
    private readonly ICategoryService _categoryService;
    private readonly INotificationService _notificationService;
    public IncomesPage(IncomesViewModel viewModel, ICategoryService categoryService, INotificationService notificationService)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;
        _categoryService = categoryService;
        _notificationService = notificationService;
    }

    private async void OnAddIncomeClicked(object sender, EventArgs e)
    {
        await _viewModel.AddIncomeAsync();
    }

    private async void OnEditIncomeInvoked(object sender, EventArgs e)
    {
        if (sender is SwipeItem item && item.CommandParameter is Income income)
            await _viewModel.EditIncomeAsync(income);
    }

    private async void OnDeleteIncomeInvoked(object sender, EventArgs e)
    {
        if (sender is SwipeItem item && item.CommandParameter is Income income)
            await _viewModel.DeleteIncomeAsync(income.Id);
    }
    private async void OnManageCategoriesClicked(object sender, EventArgs e)
    {
        var popup = new ManageCategoriesPopup(_categoryService, _notificationService, isIncome: true);
        await this.ShowPopupAsync(popup);
    }

}