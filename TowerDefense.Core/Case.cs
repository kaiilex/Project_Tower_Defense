namespace TowerDefense.Core;

public class Case
{
    private int _ligne;          //_... champ private
    private int _colonne;
    private TypeCase _type;

    public Case(int ligne, int colonne, TypeCase type)
    {
        _ligne = ligne;
        _colonne = colonne;
        _type = type;
    }


    public (int Ligne, int Colonne) Position
    {
        get { return (_ligne,_colonne);}
    }

        public TypeCase TypeDeCase
    {
        get { return _type;}
    }
    
}