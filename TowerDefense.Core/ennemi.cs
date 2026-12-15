//test compile c

namespace TowerDefense.Core;

public class Ennemi
{
    private double _vitesse;          //_... champ private
    private int _vie;
    private double _progression = 0.0;

    public Ennemi(double vitesse, int vieInit)
    {
        _vitesse=vitesse;
        _vie = vieInit;
    }

    
    public void SubirDegats(int DegatSubit)
    {
        _vie = _vie - DegatSubit;

        if (_vie < 0)
        {
            _vie = 0;
        }
    }

    public void Avancer(double secondesEcoulees)
    {
        _progression = _progression + _vitesse * secondesEcoulees;
    }

     public int VieActuel
    {
        get { return _vie;}
    }
    public double Progression
    {
        get { return _progression; }
    }

}
