using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using ArrayBoard.App.Services;
using ArrayBoard.App.ViewModels;

namespace ArrayBoard.App.Views
{
    /// <summary>
    /// Main window shell: wires dialog service to VM actions and buttons.
    /// </summary>
    public partial class MainWindow : Window
    {
        private DialogService? _dialogs;

        public MainWindow()
        {
            InitializeComponent(); 
            Opened += OnOpened;
        }

        private void OnOpened(object? sender, System.EventArgs e)
        {
            _dialogs = new DialogService(this);

            this.FindControl<Button>("AddBtn")!.Click += OnAddClick;
            this.FindControl<Button>("EditBtn")!.Click += OnEditClick;
            this.FindControl<Button>("RemoveBtn")!.Click += OnRemoveClick;
            this.FindControl<Button>("ClearBtn")!.Click += OnClearClick;

            var list = this.FindControl<ListBox>("CarsList");
            if (list != null)
                list.DoubleTapped += (_, __) => OnEditClick(list, null!);
        }

        private async void OnAddClick(object? sender, RoutedEventArgs e)
        {
            if (_dialogs is null || DataContext is not MainViewModel vm) return;

            var (source, _) = vm.Snapshot();
            var newId = source.Length == 0 ? 1 : source.Max(c => c.Id) + 1;

            var editorVm = new CarEditViewModel(); // create new
            var resultVm = await _dialogs.ShowCarEditorAsync(editorVm);
            if (resultVm is null) return;

            var newCar = resultVm.Commit(newId);
            vm.UnsafeDirectAdd(newCar);
        }

        private async void OnEditClick(object? sender, RoutedEventArgs e)
        {
            if (_dialogs is null || DataContext is not MainViewModel vm) return;
            var sel = vm.Selected;
            if (sel is null) return;

            var editorVm = new CarEditViewModel(sel);  // snapshot VM
            var resultVm = await _dialogs.ShowCarEditorAsync(editorVm);
            if (resultVm is null) return;

            resultVm.Commit(sel.Id);
        }

        private async void OnRemoveClick(object? sender, RoutedEventArgs e)
        {
            if (_dialogs is null || DataContext is not MainViewModel vm) return;
            if (vm.Selected is null) return;

            var ok = await _dialogs.ConfirmAsync("Are you sure you want to delete the selected item?");
            if (!ok) return;
            
            var mi = typeof(MainViewModel).GetMethod("OnRemove",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            mi?.Invoke(vm, new object?[] { });
        }

        private void OnClearClick(object? sender, RoutedEventArgs e)
        {
            if (DataContext is not MainViewModel vm) return;
            vm.SearchText = string.Empty;
        }
    }
}
