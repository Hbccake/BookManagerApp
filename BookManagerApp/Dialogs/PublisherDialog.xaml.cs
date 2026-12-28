using BookManagerApp.Services;
using BookManagerApp.ViewModel;
using System.Windows;

namespace BookManagerApp.Dialogs
{
    /// <summary>
    /// Interaction logic for PublisherDialog.xaml
    /// </summary>
    public partial class PublisherDialog : Window
    {
        public PublisherDialog(DialogMode mode)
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

            if (await viewModel.AddPublisherAsync(NameBox.Text))
                DialogResult = true;
        }
    }
}
