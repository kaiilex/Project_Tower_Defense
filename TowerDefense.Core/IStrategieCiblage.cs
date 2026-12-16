namespace TowerDefense.Core;

// Chaque stratégie compare deux ennemis qui sont en vie et à portée de la tour.
public interface IStrategieCiblage
{
    string Nom { get; }
    bool EstPrioritaire(Ennemi ennemiExamine, Ennemi cibleRetenue);
}
