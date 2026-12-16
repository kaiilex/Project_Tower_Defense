namespace TowerDefense.Core;

public class TourRalentissante : Tour
{
    public TourRalentissante(Case emplacementChoisi)
        : base(emplacementChoisi, portee: 2.0, degats: 0, intervalleEntreTirs: 1.0)
    {
    }

    public override string Nom => "Tour ralentissante";
    public override int DegatsParTir => 0;
    public double DureeRalentissement => 1.0 + 0.5 * (Niveau - 1);

    // Le tir ralentit seulement sa cible. Une amélioration prolonge l'effet.
    protected override void AppliquerEffetDuTir(Ennemi cible, IReadOnlyList<Ennemi> ennemisSurLeTrajet)
    {
        cible.RalentirPendant(DureeRalentissement);
    }
}
