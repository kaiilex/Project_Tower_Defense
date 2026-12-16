//test compile c

namespace TowerDefense.Core;

public class Ennemi
{
    private double _vitesse;          //_... champ private
    private int _vie;
    private double _progression = 0.0;
    private double _secondesDeRalentissement;
    private int _degatsALaBase;

    public Ennemi(double vitesse, int vieInit, int degatsALaBase = 3)
    {
        _vitesse=vitesse;
        _vie = vieInit;
        _degatsALaBase = degatsALaBase;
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
