namespace StanoviApp.Models;

// Zgrada koju unosi administrator, a odobrava upravnik.
public class Zgrada
{
    public string Sifra { get; set; } = string.Empty;

    // Adresa = ulica + broj
    public string Ulica { get; set; } = string.Empty;
    public string Broj { get; set; } = string.Empty;

    public string Naselje { get; set; } = string.Empty;

    // Lokacija = grad + drzava
    public string Grad { get; set; } = string.Empty;
    public string Drzava { get; set; } = string.Empty;

    public int BrojSpratova { get; set; }
    public string JmbgUpravnika { get; set; } = string.Empty;
    public StatusZgrade Status { get; set; } = StatusZgrade.NaCekanju;

    public string Adresa => $"{Ulica} {Broj}";
    public string Lokacija => $"{Grad}, {Drzava}";

    // Kratak prikaz za padajuće liste (combo box).
    public string Prikaz => $"{Sifra} - {Adresa}, {Naselje}";
}
