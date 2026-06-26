namespace StanoviApp.Models;

// Zahtev stanara za pristup stanu u nekoj zgradi.
public class Zahtev
{
    public int Id { get; set; }
    public string JmbgStanara { get; set; } = string.Empty;
    public string SifraZgrade { get; set; } = string.Empty;
    public int BrojStana { get; set; }
    public DateTime DatumKreiranja { get; set; }
    public StatusZahteva Status { get; set; } = StatusZahteva.CekaOdobrenje;
    public string RazlogOdbijanja { get; set; } = string.Empty;

    // Tekstualni opis statusa za prikaz u tabeli.
    public string StatusOpis => Status switch
    {
        StatusZahteva.CekaOdobrenje => "Čeka odobrenje",
        StatusZahteva.Potvrdjen => "Potvrđen",
        StatusZahteva.Odbijen => "Odbijen",
        _ => Status.ToString()
    };
}
