using ExpenseTrackerApp.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseTrackerApp.ViewModels
{
    public class CategoryItemViewModel : INotifyPropertyChanged
    {
        private readonly Category _category;

        public CategoryItemViewModel(Category category)
        {
            _category = category;
        }

        public string Name
        {
            get => _category.Name;
            set { _category.Name = value; OnPropertyChanged(); } 
        }
        public bool IsCustom => _category.IsCustom;
        public bool IsSelected
        {
            get => _category.IsSelected;
            set { _category.IsSelected = value; OnPropertyChanged(); }
        }
        public Label? Label { get; set; }
        public int Id => _category.Id;

        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string? name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
