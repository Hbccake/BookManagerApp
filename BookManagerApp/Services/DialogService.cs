using BookManagerApp.Dialogs;
using System.Windows;

namespace BookManagerApp.Services;



public class DialogService : IDialogService
{
    public bool? ShowDialog(DialogType type)
    {

        Window dialog = type switch
        {
            DialogType.Author => new AuthorFormDialog(),
            DialogType.Book => new BookFormDialog(),
            DialogType.Genre => new GenreDialog(),
            DialogType.Publisher => new PublisherDialog(),
            _ => throw new NotImplementedException()
        };

        dialog.DataContext = this;
        dialog.Owner = Application.Current.MainWindow;
        dialog.WindowStartupLocation = WindowStartupLocation.CenterOwner;
        return dialog.ShowDialog();




    }





}

