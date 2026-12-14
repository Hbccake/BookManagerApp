using BookManagerApp.Services;
using System.Windows;

namespace BookManagerApp.Dialogs
{
    /// <summary>
    /// Interaction logic for BookFormDialog.xaml
    /// </summary>
    public partial class BookFormDialog : Window
    {
        public BookFormDialog(DialogMode mode)
        {
            InitializeComponent();
            Loaded += (_, _) =>
            {

                ISBNBox.Focus();

            };
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
        }
    }
}
