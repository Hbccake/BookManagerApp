using BookManagerApp.Services;
using BookManagerApp.ViewModel;
using System.Windows;

namespace BookManagerApp.Dialogs
{
    /// <summary>
    /// Interaction logic for GenreDialog.xaml
    /// </summary>
    public partial class GenreDialog : Window
    {
        public GenreDialog(DialogMode mode)
        {
            InitializeComponent();
            ActionButton.Content = "Add";
            Loaded += (_, _) =>
            {

                NameBox.Focus();

            };
        }

        private async void Button_Click(object sender, RoutedEventArgs e)
        {

            if (DataContext is not AddBookViewModel viewModel)
                return;

            if (await viewModel.AddGenreAsync(NameBox.Text))
                DialogResult = true;
        }
    }
}
