using BookManagerApp.Services;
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
            Loaded += (_, _) =>
            {

                NameBox.Focus();

            };
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
        }
    }
}
