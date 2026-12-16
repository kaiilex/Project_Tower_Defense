namespace TowerDefense.Core;

public class Tour
{
    private readonly Case _emplacement;
    private readonly double _rayonDeTir;
    private readonly int _degatsInfliges;
    private readonly double _secondesEntreTirs;
    private double _instantProchainTir = 0.0;

    public Tour(Case emplacementChoisi, double portee, int degats, double intervalleEntreTirs)
    {
        _emplacement = emplacementChoisi;
        _rayonDeTir = portee;
        _degatsInfliges = degats;
        _secondesEntreTirs = intervalleEntreTirs;
    }

    public Case CaseOccupee => _emplacement;
    public double Portee => _rayonDeTir;
    public int DegatsParTir => _degatsInfliges;
    public double IntervalleEntreTirs => _secondesEntreTirs;

    public bool EstAPortee(double ligneCible, double colonneCible)
    {
        var (ligneTour, colonneTour) = _emplacement.Position;

        double ecartLigne = ligneCible - ligneTour;
        double ecartColonne = colonneCible - colonneTour;

        double distance = Math.Sqrt(
            ecartLigne * ecartLigne + ecartColonne * ecartColonne);

        return distance <= _rayonDeTir;
    }

    public bool EssayerTirer(Ennemi cible,(double Ligne, double Colonne) positionCible,double tempsDeJeu)
    {
        if (cible.VieActuel <= 0 ||
            tempsDeJeu < _instantProchainTir ||
            !EstAPortee(positionCible.Ligne, positionCible.Colonne))
        {
            return false;
        }

        cible.SubirDegats(_degatsInfliges);
        _instantProchainTir = tempsDeJeu + _secondesEntreTirs;
        return true;
    }

}
