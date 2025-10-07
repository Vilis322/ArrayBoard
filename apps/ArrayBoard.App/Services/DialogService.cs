using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using ArrayBoard.App.ViewModels;
using ArrayBoard.App.Views.Dialogs;

namespace ArrayBoard.App.Services
{
    /// <summary>
    /// Provides UI dialog services for confirming actions and editing cars.
    /// </summary>
    public class DialogService
    {
        private readonly Window _host;

        /// <summary>
        /// Creates a dialog service bound to the hosting window.
        /// </summary>
        public DialogService(Window host) => _host = host;

        /// <summary>
        /// Shows a very simple confirmation dialog with Yes/No buttons.
        /// Returns true if the user confirmed the action.
        /// </summary>
        public async Task<bool> ConfirmAsync(string message)
        {
            // Build a minimal modal window with two buttons (Yes/No)
            var yesBtn = new Button { Content = "Yes", MinWidth = 80 };
            var noBtn  = new Button { Content = "No",  MinWidth = 80 };

            var buttons = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Spacing = 8,
                HorizontalAlignment = HorizontalAlignment.Right,
                Children = { yesBtn, noBtn }
            };

            var content = new StackPanel
            {
                Margin = new Thickness(14),
                Spacing = 10,
                Children =
                {
                    new TextBlock { Text = message },
                    buttons
                }
            };

            var dlg = new Window
            {
                Title = "Confirm",
                Content = content,
                SizeToContent = SizeToContent.WidthAndHeight,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };

            var tcs = new TaskCompletionSource<bool>();

            yesBtn.Click += (_, __) => { tcs.TrySetResult(true);  dlg.Close(); };
            noBtn.Click  += (_, __) => { tcs.TrySetResult(false); dlg.Close(); };

            await dlg.ShowDialog(_host);
            return await tcs.Task;
        }

        /// <summary>
        /// Shows a dialog for creating or editing a car. Returns the resulting view model if confirmed, otherwise null.
        /// </summary>
        public async Task<CarEditViewModel?> ShowCarEditorAsync(CarEditViewModel vm)
        {
            var window = new CarEditDialog { DataContext = vm };
            var result = await window.ShowDialog<bool>(_host);
            return result ? vm : null;
        }
    }
}
