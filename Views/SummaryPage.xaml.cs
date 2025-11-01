using CommunityToolkit.Maui.Views;
using ExpenseTrackerApp.Models;
using ExpenseTrackerApp.Services;
using ExpenseTrackerApp.ViewModels;
using ExpenseTrackerApp.Views.Popups;

namespace ExpenseTrackerApp.Views;

public partial class SummaryPage : ContentPage
{
    private readonly IExportService _exportService;
    private readonly IChartService _chartService;
    private SummaryViewModel _viewModel;
    public SummaryPage(SummaryViewModel viewModel, IExportService exportService, IChartService chartService)
    {
        InitializeComponent();
        BindingContext = viewModel;
        _exportService = exportService;
        _chartService = chartService;
        _viewModel = viewModel;
    }
    private async void OnExportCsvClicked(object sender, EventArgs e)
    {
        var action = await Shell.Current.DisplayActionSheet(
            "Выберите формат",
            "Отмена",
            null,
            "По категориям",
            "По датам");

        if (action == "По категориям")
        {
            await Export(ExportMode.ByCategory);
        }
        else if (action == "По датам")
        {
            await Export(ExportMode.ByDate);
        }
    }

    private async Task Export(ExportMode mode)
    {
        try
        {
            var filePath = await _exportService.ExportToCsvAsync(mode);
            if (filePath != null)
            {
                await Share.Default.RequestAsync(new ShareFileRequest
                {
                    Title = "Экспорт финансов",
                    File = new ShareFile(filePath)
                });
            }
            else
            {
                await Shell.Current.DisplayAlert("Ошибка", "Не удалось создать файл.", "OK");
            }
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Ошибка", ex.Message, "OK");
        }
    }
    private void OnResetFilterClicked(object sender, EventArgs e)
    {
        _viewModel.ResetFilter();
    }
    private async void OnShowChartsClicked(object sender, EventArgs e)
    {
        var popup = new ChartsPopup(_chartService);
        await this.ShowPopupAsync(popup);
    }
}