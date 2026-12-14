using BookManagerApp.Services;
using BookManagerApp.ViewModel;
using System.Windows;

namespace BookManagerApp;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainWindowViewModel(new DialogService());
    }



}