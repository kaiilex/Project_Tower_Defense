using Avalonia.Controls;
using Avalonia.Interactivity;
using TowerDefense.Core;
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

    private void SurClicConstruireSimple(object? sender, RoutedEventArgs e)
    {
        if (DataContext is MainViewModel viewModel)
        {
            viewModel.ConstruireTourSurCaseChoisie(TypeTour.Simple);
        }
    }

    private void SurClicConstruireExplosive(object? sender, RoutedEventArgs e)
    {
        if (DataContext is MainViewModel viewModel)
        {
            viewModel.ConstruireTourSurCaseChoisie(TypeTour.Explosive);
        }
    }

    private void SurClicConstruireRalentissante(object? sender, RoutedEventArgs e)
    {
        if (DataContext is MainViewModel viewModel)
        {
            viewModel.ConstruireTourSurCaseChoisie(TypeTour.Ralentissante);
        }
    }

    private void SurClicAmeliorer(object? sender, RoutedEventArgs e)
    {
        if (DataContext is MainViewModel viewModel)
        {
            viewModel.AmeliorerTourSelectionnee();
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
