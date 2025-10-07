using System.ComponentModel;
using System.Runtime.CompilerServices;
using ArrayBoard.App.Enums;

namespace ArrayBoard.App.Models
{
    /// <summary>
    /// Represents a simple car entity. Implements INotifyPropertyChanged for MVVM-binding.
    /// </summary>
    public class Car : INotifyPropertyChanged
    {
        private int _id;
        private string _brand = string.Empty;
        private string _model = string.Empty;
        private int _year;
        private CarType _type;
        private decimal _price;

        /// <summary>
        /// Unique identifier (not persisted, demo only).
        /// </summary>
        public int Id
        {
            get => _id;
            set { _id = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Brand name (e.g., "Toyota").
        /// </summary>
        public string Brand
        {
            get => _brand;
            set { _brand = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Model name (e.g., "Camry").
        /// </summary>
        public string Model
        {
            get => _model;
            set { _model = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Manufacturing year of the car.
        /// </summary>
        public int Year
        {
            get => _year;
            set { _year = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Body type of the car.
        /// </summary>
        public CarType Type
        {
            get => _type;
            set { _type = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Current price (demo data, not bound to any currency).
        /// </summary>
        public decimal Price
        {
            get => _price;
            set { _price = value; OnPropertyChanged(); }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>
        /// Raises PropertyChanged event for data-binding.
        /// </summary>
        protected void OnPropertyChanged([CallerMemberName] string? name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
