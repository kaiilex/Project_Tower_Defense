// pour test le fonctionnement de la carte dotnet run --file .\VerifierCarte.cs
#:property PublishAot=false
#:project TowerDefense.Core/TowerDefense.Core.csproj
using TowerDefense.Core;

Carte carte = Carte.ChargerDepuisFichier("carte.txt");

Console.WriteLine(carte.ObtenirCase(0, 0).TypeDeCase);
Console.WriteLine(carte.ObtenirCase(1, 0).TypeDeCase);
Console.WriteLine(carte.ObtenirCase(1, 7).TypeDeCase);
Console.WriteLine(carte.TrouverDepart().Position);

var trajet = carte.ConstruireTrajet();

Console.WriteLine($"Nombre de cases du trajet : {trajet.Count}");

foreach (Case caseDuTrajet in trajet)
{
    Console.WriteLine($"{caseDuTrajet.Position} - {caseDuTrajet.TypeDeCase}");
}