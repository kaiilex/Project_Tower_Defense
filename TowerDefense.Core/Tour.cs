namespace TowerDefense.Core;

public class Tour
{
    public const int NiveauMaximum = 2;

    private readonly Case _emplacement;
    private readonly double _rayonDeTir;
    private readonly int _degatsDeBase;
    private readonly double _secondesEntreTirs;
    private double _instantProchainTir = 0.0;

    public Tour(Case emplacementChoisi, double portee, int degats, double intervalleEntreTirs)
    {
        _emplacement = emplacementChoisi;
        _rayonDeTir = portee;
        _degatsDeBase = degats;
        _secondesEntreTirs = intervalleEntreTirs;
    }

    public virtual string Nom => "Tour simple";
    public Case CaseOccupee => _emplacement;
    public double Portee => _rayonDeTir;
    public int Niveau { get; private set; } = 1;
    // Le niveau 2 ajoute 5 dégâts aux tours qui en infligent.
    public virtual int DegatsParTir => _degatsDeBase + 5 * (Niveau - 1);
    public double IntervalleEntreTirs => _secondesEntreTirs;
    public IStrategieCiblage StrategieCiblage { get; internal set; } = new CiblagePlusAvance();

    // Partie appelle cette méthode après avoir vérifié que l'amélioration est possible.
    internal void PasserAuNiveauMaximum()
    {
        Niveau = NiveauMaximum;
    }

    public bool EstAPortee(double ligneCible, double colonneCible)
    {
        var (ligneTour, colonneTour) = _emplacement.Position;

        double ecartLigne = ligneCible - ligneTour;
        double ecartColonne = colonneCible - colonneTour;

        double distance = Math.Sqrt(
            ecartLigne * ecartLigne + ecartColonne * ecartColonne);

        return distance <= _rayonDeTir;
    }

    // Toutes les tours vérifient la portée et la recharge avant de déclencher leur effet.
    public bool EssayerTirer(
        Ennemi cible,
        (double Ligne, double Colonne) positionCible,
        double tempsDeJeu,
        IReadOnlyList<Ennemi>? ennemisSurLeTrajet = null)
    {
        if (cible.VieActuel <= 0 ||
            tempsDeJeu < _instantProchainTir ||
            !EstAPortee(positionCible.Ligne, positionCible.Colonne))
        {
            return false;
        }

        AppliquerEffetDuTir(cible, ennemisSurLeTrajet ?? Array.Empty<Ennemi>());
        _instantProchainTir = tempsDeJeu + _secondesEntreTirs;
        return true;
    }

    // L'effet de la tour simple consiste à toucher seulement la cible.
    protected virtual void AppliquerEffetDuTir(Ennemi cible, IReadOnlyList<Ennemi> ennemisSurLeTrajet)
    {
        cible.SubirDegats(DegatsParTir);
    }

}
