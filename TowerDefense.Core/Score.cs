namespace TowerDefense.Core;

public class Score
{
    public int VaguesTerminees { get; }
    public int DegatsSubisParLaBase { get; }

    public Score(int vaguesTerminees, int degatsSubisParLaBase)
    {
        VaguesTerminees = vaguesTerminees;
        DegatsSubisParLaBase = degatsSubisParLaBase;
    }
}
