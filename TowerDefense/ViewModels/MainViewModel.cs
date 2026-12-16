using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.Generic;
using TowerDefense.Core;

namespace TowerDefense.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private readonly Partie _partie;
    private bool _groupeDeTestAjoute;

    [ObservableProperty]
    public partial string MessageAction { get; set; } = "Choisis une case constructible.";

    [ObservableProperty]
    public partial int VieBase { get; set; }

    [ObservableProperty]
    public partial int OrDuJoueur { get; set; }

    [ObservableProperty]
    public partial bool UneTourEstSelectionnee { get; set; }

    [ObservableProperty]
    public partial bool UneCaseLibreEstSelectionnee { get; set; }

    [ObservableProperty]
    public partial string DetailsTourChoisie { get; set; } = "";

    public int PrixConstructionTour => Partie.PrixConstructionTour;
    public int PrixReventeTour => Partie.PrixReventeTour;
    public int PrixAmeliorationTour => Partie.PrixAmeliorationTour;

    public List<CaseAffichee> CasesDeLaGrille { get; } = new List<CaseAffichee>();
    public int NombreColonnes { get; }

    public MainViewModel(Carte carteChargee)
    {
        _partie = new Partie(carteChargee, 10);
        VieBase = _partie.VieBase;
        OrDuJoueur = _partie.OrDuJoueur;
        NombreColonnes = carteChargee.NombreColonnes;
        PreparerGrille(carteChargee);
    }

    private void PreparerGrille(Carte carteChargee)
    {
        for (int ligne = 0; ligne < carteChargee.NombreLignes; ligne++)
        {
            for (int colonne = 0; colonne < NombreColonnes; colonne++)
            {
                Case caseDuPlateau = carteChargee.ObtenirCase(ligne, colonne);
                CasesDeLaGrille.Add(new CaseAffichee(caseDuPlateau));
            }
        }
    }

    // Un clic sur la grille choisit une case et indique les actions disponibles.
    public void CliquerSurCase(CaseAffichee caseCliquee)
    {
        (int ligne, int colonne) = caseCliquee.CaseDuPlateau.Position;
        _partie.SelectionnerCase(ligne, colonne);
        ActualiserCasesEtBoutons();

        if (UneTourEstSelectionnee)
        {
            MessageAction = "Tour sélectionnée.";
        }
        else if (UneCaseLibreEstSelectionnee)
        {
            MessageAction = "Case libre sélectionnée. Choisis la tour à construire.";
        }
        else
        {
            MessageAction = "Choisis une case constructible.";
        }
    }

    // Le bouton de construction indique aussi le type de tour choisi par le joueur.
    public void ConstruireTourSurCaseChoisie(TypeTour typeChoisi)
    {
        Case? caseChoisie = _partie.CaseSelectionnee;
        if (caseChoisie == null)
        {
            return;
        }

        (int ligne, int colonne) = caseChoisie.Position;
        ResultatConstruction resultat = _partie.EssayerConstruireTour(ligne, colonne, typeChoisi);
        MessageAction = resultat switch
        {
            ResultatConstruction.Reussie => "Tour construite.",
            ResultatConstruction.CaseOccupee => "Cette case est déjà occupée.",
            ResultatConstruction.OrInsuffisant => "Tu n'as pas assez d'or pour construire cette tour.",
            _ => "Choisis une case constructible."
        };

        if (resultat != ResultatConstruction.Reussie)
        {
            return;
        }

        OrDuJoueur = _partie.OrDuJoueur;
        ActualiserCasesEtBoutons();

        if (!_groupeDeTestAjoute)
        {
            AjouterGroupeDeTest();
            _groupeDeTestAjoute = true;
            AfficherEnnemis();
        }
    }

    // Pour essayer les dégâts de zone, trois ennemis commencent à 0, 0,4 et 0,8 case du départ.
    private void AjouterGroupeDeTest()
    {
        double[] avancesEnSecondes = { 0.4, 0.0, 0.8 };
        foreach (double avanceDeDepart in avancesEnSecondes)
        {
            Ennemi nouvelEnnemi = new Ennemi(vitesse: 1.0, vieInit: 10);
            nouvelEnnemi.Avancer(avanceDeDepart);
            _partie.AjouterEnnemi(nouvelEnnemi);
        }
    }

    // Demande l'amélioration à Partie et affiche le résultat.
    public void AmeliorerTourSelectionnee()
    {
        ResultatAmelioration resultat = _partie.AmeliorerTourSelectionnee();
        MessageAction = resultat switch
        {
            ResultatAmelioration.Reussie => "Tour améliorée.",
            ResultatAmelioration.NiveauMaximumAtteint => "Amélioration impossible, tour déjà au niveau max.",
            ResultatAmelioration.OrInsuffisant => $"Il faut plus de {PrixAmeliorationTour} pièces pour améliorer la tour.",
            _ => "Sélectionne une tour à améliorer."
        };

        if (resultat == ResultatAmelioration.Reussie)
        {
            OrDuJoueur = _partie.OrDuJoueur;
            ActualiserCasesEtBoutons();
        }
    }

    public void RevendreTourSelectionnee()
    {
        if (!_partie.RevendreTourSelectionnee())
        {
            return;
        }

        OrDuJoueur = _partie.OrDuJoueur;
        ActualiserCasesEtBoutons();
        MessageAction = "Tour vendue. La case est libre.";
    }

    // La bordure suit la case choisie. Les boutons dépendent de la présence d'une tour.
    private void ActualiserCasesEtBoutons()
    {
        Case? caseChoisie = _partie.CaseSelectionnee;
        Tour? tourChoisie = _partie.TourSelectionnee;
        UneTourEstSelectionnee = tourChoisie != null;
        UneCaseLibreEstSelectionnee = caseChoisie != null && tourChoisie == null;
        if (tourChoisie == null)
        {
            DetailsTourChoisie = "";
        }
        else if (tourChoisie is TourRalentissante tourQuiRalentit)
        {
            DetailsTourChoisie = $"{tourQuiRalentit.Nom} · Niveau {tourQuiRalentit.Niveau} · Vitesse divisée par deux pendant {tourQuiRalentit.DureeRalentissement:0.#} s";
        }
        else
        {
            DetailsTourChoisie = $"{tourChoisie.Nom} · Niveau {tourChoisie.Niveau} · {tourChoisie.DegatsParTir} dégâts par tir";
        }

        foreach (CaseAffichee caseEnCours in CasesDeLaGrille)
        {
            Tour? tourSurLaCase = _partie.TrouverTourSurCase(caseEnCours.CaseDuPlateau);
            caseEnCours.AfficherTour = tourSurLaCase != null;
            caseEnCours.SymboleTour = tourSurLaCase switch
            {
                TourExplosive => "◆",
                TourRalentissante => "■",
                null => "",
                _ => "▲"
            };
            caseEnCours.EstSelectionnee = caseEnCours.CaseDuPlateau == caseChoisie;
        }
    }

    public void MettreAJour(double secondesEcoulees)
    {
        if (_partie.Ennemis.Count == 0)
        {
            return;
        }

        _partie.MettreAJour(secondesEcoulees);
        VieBase = _partie.VieBase;
        AfficherEnnemis();
    }

    private void AfficherEnnemis()
    {
        List<Case> casesAvecEnnemi = new List<Case>();

        foreach (Ennemi ennemiEnCours in _partie.Ennemis)
        {
            casesAvecEnnemi.Add(_partie.ObtenirCaseEnnemi(ennemiEnCours));
        }

        foreach (CaseAffichee caseEnCours in CasesDeLaGrille)
        {
            caseEnCours.AfficherEnnemi = casesAvecEnnemi.Contains(caseEnCours.CaseDuPlateau);
        }
    }
}
