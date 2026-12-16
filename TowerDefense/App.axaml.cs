using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using TowerDefense.ViewModels;
using TowerDefense.Views;
using System;
using System.IO;
using TowerDefense.Core;
using Avalonia.Threading;
using System.Diagnostics;


namespace TowerDefense;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            string cheminCarte = Path.Combine(AppContext.BaseDirectory, "carte.txt");
            Carte carteChargee = Carte.ChargerDepuisFichier(cheminCarte);

            MainViewModel viewModel = new MainViewModel
            {
                Greeting = $"Départ en {carteChargee.TrouverDepart().Position}"
            };

            viewModel.PreparerGrille(carteChargee);
            Partie partieEnCours = new Partie(carteChargee, 10);

            partieEnCours.AjouterEnnemi(new Ennemi(2.0, 5));
            viewModel.AfficherEnnemis(partieEnCours);


            desktop.MainWindow = new MainWindow
            {
                DataContext = viewModel
            };
            
            Stopwatch chronometre = Stopwatch.StartNew();

            DispatcherTimer minuteurDuJeu = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(100)
            };

            minuteurDuJeu.Tick += (_, _) =>
            {
                double secondesEcoulees = chronometre.Elapsed.TotalSeconds;
                chronometre.Restart();

                partieEnCours.MettreAJour(secondesEcoulees);
                viewModel.AfficherEnnemis(partieEnCours);
                viewModel.Greeting = $"Vie de la base : {partieEnCours.VieBase} PV";

                if (partieEnCours.NombreEnnemis == 0)
                {
                    minuteurDuJeu.Stop();
                }
            };

            desktop.MainWindow.Closed += (_, _) => minuteurDuJeu.Stop();
            minuteurDuJeu.Start();
        }

        base.OnFrameworkInitializationCompleted();
    }
}