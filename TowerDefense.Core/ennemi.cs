//test compile dotnet build .\TowerDefense.Core

namespace TowerDefense.Core;

public class Ennemi
{
    private double _vitesse = 2.0;          //_... champ private
    private double _progression = 0.0;

    public void Avancer(double secondesEcoulees)
    {
        _progression = _progression + _vitesse * secondesEcoulees;
    }
    public double Progression
    {
        get { return _progression; }
    }

}
