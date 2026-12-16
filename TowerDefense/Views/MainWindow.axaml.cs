using Avalonia.Controls;
using Avalonia.Interactivity;
using TowerDefense.ViewModels;

namespace TowerDefense.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void SurClicCase(object? sender, RoutedEventArgs e)
    {
        if (sender is Button bouton &&
            bouton.DataContext is CaseAffichee caseCliquee &&
            DataContext is MainViewModel viewModel)
        {
            viewModel.CliquerSurCase(caseCliquee);
        }
    }

    private void SurClicRevendre(object? sender, RoutedEventArgs e)
    {
        if (DataContext is MainViewModel viewModel)
        {
            viewModel.RevendreTourSelectionnee();
        }
    }
}
