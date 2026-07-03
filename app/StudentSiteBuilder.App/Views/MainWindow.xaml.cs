using System.Windows;
using StudentSiteBuilder.App.ViewModels;

namespace StudentSiteBuilder.App.Views;

public partial class MainWindow : Window
{
    private readonly MainViewModel _viewModel;

    public MainWindow()
    {
        InitializeComponent();
        _viewModel = new MainViewModel();
        DataContext = _viewModel;
        Closed += OnWindowClosed;
    }

    private void OnWindowClosed(object? sender, EventArgs e)
    {
        // Stop the local preview server so its port and background listener are released cleanly
        // before the app shuts down.
        _viewModel.ShutDown();
    }
}
