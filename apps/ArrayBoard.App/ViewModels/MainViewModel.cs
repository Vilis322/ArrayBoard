using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Windows.Input;
using ArrayBoard.App.Enums;
using ArrayBoard.App.Models;

namespace ArrayBoard.App.ViewModels
{
    /// <summary>
    /// Main view model: holds array-backed data, filtering, and commands.
    /// </summary>
    public class MainViewModel : INotifyPropertyChanged
    {
        private Car[] _source; // Array as the "source of truth"
        private ObservableCollection<Car> _cars; // UI-friendly collection
        private Car? _selected;
        private string _searchText = string.Empty;
        private string _selectedColumn = "Brand";

        public event PropertyChangedEventHandler? PropertyChanged;

        public MainViewModel()
        {
            _source = Seed();
            _cars = new ObservableCollection<Car>(_source);
            AddCommand = new RelayCommand(_ => OnAdd());
            EditCommand = new RelayCommand(_ => OnEdit(), _ => Selected != null);
            RemoveCommand = new RelayCommand(_ => OnRemove(), _ => Selected != null);
            ClearFilterCommand = new RelayCommand(_ => { SearchText = string.Empty; ApplyFilter(); });
        }

        /// <summary>
        /// Columns available for filtering. Must be strings to match SelectedColumn binding.
        /// </summary>
        public string[] FilterColumns { get; } = new[] { "Brand", "Model", "Year", "Type", "Price" };

        /// <summary>
        /// UI collection. Sorting is handled by DataGrid; filtering by ApplyFilter.
        /// </summary>
        public ObservableCollection<Car> Cars
        {
            get => _cars;
            private set
            {
                _cars = value;
                OnPropertyChanged(nameof(Cars));
            }
        }

        public Car? Selected
        {
            get => _selected;
            set { _selected = value; OnPropertyChanged(nameof(Selected)); }
        }

        public string SearchText
        {
            get => _searchText;
            set { _searchText = value; OnPropertyChanged(nameof(SearchText)); ApplyFilter(); }
        }

        public string SelectedColumn
        {
            get => _selectedColumn;
            set { _selectedColumn = value; OnPropertyChanged(nameof(SelectedColumn)); ApplyFilter(); }
        }

        public ICommand AddCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand RemoveCommand { get; }
        public ICommand ClearFilterCommand { get; }

        private Car[] Seed() => new[]
        {
            new Car{ Id=1, Brand="Toyota", Model="Camry", Year=2020, Type=CarType.Sedan, Price=24500 },
            new Car{ Id=2, Brand="Ford", Model="Focus", Year=2018, Type=CarType.Hatchback, Price=12900 },
            new Car{ Id=3, Brand="Tesla", Model="Model 3", Year=2023, Type=CarType.Sedan, Price=39999 },
            new Car{ Id=4, Brand="Subaru", Model="Outback", Year=2019, Type=CarType.Wagon, Price=21000 },
            new Car{ Id=5, Brand="Ford", Model="F-150", Year=2021, Type=CarType.Pickup, Price=33000 },
        };

        private int NextId() => _source.Length == 0 ? 1 : _source.Max(c => c.Id) + 1;

        private void OnAdd()
        {
            // Dialog handled in View shell (left blank here).
        }

        private void OnEdit()
        {
            // Dialog handled in View shell (left blank here).
        }

        private void OnRemove()
        {
            if (Selected == null) return;

            // BUG #2 origin: Removing while filtered doesn't rebuild the _source consistently.
            _cars.Remove(Selected);
            _source = _cars.ToArray(); // naive resync; can lead to index mismatch with filtered views.
            Selected = null;
        }

        /// <summary>
        /// Applies a simple filter on Cars collection based on SelectedColumn and SearchText.
        /// </summary>
        private void ApplyFilter()
        {
            var txt = (SearchText ?? string.Empty).Trim();
            var col = SelectedColumn;

            if (string.IsNullOrEmpty(txt))
            {
                Cars = new ObservableCollection<Car>(_source);
                return;
            }

            bool Contains(string s) => s.IndexOf(txt, StringComparison.OrdinalIgnoreCase) >= 0;

            var filtered = _source.Where(c =>
            {
                return col switch
                {
                    "Brand" => Contains(c.Brand),
                    "Model" => Contains(c.Model),
                    "Year"  => c.Year.ToString(CultureInfo.InvariantCulture).Contains(txt, StringComparison.OrdinalIgnoreCase),
                    "Type"  => c.Type.ToString().Contains(txt, StringComparison.OrdinalIgnoreCase),
                    "Price" => c.Price.ToString(CultureInfo.InvariantCulture).Contains(txt, StringComparison.OrdinalIgnoreCase),
                    _ => true
                };
            }).ToArray();

            Cars = new ObservableCollection<Car>(filtered);
        }

        private void OnPropertyChanged(string name) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        // Exposed for tests (simulate VM operations)
        public (Car[] Source, ObservableCollection<Car> Ui) Snapshot() => (_source, _cars);
        public void UnsafeDirectAdd(Car c)
        {
            var list = _cars.ToList();
            list.Add(c);
            _cars = new ObservableCollection<Car>(list);
            _source = _cars.ToArray();
        }
    }
}
