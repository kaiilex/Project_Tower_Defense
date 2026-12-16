namespace TowerDefense.Core;

public class Classement
{
    private const int NombreScoresAffiches = 5;
    private readonly string _cheminDuFichier;

    public Classement(string cheminDuFichier)
    {
        _cheminDuFichier = cheminDuFichier;
    }

    // Chaque partie terminée ajoute une ligne au fichier, au format vagues:PV perdus.
    public void Enregistrer(Score nouveauScore)
    {
        string? dossier = Path.GetDirectoryName(_cheminDuFichier);
        if (!string.IsNullOrEmpty(dossier))
        {
            Directory.CreateDirectory(dossier);
        }

        string ligne = $"{nouveauScore.VaguesTerminees}:{nouveauScore.DegatsSubisParLaBase}";
        File.AppendAllText(_cheminDuFichier, ligne + Environment.NewLine);
    }

    public List<Score> LireMeilleursScores()
    {
        List<Score> scoresLus = new List<Score>();
        if (!File.Exists(_cheminDuFichier))
        {
            return scoresLus;
        }

        foreach (string ligne in File.ReadAllLines(_cheminDuFichier))
        {
            string[] valeurs = ligne.Split(':');
            if (valeurs.Length == 2 &&
                int.TryParse(valeurs[0], out int vaguesTerminees) && vaguesTerminees >= 0 &&
                int.TryParse(valeurs[1], out int degatsSubis) && degatsSubis >= 0)
            {
                scoresLus.Add(new Score(vaguesTerminees, degatsSubis));
            }
        }

        // À nombre de vagues égal, la base la moins endommagée passe devant.
        return scoresLus
            .OrderByDescending(score => score.VaguesTerminees)
            .ThenBy(score => score.DegatsSubisParLaBase)
            .Take(NombreScoresAffiches)
            .ToList();
    }
}
