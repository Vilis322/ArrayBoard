using System;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using ArrayBoard.App.Constants;
using ArrayBoard.App.Enums;
using ArrayBoard.App.Models;

namespace ArrayBoard.App.ViewModels
{
    /// <summary>
    /// ViewModel for add/edit car dialog. Performs basic validation and parsing.
    /// </summary>
    public class CarEditViewModel : INotifyPropertyChanged, IDataErrorInfo
    {
        private string _brand = string.Empty;
        private string _model = string.Empty;
        private string _year = DateTime.UtcNow.Year.ToString(CultureInfo.InvariantCulture);
        private CarType _type = CarType.Sedan;
        private string _price = "10000";

        /// <summary>
        /// When editing, the original car to update. If null, a new car is created.
        /// </summary>
        public Car? Target { get; }

        /// <summary>
        /// List of CarType values for the ComboBox.
        /// </summary>
        public CarType[] Types { get; } = Enum.GetValues<CarType>();

        public CarEditViewModel(Car? target = null)
        {
            Target = target;
            if (target != null)
            {
                // Snapshot values into VM fields (no direct mutation of Target until Commit).
                _brand = target.Brand; // strings are immutable in .NET, copy not required
                _model = target.Model;
                _year  = target.Year.ToString(CultureInfo.InvariantCulture);
                _type  = target.Type;
                _price = target.Price.ToString(CultureInfo.InvariantCulture);
            }
        }

        public string Brand { get => _brand; set { _brand = value; OnPropertyChanged(); } }
        public string Model { get => _model; set { _model = value; OnPropertyChanged(); } }
        public string Year  { get => _year;  set { _year = value;  OnPropertyChanged(); } }
        public CarType Type { get => _type;  set { _type = value;  OnPropertyChanged(); } }
        public string Price { get => _price; set { _price = value; OnPropertyChanged(); } }

        /// <summary>
        /// Creates or updates the car instance.
        /// </summary>
        public Car Commit(int newIdIfNeeded)
        {
            var year = int.Parse(Year, CultureInfo.InvariantCulture);

            // BUG #1: Culture-unsafe decimal parsing (will throw on "19,999.99" in some locales).
            var price = decimal.Parse(Price, CultureInfo.InvariantCulture);

            if (Target == null)
            {
                return new Car
                {
                    Id = newIdIfNeeded,
                    Brand = Brand,
                    Model = Model,
                    Year = year,
                    Type = Type,
                    Price = price
                };
            }

            // Editing existing:
            Target.Brand = Brand;
            Target.Model = Model;
            Target.Year = year;
            Target.Type = Type;
            Target.Price = price;

            return Target;
        }

        public string Error => string.Empty;

        /// <summary>
        /// Simple field-level validation for Year and Price ranges.
        /// </summary>
        public string this[string columnName]
        {
            get
            {
                switch (columnName)
                {
                    case nameof(Year):
                        if (int.TryParse(Year, NumberStyles.Integer, CultureInfo.InvariantCulture, out var y))
                        {
                            if (y < AppConstants.MinYear || y > AppConstants.MaxYear)
                                return "Year must be between 1980 and 2035.";
                        }
                        else return "Invalid year.";
                        break;
                    case nameof(Price):
                        if (decimal.TryParse(Price, NumberStyles.Number, CultureInfo.InvariantCulture, out var p))
                        {
                            if (p < AppConstants.MinPrice || p > AppConstants.MaxPrice)
                                return "Price must be between 500 and 250000.";
                        }
                        else return "Invalid price.";
                        break;
                }
                return string.Empty;
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string? name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
