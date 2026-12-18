//test compile c

namespace TowerDefense.Core;

public class Ennemi
{
    private double _vitesse;          //_... champ private
    private int _vie;
    private double _progression = 0.0;
    private double _secondesDeRalentissement;
    private int _degatsALaBase;

    public TypeEnnemi Type { get; } = TypeEnnemi.Normal;

    public Ennemi(double vitesse, int vieInit, int degatsALaBase = 3)
    {
        _vitesse=vitesse;
        _vie = vieInit;
        _degatsALaBase = degatsALaBase;
    }

    // Le type fixe la vitesse et les dégâts à la base. La vague fixe les PV de départ.
    public Ennemi(TypeEnnemi typeChoisi, int vieInit)
        : this(ObtenirVitesseDuType(typeChoisi), vieInit, degatsALaBase: typeChoisi == TypeEnnemi.Boss ? 6 : 3)
    {
        Type = typeChoisi;
    }

    private static double ObtenirVitesseDuType(TypeEnnemi typeChoisi)
    {
        return typeChoisi switch
        {
            TypeEnnemi.Normal => 1.0,
            TypeEnnemi.Rapide => 2.25,
            TypeEnnemi.Resistant => 0.65,
            TypeEnnemi.Boss => 0.75,
            _ => throw new ArgumentOutOfRangeException(nameof(typeChoisi))
        };
    }

    
    public void SubirDegats(int DegatSubit)
    {
        _vie = _vie - DegatSubit;

        if (_vie < 0)
        {
            _vie = 0;
        }
    }

    // Un nouveau tir peut prolonger l'effet. La vitesse reste divisée par deux.
    public void RalentirPendant(double dureeEnSecondes)
    {
        _secondesDeRalentissement = Math.Max(_secondesDeRalentissement, dureeEnSecondes);
    }

    public void Avancer(double secondesEcoulees)
    {
        // Si l'effet se termine pendant ce déplacement, le reste se fait à vitesse normale.
        double secondesAuRalenti = Math.Clamp(secondesEcoulees, 0.0, _secondesDeRalentissement);
        double secondesAVitesseNormale = secondesEcoulees - secondesAuRalenti;
        double distanceAuRalenti = (_vitesse / 2.0) * secondesAuRalenti;
        double distanceAVitesseNormale = _vitesse * secondesAVitesseNormale;

        _progression += distanceAuRalenti + distanceAVitesseNormale;
        _secondesDeRalentissement -= secondesAuRalenti;
    }

    public int VieActuel
    {
        get { return _vie;}
    }
    public double Progression
    {
        get { return _progression; }
    }
    public int DegatsALaBase
{
    get { return _degatsALaBase; }
}
}
