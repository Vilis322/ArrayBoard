using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace ArrayBoard.App.ViewModels
{
    /// <summary>
    /// Minimal base VM that implements INotifyPropertyChanged without external dependencies.
    /// </summary>
    public abstract class ViewModelBase : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>
        /// Raises PropertyChanged for a given property name.
        /// </summary>
        /// <param name="propertyName">Name of the changed property.</param>
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        /// <summary>
        /// Sets a field and raises PropertyChanged only when the value actually changes.
        /// </summary>
        protected bool SetProperty<T>(ref T storage, T value, [CallerMemberName] string? propertyName = null)
        {
            if (Equals(storage, value)) return false;
            storage = value!;
            OnPropertyChanged(propertyName);
            return true;
        }
    }
}