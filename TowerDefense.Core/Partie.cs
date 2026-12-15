namespace TowerDefense.Core;

public class Partie
{
    private readonly List<Case> _trajet;
    private int _vieBase;

    public Partie(Carte carte, int vieBase)
    {
        _trajet = carte.ConstruireTrajet();
        _vieBase = vieBase;
    }

    public int VieBase => _vieBase;

    public bool EnnemiAtteintBase(Ennemi ennemi)
    {
        return ennemi.Progression >= _trajet.Count - 1;
    }
}