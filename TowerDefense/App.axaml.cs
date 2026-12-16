using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using TowerDefense.ViewModels;
using TowerDefense.Views;
using System;
using System.Collections.Generic;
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

            string cheminVagues = Path.Combine(AppContext.BaseDirectory, "vagues.txt");
            List<Vague> vaguesChargees = Vague.ChargerDepuisFichier(cheminVagues);

            string dossierDonnees = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            string cheminScores = Path.Combine(dossierDonnees, "TowerDefenseECAM", "scores.txt");
            Classement classementLocal = new Classement(cheminScores);
            MainViewModel viewModel = new MainViewModel(carteChargee, vaguesChargees, classementLocal);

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

                viewModel.MettreAJour(secondesEcoulees);
            };

            desktop.MainWindow.Closed += (_, _) => minuteurDuJeu.Stop();
            minuteurDuJeu.Start();
        }

        base.OnFrameworkInitializationCompleted();
    }
}
