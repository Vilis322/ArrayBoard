using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using ArrayBoard.App.ViewModels;

namespace ArrayBoard.App.Views.Dialogs
{
    /// <summary>
    /// Interaction logic for CarEditDialog: binds to CarEditViewModel and returns DialogResult via ShowDialog.
    /// </summary>
    public partial class CarEditDialog : Window
    {
        public CarEditDialog()
        {
            InitializeComponent();

            // NOTE: Removed AttachDevTools to avoid requiring Avalonia.Diagnostics package.
            this.FindControl<Button>("OkBtn")!.Click += OnOk;
            this.FindControl<Button>("CancelBtn")!.Click += OnCancel;
        }

        private async void OnOk(object? sender, RoutedEventArgs e)
        {
            // Validate basic fields using IDataErrorInfo
            if (DataContext is CarEditViewModel vm)
            {
                // Accept only when there are no immediate errors on Year/Price
                if (!string.IsNullOrEmpty(vm[nameof(vm.Year)]) || !string.IsNullOrEmpty(vm[nameof(vm.Price)]))
                {
                    await ShowSimpleMessageAsync("Validation failed.");
                    return;
                }
            }
            Close(true);
        }

        private void OnCancel(object? sender, RoutedEventArgs e)
        {
            // Cancel: just close with false; VM uses snapshot and Commit-only mutation (see bug #3 notes).
            Close(false);
        }

        /// <summary>
        /// Shows a very simple modal message window with an OK button.
        /// </summary>
        private async System.Threading.Tasks.Task ShowSimpleMessageAsync(string text)
        {
            var okBtn = new Button { Content = "OK", MinWidth = 80, HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Right, Margin = new Thickness(0, 8, 0, 0) };
            var panel = new StackPanel
            {
                Margin = new Thickness(14),
                Children =
                {
                    new TextBlock { Text = text, Margin = new Thickness(0,0,0,8) },
                    okBtn
                }
            };

            var dlg = new Window
            {
                Title = "Message",
                Content = panel,
                SizeToContent = SizeToContent.WidthAndHeight,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };

            okBtn.Click += (_, __) => dlg.Close();

            await dlg.ShowDialog(this);
        }
    }
}
