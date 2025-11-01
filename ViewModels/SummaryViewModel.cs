using ExpenseTrackerApp.Models;
using ExpenseTrackerApp.Services;
using System.ComponentModel;
using System.Runtime.CompilerServices;

public class SummaryViewModel : INotifyPropertyChanged
{
    private readonly IFinanceService _financeService;
    private readonly INotificationService _notificationService;
    private readonly ICategoryService _categoryService;
    private SummaryFilter _filter = new();
    private bool _isCustomDateRange;
    public bool IsCustomDateRange
    {
        get => _isCustomDateRange;
        private set { _isCustomDateRange = value; OnPropertyChanged(); }
    }

    public FinanceSummary Summary { get; private set; } = new();
    public List<string> AllCategories { get; protected set; } = new List<string>();

    public string? SelectedCategory
    {
        get => _filter.SelectedCategory;
        set { _filter.SelectedCategory = value; OnPropertyChanged(); ApplyFilter(); }
    }

    public DateTime? StartDate
    {
        get => _filter.StartDate;
        set { _filter.StartDate = value; OnPropertyChanged(); ApplyFilter(); }
    }

    public DateTime? EndDate
    {
        get => _filter.EndDate;
        set { _filter.EndDate = value; OnPropertyChanged(); ApplyFilter(); }
    }

    public SummaryViewModel(IFinanceService financeService, INotificationService notificationService, ICategoryService categoryService  )
    {
        _financeService = financeService;
        _notificationService = notificationService;
        _notificationService.DataChanged += OnDataChanged;
        _categoryService = categoryService;

        LoadCategories();
        ApplyFilter();
    }

    private void LoadCategories()
    {
        var expenseCategories = _financeService.GetExpenses().Select(x=>x.Category);

        var incomeCategories = _financeService.GetIncomes().Select(x => x.Category);

        var allCategories = expenseCategories.Concat(incomeCategories).Where(c => !string.IsNullOrWhiteSpace(c)).Distinct().OrderBy(c => c).ToList();

        AllCategories = new List<string> { "Все категории" };
        AllCategories.AddRange(allCategories);
        OnPropertyChanged(nameof(AllCategories));
    }

    private void OnDataChanged()
    {
        ApplyFilter();
        LoadCategories();
    }
    public void Dispose()
    {
        _notificationService.DataChanged -= OnDataChanged;
    }

    private void ApplyFilter()
    {
        var now = DateTime.Today;
        var defaultEnd = now.AddDays(1).AddTicks(-1);
        var hasDateFilter = _filter.StartDate.HasValue || _filter.EndDate.HasValue;
        IsCustomDateRange = hasDateFilter;
        DateTime start, end;


        if (_filter.StartDate.HasValue && _filter.EndDate.HasValue)
        {
            start = _filter.StartDate.Value.Date;
            end = _filter.EndDate.Value.Date.AddDays(1).AddTicks(-1);
        }
        else if (_filter.StartDate.HasValue)
        {
            start = _filter.StartDate.Value.Date;
            end = defaultEnd;
        }
        else if (_filter.EndDate.HasValue)
        {
            start = new DateTime(2000, 1, 1); 
            end = _filter.EndDate.Value.Date.AddDays(1).AddTicks(-1);
        }
        else
        {
            start = now.AddDays(-365);
            end = defaultEnd;
        }

        Func<string, bool> categoryFilter = string.IsNullOrEmpty(_filter.SelectedCategory) || _filter.SelectedCategory == "Все категории"
            ? _ => true
            : cat => cat == _filter.SelectedCategory;

        var allExpenses = _financeService.GetExpenses()
            .Where(e => e.Date >= start && e.Date <= end && categoryFilter(e.Category))
            .ToList();

        var allIncomes = _financeService.GetIncomes()
            .Where(i => i.Date >= start && i.Date <= end && categoryFilter(i.Category))
            .ToList();

        if (hasDateFilter)
        {
            start = _filter.StartDate?.Date ?? new DateTime(2000, 1, 1);
            end = _filter.EndDate?.Date.AddDays(1).AddTicks(-1) ?? defaultEnd;

            var exp = allExpenses.Where(e => e.Date >= start && e.Date <= end).Sum(e => e.Amount);
            var inc = allIncomes.Where(i => i.Date >= start && i.Date <= end).Sum(i => i.Amount);
            Summary.CustomPeriod = FormatBalance(inc - exp);

            var startStr = _filter.StartDate?.ToString("dd.MM.yyyy") ?? "с начала";
            var endStr = _filter.EndDate?.ToString("dd.MM.yyyy") ?? "по сегодня";
            Summary.CustomPeriodTitle = $"{startStr} – {endStr}";
        }
        else
        {
            var todayStart = now;
            var todayEnd = now.AddDays(1).AddTicks(-1);
            var expToday = allExpenses.Where(e => e.Date >= todayStart && e.Date <= todayEnd).Sum(e => e.Amount);
            var incToday = allIncomes.Where(i => i.Date >= todayStart && i.Date <= todayEnd).Sum(i => i.Amount);
            Summary.Today = FormatBalance(incToday - expToday);

            // Неделя (последние 7 дней от сегодня)
            var weekStart = now.AddDays(-7);
            var expWeek = allExpenses.Where(e => e.Date >= weekStart && e.Date <= todayEnd).Sum(e => e.Amount);
            var incWeek = allIncomes.Where(i => i.Date >= weekStart && i.Date <= todayEnd).Sum(i => i.Amount);
            Summary.Week = FormatBalance(incWeek - expWeek);

            // Месяц (30 дней)
            var monthStart = now.AddDays(-30);
            var expMonth = allExpenses.Where(e => e.Date >= monthStart && e.Date <= todayEnd).Sum(e => e.Amount);
            var incMonth = allIncomes.Where(i => i.Date >= monthStart && i.Date <= todayEnd).Sum(i => i.Amount);
            Summary.Month = FormatBalance(incMonth - expMonth);

            // Год (365 дней)
            var yearStart = now.AddDays(-365);
            var expYear = allExpenses.Where(e => e.Date >= yearStart && e.Date <= todayEnd).Sum(e => e.Amount);
            var incYear = allIncomes.Where(i => i.Date >= yearStart && i.Date <= todayEnd).Sum(i => i.Amount);
            Summary.Year = FormatBalance(incYear - expYear);
        }

        var allExpensesTotal = _financeService.GetExpenses()
            .Where(e => string.IsNullOrEmpty(_filter.SelectedCategory) || _filter.SelectedCategory == "Все категории" || e.Category == _filter.SelectedCategory)
            .Sum(e => e.Amount);

        var allIncomesTotal = _financeService.GetIncomes()
            .Where(i => string.IsNullOrEmpty(_filter.SelectedCategory) || _filter.SelectedCategory == "Все категории" || i.Category == _filter.SelectedCategory)
            .Sum(i => i.Amount);

        Summary.AllTime = FormatBalance(allIncomesTotal - allExpensesTotal);

        OnPropertyChanged(nameof(Summary));
    }

    public void ResetFilter()
    {
        _filter.Reset();
        OnPropertyChanged(nameof(SelectedCategory));
        OnPropertyChanged(nameof(StartDate));
        OnPropertyChanged(nameof(EndDate));
        ApplyFilter();
    }

    private string FormatBalance(decimal balance)
    {
        var sign = balance >= 0 ? "+" : "";
        return $"{sign}{balance:F0} ₽";
    }


    public event PropertyChangedEventHandler? PropertyChanged;
    protected virtual void OnPropertyChanged([CallerMemberName] string? name = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}