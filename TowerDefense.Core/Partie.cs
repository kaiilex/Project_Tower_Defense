namespace TowerDefense.Core;

public class Partie
{
    public const int PrixConstructionTour = 25;
    public const int PrixReventeTour = 12;
    public const int PrixAmeliorationTour = 40;
    public const int RecompenseParEnnemiElimine = 5;
    private const int IntervalleEntreBoss = 5;

    private readonly Carte _carte;
    private readonly List<Ennemi> _ennemis = new List<Ennemi>();
    private readonly List<Case> _trajet;
    private readonly List<Tour> _toursInstallees = new List<Tour>();
    private readonly Vague[] _vagues;
    private Vague? _vagueLancee;
    private double _tempsDeJeu;
    private readonly int _vieBaseInitiale;
    private int _vieBase;
    private int _orDuJoueur = 100;

    public int VieBase => _vieBase;
    public int DegatsSubisParLaBase => _vieBaseInitiale - _vieBase;
    public int OrDuJoueur => _orDuJoueur;
    public IReadOnlyList<Ennemi> Ennemis => _ennemis;
    public IReadOnlyList<Tour> ToursInstallees => _toursInstallees;
    public Case? CaseSelectionnee { get; private set; }
    public int NumeroVague { get; private set; }
    public int VaguesTerminees { get; private set; }
    public int NombreVagues => _vagues.Length;
    public bool VagueEnCours => _vagueLancee != null;
    public bool PeutLancerVague => !VagueEnCours && NumeroVague < NombreVagues && _vieBase > 0;
    public bool PartieTerminee => _vieBase <= 0 || (NombreVagues > 0 && VaguesTerminees == NombreVagues);

    // La tour sélectionnée est celle qui occupe la case choisie, si elle existe.
    public Tour? TourSelectionnee
    {
        get
        {
            Case? caseChoisie = CaseSelectionnee;
            if (caseChoisie == null)
            {
                return null;
            }

            return TrouverTourSurCase(caseChoisie);
        }
    }

    public Partie(Carte carte, int vieBase, IReadOnlyList<Vague>? vaguesConfigurees = null)
    {
        _carte = carte;
        _trajet = carte.ConstruireTrajet();
        _vieBaseInitiale = vieBase;
        _vieBase = vieBase;
        _vagues = vaguesConfigurees?.ToArray() ?? Array.Empty<Vague>();
    }

    // On réutilise la configuration, et le constructeur remet les compteurs à leur valeur de départ.
    public Partie CreerNouvellePartie()
    {
        return new Partie(_carte, _vieBaseInitiale, _vagues);
    }

    public void AjouterEnnemi(Ennemi ennemi)
    {
        _ennemis.Add(ennemi);
    }

    // NumeroVague compte les vagues déjà lancées. La prochaine se trouve à cet indice.
    public void LancerVague()
    {
        if (!PeutLancerVague)
        {
            return;
        }

        int prochaineVague = NumeroVague + 1;
        bool avecBoss = EstUneVagueDeBoss(prochaineVague);
        _vagueLancee = _vagues[NumeroVague].CreerVagueNeuve(avecBoss);
        NumeroVague = prochaineVague;
    }

    // Le reste de la division vaut zéro pour les vagues 5, 10, 15, etc.
    public static bool EstUneVagueDeBoss(int numeroDeVague)
    {
        return numeroDeVague > 0 && numeroDeVague % IntervalleEntreBoss == 0;
    }

