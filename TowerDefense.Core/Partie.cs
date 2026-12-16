namespace TowerDefense.Core;

public class Partie
{
    public const int PrixTourSimple = 25;
    public const int PrixReventeTourSimple = 12;

    private readonly Carte _carte;
    private readonly List<Ennemi> _ennemis = new List<Ennemi>();
    private readonly List<Case> _trajet;
    private readonly List<Tour> _toursInstallees = new List<Tour>();
    private double _tempsDeJeu;
    private int _vieBase;
    private int _orDuJoueur = 100;

    public int VieBase => _vieBase;
    public int OrDuJoueur => _orDuJoueur;
    public IReadOnlyList<Ennemi> Ennemis => _ennemis;
    public IReadOnlyList<Tour> ToursInstallees => _toursInstallees;
    public Tour? TourSelectionnee { get; private set; }

    public Partie(Carte carte, int vieBase)
    {
        _carte = carte;
        _trajet = carte.ConstruireTrajet();
        _vieBase = vieBase;
    }

    public void AjouterEnnemi(Ennemi ennemi)
    {
        _ennemis.Add(ennemi);
    }

    // Vérifie si le joueur peut construire ici et renvoie le résultat de la tentative.
    public ResultatConstruction EssayerConstruireTour(int ligne, int colonne)
    {
        if (ligne < 0 || ligne >= _carte.NombreLignes ||
            colonne < 0 || colonne >= _carte.NombreColonnes)
        {
            return ResultatConstruction.EmplacementInvalide;
        }

        Case emplacement = _carte.ObtenirCase(ligne, colonne);
        if (emplacement.TypeDeCase != TypeCase.Constructible)
        {
            return ResultatConstruction.EmplacementInvalide;
        }

        if (TrouverTourSurCase(emplacement) != null)
        {
            return ResultatConstruction.CaseOccupee;
        }

        if (_orDuJoueur < PrixTourSimple)
        {
            return ResultatConstruction.OrInsuffisant;
        }

        // Toutes les vérifications ont réussi. On ajoute la tour, puis on la paie.
        Tour nouvelleTour = new Tour(emplacement, portee: 2.0, degats: 5, intervalleEntreTirs: 1.0);
        _toursInstallees.Add(nouvelleTour);
        _orDuJoueur -= PrixTourSimple;
        return ResultatConstruction.Reussie;
    }

    // Renvoie la tour qui occupe cette case, ou null si la case est libre.
    public Tour? TrouverTourSurCase(Case emplacement)
    {
        foreach (Tour tour in _toursInstallees)
        {
            if (tour.CaseOccupee == emplacement)
            {
                return tour;
            }
        }

        return null;
    }

    // Un clic ailleurs efface la sélection si aucune tour n'occupe la case cliquée.
    public void SelectionnerTour(Case emplacement)
    {
        TourSelectionnee = TrouverTourSurCase(emplacement);
    }

    // Retire la tour choisie de la liste et crédite l'or seulement après son retrait.
    public bool RevendreTourSelectionnee()
    {
        Tour? tourAVendre = TourSelectionnee;
        if (tourAVendre == null)
        {
            return false;
        }

        _toursInstallees.Remove(tourAVendre);
        TourSelectionnee = null;
        _orDuJoueur += PrixReventeTourSimple;
        return true;
    }

    // À chaque appel du minuteur, les ennemis avancent, les tours tirent et les ennemis éliminés sont retirés.
    public void MettreAJour(double secondesEcoulees)
    {
        _tempsDeJeu += secondesEcoulees;
        FaireAvancerLesEnnemis(secondesEcoulees);
        FaireTirerLesTours();
        _ennemis.RemoveAll(ennemi => ennemi.VieActuel == 0);
    }

    private void FaireAvancerLesEnnemis(double secondesEcoulees)
    {
        // On part de la fin pour pouvoir retirer un ennemi sans décaler ceux qu'il reste à parcourir.
        for (int indice = _ennemis.Count - 1; indice >= 0; indice--)
        {
            Ennemi ennemi = _ennemis[indice];
            ennemi.Avancer(secondesEcoulees);

            if (EnnemiAtteintBase(ennemi))
            {
                int vieApresImpact = _vieBase - ennemi.DegatsALaBase;
                _vieBase = Math.Max(0, vieApresImpact);
                _ennemis.RemoveAt(indice);
            }
        }
    }

    private void FaireTirerLesTours()
    {
        foreach (Tour tour in _toursInstallees)
        {
            foreach (Ennemi ennemi in _ennemis)
            {
                var positionCible = ObtenirPositionEnnemi(ennemi);

                if (tour.EssayerTirer(ennemi, positionCible, _tempsDeJeu))
                {
                    // La tour a tiré. On peut passer à la tour suivante.
                    break;
                }
            }
        }
    }

    public bool EnnemiAtteintBase(Ennemi ennemi)
    {
        return ennemi.Progression >= _trajet.Count - 1;
    }

    // Renvoie la case de la grille sur laquelle afficher le point de l'ennemi.
    public Case ObtenirCaseEnnemi(Ennemi ennemi)
    {
        int indiceDuTrajet = (int)ennemi.Progression;
        int indiceValide = Math.Clamp(indiceDuTrajet, 0, _trajet.Count - 1);

        return _trajet[indiceValide];
    }

    // Calcule la position entre deux cases pour que la tour puisse mesurer sa distance à l'ennemi.
    public (double Ligne, double Colonne) ObtenirPositionEnnemi(Ennemi ennemi)
    {
        int dernierIndice = _trajet.Count - 1;
        double progressionSurTrajet = Math.Clamp(ennemi.Progression, 0.0, dernierIndice);

        int indiceActuel = (int)progressionSurTrajet;
        int indiceSuivant = Math.Min(indiceActuel + 1, dernierIndice);
        double fractionParcourue = progressionSurTrajet - indiceActuel;

        var (ligneActuelle, colonneActuelle) = _trajet[indiceActuel].Position;
        var (ligneSuivante, colonneSuivante) = _trajet[indiceSuivant].Position;

        double ligneReelle = ligneActuelle + (ligneSuivante - ligneActuelle) * fractionParcourue;
        double colonneReelle = colonneActuelle + (colonneSuivante - colonneActuelle) * fractionParcourue;

        return (ligneReelle, colonneReelle);
    }
}
