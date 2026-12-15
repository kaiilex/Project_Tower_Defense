namespace TowerDefense.Core;


public class Carte 
{
    private Case[,] _cases;

    public Carte (int nombreLignes,int nombreColonnes)
    {
        _cases = new Case[nombreLignes,nombreColonnes];
    }

}