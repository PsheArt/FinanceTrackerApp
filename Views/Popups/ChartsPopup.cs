using CommunityToolkit.Maui.Views;
using ExpenseTrackerApp.Services;
using ExpenseTrackerApp.Models;
using System.Text;
using Path = System.IO.Path;
using ExpenseTrackerApp.Helpers;

namespace ExpenseTrackerApp.Views.Popups;

public class ChartsPopup : Popup
{
    private readonly IChartService _chartService;
    private readonly GraphicsView _graphicsView;
    private readonly BarChartDrawable _chartDrawable = new();
    private readonly Picker _periodPicker;
    private readonly Label _changeLabel;
    private List<ChartDataPoint> _currentData = new();

    public ChartsPopup(IChartService chartService)
    {
        _chartService = chartService;

        _graphicsView = new GraphicsView
        {
            HeightRequest = 400,
            HorizontalOptions = LayoutOptions.Fill,
            Drawable = _chartDrawable
        };

        var chartContainer = new StackLayout
        {
            WidthRequest = 800, 
            Children = { _graphicsView }
        };

        var chartScrollView = new ScrollView
        {
            Content = chartContainer,
            Orientation = ScrollOrientation.Horizontal,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Never
        };

        _periodPicker = new Picker
        {
            ItemsSource = new List<string> { "По месяцам", "По неделям" },
            SelectedIndex = 0,
            HorizontalOptions = LayoutOptions.Center,
            WidthRequest = 160
        };
        _periodPicker.SelectedIndexChanged += OnPeriodChanged;

        _changeLabel = new Label
        {
            HorizontalOptions = LayoutOptions.Center,
            FontAttributes = FontAttributes.Bold,
            Margin = new Thickness(0, 8),
            FontSize = 16
        };

        var exportButton = new Button
        {
            Text = "📤 Экспорт",
            BackgroundColor = Colors.LightBlue,
            TextColor = Colors.Black,
            CornerRadius = 8,
            WidthRequest = 120,
            HorizontalOptions = LayoutOptions.Center,
            Margin = new Thickness(0, 12, 0, 0)
        };
        exportButton.Clicked += OnExportClicked;

        var layout = new Grid
        {
            RowDefinitions = new RowDefinitionCollection
            {
                new RowDefinition { Height = GridLength.Auto },
                new RowDefinition { Height = GridLength.Auto },
                new RowDefinition { Height = GridLength.Auto },
                new RowDefinition { Height = GridLength.Auto },
                new RowDefinition { Height = GridLength.Star }
            },
            Padding = 20,
            RowSpacing = 12
        };

        layout.Add(new Label { Text = "Тренды расходов", FontSize = 20, FontAttributes = FontAttributes.Bold, HorizontalOptions = LayoutOptions.Center }, 0, 0);
        layout.Add(_periodPicker, 0, 1);
        layout.Add(_changeLabel, 0, 2);
        layout.Add(exportButton, 0, 3);
        layout.Add(chartScrollView, 0, 4);

        Content = layout;
        Size = new Size(380, 620);
        Color = Application.Current?.RequestedTheme == AppTheme.Dark ? Colors.Black : Colors.White;

        LoadChart();
    }

    private void OnPeriodChanged(object sender, EventArgs e)
    {
        LoadChart();
    }

    private void LoadChart()
    {
        var isMonthly = _periodPicker.SelectedIndex == 0;
        var rawData = isMonthly
            ? _chartService.GetMonthlyData()
            : _chartService.GetWeeklyData();

        _currentData = rawData.TakeLast(3).ToList();

        if (_currentData.Count == 0)
        {
            _changeLabel.Text = "Нет данных";
            _changeLabel.TextColor = Colors.Gray;
            _chartDrawable.Data = new();
            _graphicsView.Invalidate();
            return;
        }

        var latest = _currentData.Last();
        var previous = _currentData.Count > 1 ? _currentData[_currentData.Count - 2] : null;
        if (previous != null && previous.Value > 0)
        {
            var changePercent = (latest.Value - previous.Value) / previous.Value * 100;
            var sign = changePercent >= 0 ? "+" : "";
            _changeLabel.Text = $"Изменение: {sign}{changePercent:F1}%";
            _changeLabel.TextColor = changePercent >= 0 ? Colors.Red : Colors.Green;
        }
        else
        {
            _changeLabel.Text = "Недостаточно данных";
            _changeLabel.TextColor = Colors.Gray;
        }

        var isDark = Application.Current?.RequestedTheme == AppTheme.Dark;
        _chartDrawable.Data = _currentData;
        _chartDrawable.BarColor = isDark ? Color.FromArgb("#FFA500") : Colors.Orange;
        _chartDrawable.TextColor = isDark ? Colors.White : Colors.Black;
        _chartDrawable.BackgroundColor = Colors.Transparent;

        _graphicsView.Invalidate(); 
    }

    private async void OnExportClicked(object sender, EventArgs e)
    {
        try
        {
            var csv = new StringBuilder();
            csv.AppendLine("Период,Расходы");
            foreach (var d in _currentData)
            {
                csv.AppendLine($"\"{d.Period}\",{d.Value:F2}");
            }

            var fileName = $"chart_export_{DateTime.Now:yyyyMMdd_HHmm}.csv";
            var filePath = Path.Combine(FileSystem.CacheDirectory, fileName);
            await File.WriteAllTextAsync(filePath, csv.ToString());

            await Share.Default.RequestAsync(new ShareFileRequest
            {
                Title = "Экспорт графика расходов",
                File = new ShareFile(filePath)
            });
        }
        catch (Exception ex)
        {
            await Application.Current.MainPage.DisplayAlert("Ошибка", ex.Message, "OK");
        }
    }
}
    

