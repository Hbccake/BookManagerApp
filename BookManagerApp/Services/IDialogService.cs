namespace BookManagerApp.Services
{
    public interface IDialogService
    {
        bool? ShowDialog(DialogType type, DialogMode mode, object? viewModel = null);
    }
}