    // Vérifie si le joueur peut construire ici et renvoie le résultat de la tentative.
    public ResultatConstruction EssayerConstruireTour(int ligne, int colonne, TypeTour typeChoisi = TypeTour.Simple)
    {
        Case? emplacement = TrouverCaseConstructible(ligne, colonne);
        if (emplacement == null)
        {
            return ResultatConstruction.EmplacementInvalide;
        }

        if (TrouverTourSurCase(emplacement) != null)
        {
            return ResultatConstruction.CaseOccupee;
        }

        if (_orDuJoueur < PrixConstructionTour)
        {
            return ResultatConstruction.OrInsuffisant;
        }

        // Toutes les vérifications ont réussi. On ajoute la tour, puis on la paie.
        Tour nouvelleTour = typeChoisi switch
        {
            TypeTour.Simple => new Tour(emplacement, portee: 2.0, degats: 5, intervalleEntreTirs: 1.0),
            TypeTour.Explosive => new TourExplosive(emplacement),
            TypeTour.Ralentissante => new TourRalentissante(emplacement),
            _ => throw new ArgumentOutOfRangeException(nameof(typeChoisi))
        };
        _toursInstallees.Add(nouvelleTour);
        _orDuJoueur -= PrixConstructionTour;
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

    // Mémorise la case du joueur. Sur le chemin ou une case Rien, la sélection est effacée.
    public void SelectionnerCase(int ligne, int colonne)
    {
        CaseSelectionnee = TrouverCaseConstructible(ligne, colonne);
    }

    // La carte indique où l'on peut construire. La présence d'une tour est vérifiée séparément.
    private Case? TrouverCaseConstructible(int ligne, int colonne)
    {
        if (ligne < 0 || ligne >= _carte.NombreLignes ||
            colonne < 0 || colonne >= _carte.NombreColonnes)
        {
            return null;
        }

        Case emplacement = _carte.ObtenirCase(ligne, colonne);
        if (emplacement.TypeDeCase != TypeCase.Constructible)
        {
            return null;
        }

        return emplacement;
    }

    // Vérifie la sélection, le niveau et le solde avant de modifier la tour et l'or.
    public ResultatAmelioration AmeliorerTourSelectionnee()
    {
        Tour? tourAAmeliorer = TourSelectionnee;
        if (tourAAmeliorer == null)
        {
            return ResultatAmelioration.AucuneTourSelectionnee;
        }

        if (tourAAmeliorer.Niveau == Tour.NiveauMaximum)
        {
            return ResultatAmelioration.NiveauMaximumAtteint;
        }

        // Il faut strictement plus de 40 pièces pour améliorer la tour.
        if (_orDuJoueur <= PrixAmeliorationTour)
        {
            return ResultatAmelioration.OrInsuffisant;
        }

        tourAAmeliorer.PasserAuNiveauMaximum();
        _orDuJoueur -= PrixAmeliorationTour;
        return ResultatAmelioration.Reussie;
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
        CaseSelectionnee = null;
        _orDuJoueur += PrixReventeTour;
        return true;
    }

    // Le bouton alterne entre les deux règles pour la tour choisie.
    public bool ChangerCiblageTourSelectionnee()
    {
        Tour? tourChoisie = TourSelectionnee;
        if (tourChoisie == null)
        {
            return false;
        }

        if (tourChoisie.StrategieCiblage is CiblagePlusAvance)
        {
            tourChoisie.StrategieCiblage = new CiblageMoinsDeVie();
        }
        else
        {
            tourChoisie.StrategieCiblage = new CiblagePlusAvance();
        }

        return true;
    }

    // Les ennemis déjà présents avancent avant que les nouveaux apparaissent au départ.
    public void MettreAJour(double secondesEcoulees)
    {
        if (_vieBase <= 0)
        {
            return;
        }

        _tempsDeJeu += secondesEcoulees;
        FaireAvancerLesEnnemis(secondesEcoulees);

        if (_vieBase == 0)
        {
            _vagueLancee = null;
            return;
        }

        Vague? vagueActuelle = _vagueLancee;
        vagueActuelle?.FaireApparaitreEnnemis(secondesEcoulees, _ennemis);
        FaireTirerLesTours();

        // RemoveAll renvoie le nombre d'ennemis éliminés retirés de la liste.
        int nombreEnnemisElimines = _ennemis.RemoveAll(ennemi => ennemi.VieActuel == 0);
        _orDuJoueur += nombreEnnemisElimines * RecompenseParEnnemiElimine;

        // Une liste vide entre deux apparitions ne suffit pas pour terminer la vague.
        if (vagueActuelle != null && vagueActuelle.TousLesEnnemisSontApparus && _ennemis.Count == 0)
        {
            VaguesTerminees++;
            _vagueLancee = null;
        }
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
            Ennemi? cibleRetenue = ChoisirCiblePour(tour);
            if (cibleRetenue != null)
            {
                var positionCible = ObtenirPositionEnnemi(cibleRetenue);
                tour.EssayerTirer(cibleRetenue, positionCible, _tempsDeJeu, _ennemis);
            }
        }
    }

    // Parmi les ennemis en vie et à portée, la stratégie décide lequel passer en priorité.
    private Ennemi? ChoisirCiblePour(Tour tour)
    {
        Ennemi? cibleRetenue = null;
        foreach (Ennemi ennemiExamine in _ennemis)
        {
            var positionEnnemi = ObtenirPositionEnnemi(ennemiExamine);
            if (ennemiExamine.VieActuel <= 0 || !tour.EstAPortee(positionEnnemi.Ligne, positionEnnemi.Colonne))
            {
                continue;
            }

            if (cibleRetenue == null || tour.StrategieCiblage.EstPrioritaire(ennemiExamine, cibleRetenue))
            {
                cibleRetenue = ennemiExamine;
            }
        }

        return cibleRetenue;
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
