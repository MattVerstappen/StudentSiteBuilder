using System.Windows;
using StudentSiteBuilder.App.ViewModels;

namespace StudentSiteBuilder.App.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainViewModel();
    }
}
