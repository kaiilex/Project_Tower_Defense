using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.Generic;
using TowerDefense.Core;

namespace TowerDefense.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private readonly Partie _partie;
    private bool _premierEnnemiAjoute;

    [ObservableProperty]
    public partial string MessageAction { get; set; } = "Clique sur une case constructible pour poser une tour.";

    [ObservableProperty]
    public partial int VieBase { get; set; }

    [ObservableProperty]
    public partial int OrDuJoueur { get; set; }

    [ObservableProperty]
    public partial bool PeutRevendreTour { get; set; }

    public int PrixTourSimple => Partie.PrixTourSimple;
    public int PrixReventeTourSimple => Partie.PrixReventeTourSimple;

    public List<CaseAffichee> CasesAffichees { get; } = new List<CaseAffichee>();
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
                CasesAffichees.Add(new CaseAffichee(caseDuPlateau));
            }
        }
    }

    // Un clic sélectionne la tour présente ou tente d'en construire une si la case est libre.
    public void CliquerSurCase(CaseAffichee caseCliquee)
    {
        _partie.SelectionnerTour(caseCliquee.CaseDuPlateau);
        if (_partie.TourSelectionnee != null)
        {
            MessageAction = "Tour sélectionnée.";
        }
        else
        {
            ConstruireTourSurCase(caseCliquee);
        }

        AfficherTours();
    }

    private void ConstruireTourSurCase(CaseAffichee caseCliquee)
    {
        (int ligne, int colonne) = caseCliquee.CaseDuPlateau.Position;
        ResultatConstruction resultat = _partie.EssayerConstruireTour(ligne, colonne);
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

        if (!_premierEnnemiAjoute)
        {
            _partie.AjouterEnnemi(new Ennemi(1.0, 10));
            _premierEnnemiAjoute = true;
            AfficherEnnemis();
        }
    }

    public void RevendreTourSelectionnee()
    {
        if (!_partie.RevendreTourSelectionnee())
        {
            return;
        }

        OrDuJoueur = _partie.OrDuJoueur;
        AfficherTours();
        MessageAction = "Tour vendue. La case est libre.";
    }

    // Met à jour les triangles, la bordure de sélection et le bouton de revente.
    private void AfficherTours()
    {
        Tour? tourSelectionnee = _partie.TourSelectionnee;
        PeutRevendreTour = tourSelectionnee != null;

        foreach (CaseAffichee caseAffichee in CasesAffichees)
        {
            Tour? tour = _partie.TrouverTourSurCase(caseAffichee.CaseDuPlateau);
            caseAffichee.AfficherTour = tour != null;
            caseAffichee.EstSelectionnee = tour != null && tour == tourSelectionnee;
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
        List<Case> casesOccupees = new List<Case>();

        foreach (Ennemi ennemi in _partie.Ennemis)
        {
            casesOccupees.Add(_partie.ObtenirCaseEnnemi(ennemi));
        }

        foreach (CaseAffichee caseVisuelle in CasesAffichees)
        {
            caseVisuelle.AfficherEnnemi = casesOccupees.Contains(caseVisuelle.CaseDuPlateau);
        }
    }
}
