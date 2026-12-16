namespace TowerDefense.Core;

public class CiblagePlusAvance : IStrategieCiblage
{
    public string Nom => "Le plus avancé";

    public bool EstPrioritaire(Ennemi ennemiExamine, Ennemi cibleRetenue)
    {
        return ennemiExamine.Progression > cibleRetenue.Progression;
    }
}
