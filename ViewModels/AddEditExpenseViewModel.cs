using ExpenseTrackerApp.Models;
using ExpenseTrackerApp.Services;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace ExpenseTrackerApp.ViewModels;

public class AddEditTransactionViewModel : INotifyPropertyChanged
{
    private readonly Action<TransactionFormData> _onSaved;
    private readonly Action _onCancelled;

    private int? _id;
    private bool _isIncome;
    private DateTime _date = DateTime.Now;
    private string _amountText = "";
    private string _category = "";
    private string _description = "";
    private IList<string> _categories = new List<string>();

    public int? Id
    {
        get => _id;
        set { _id = value; OnPropertyChanged(); }
    }

    public bool IsIncome
    {
        get => _isIncome;
        set { _isIncome = value; OnPropertyChanged(); OnPropertyChanged(nameof(DisplayTitle)); }
    }

    public DateTime Date
    {
        get => _date;
        set { _date = value; OnPropertyChanged(); }
    }

    public string AmountText
    {
        get => _amountText;
        set { _amountText = value; OnPropertyChanged(); OnPropertyChanged(nameof(AmountValid)); }
    }

    public string Category
    {
        get => _category;
        set { _category = value; OnPropertyChanged(); }
    }

    public string Description
    {
        get => _description;
        set { _description = value; OnPropertyChanged(); }
    }
    public IList<string> Categories
    {
        get => _categories;
        set { _categories = value; OnPropertyChanged(); }
    }

    public string DisplayTitle => IsIncome ? "Доход" : "Расход";

    public bool AmountValid => decimal.TryParse(AmountText, out var amount) && amount > 0;

    public string SaveButtonText => Id.HasValue ? "Сохранить" : $"Добавить {DisplayTitle.ToLower()}";

    public event Action? SaveRequested;
    public event Action? CancelRequested;
    private readonly ICategoryService _categoryService;
    public AddEditTransactionViewModel(bool isIncome, Action<TransactionFormData> onSaved, Action onCancelled, ICategoryService categoryService, TransactionFormData? existingData = null)
    {
        _onSaved = onSaved;
        _onCancelled = onCancelled;
        _categoryService = categoryService;
        IsIncome = isIncome;
        LoadCategories();

        if (existingData != null)
        {
            Id = existingData.Id;
            Date = existingData.Date;
            AmountText = existingData.Amount.ToString("F2");
            Category = existingData.Category;
            Description = existingData.Description;
        }
        else
        {
            if (Categories.Count > 0)
                Category = Categories[0];
        }
    }

    private void LoadCategories()
    {
        var categories = _categoryService.GetAvailableCategories(_isIncome)
            .Where(c => c.IsSelected) 
            .Select(c => c.Name)
            .OrderBy(name => name)
            .ToList();

        Categories = categories;

        if (!string.IsNullOrEmpty(Category) && !categories.Contains(Category))
        {
            var tempList = new List<string>(categories) { Category };
            Categories = tempList.OrderBy(x => x).ToList();
        }
        else if (Categories.Count > 0 && string.IsNullOrEmpty(Category))
        {
            Category = Categories[0];
        }
    }

    public void Save()
    {
        if (!AmountValid || string.IsNullOrWhiteSpace(Category))
            return;

        var amountText = AmountText.Replace(",", ".").Trim();
        if (!decimal.TryParse(amountText, NumberStyles.Number, CultureInfo.InvariantCulture, out var amount))
        {
            return;
        }

        var data = new TransactionFormData
        {
            Id = Id,
            IsIncome = IsIncome,
            Date = Date,
            Amount = amount,
            Category = Category,
            Description = Description
        };

        _onSaved(data);
        SaveRequested?.Invoke();
    }

    public void Cancel()
    {
        _onCancelled();
        CancelRequested?.Invoke(); 
    }
    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

}