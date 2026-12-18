namespace TowerDefense.Core;

public class TourExplosive : Tour
{
    private const double DistanceExplosion = 0.5;

    public TourExplosive(Case emplacementChoisi)
        : base(emplacementChoisi, portee: 2.0, degats: 8, intervalleEntreTirs: 2.0)
    {
    }

    public override string Nom => "Tour explosive";

    // Compare la progression des ennemis pour mesurer leur écart le long du chemin.
    protected override void AppliquerEffetDuTir(Ennemi cible, IReadOnlyList<Ennemi> ennemisSurLeTrajet)
    {
        cible.SubirDegats(DegatsParTir);

        foreach (Ennemi ennemiProche in ennemisSurLeTrajet)
        {
            double ecartSurLeChemin = Math.Abs(ennemiProche.Progression - cible.Progression);
            if (ennemiProche != cible && ecartSurLeChemin <= DistanceExplosion)
            {
                ennemiProche.SubirDegats(DegatsParTir);
            }
        }
    }
}
