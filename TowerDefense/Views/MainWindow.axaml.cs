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
            viewModel.ConstruireTourSurCase(caseCliquee);
        }
    }
}
