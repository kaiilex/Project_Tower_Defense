namespace TowerDefense.Core;

public class Tour
{
    private readonly Case _emplacement;
    private readonly double _rayonDeTir;
    private readonly int _degatsInfliges;
    private readonly double _secondesEntreTirs;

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
}
