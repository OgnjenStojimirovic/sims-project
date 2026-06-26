namespace StanoviApp.Models;

// Stan u zgradi. Broj stana je jedinstven u okviru jedne zgrade.
public class Stan
{
    public int BrojStana { get; set; }
    public string Opis { get; set; } = string.Empty;
    public int BrojSoba { get; set; }
    public int MaxBrojStanara { get; set; }
    public string SifraZgrade { get; set; } = string.Empty;
}
