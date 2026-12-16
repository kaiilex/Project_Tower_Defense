namespace TowerDefense.Core;

public class CiblageMoinsDeVie : IStrategieCiblage
{
    public string Nom => "Le moins de PV";

    public bool EstPrioritaire(Ennemi ennemiExamine, Ennemi cibleRetenue)
    {
        return ennemiExamine.VieActuel < cibleRetenue.VieActuel;
    }
}
