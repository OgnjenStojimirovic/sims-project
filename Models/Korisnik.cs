namespace StanoviApp.Models;

// Korisnik sistema. JMBG i email su jedinstveni.
public class Korisnik
{
    public string Jmbg { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Lozinka { get; set; } = string.Empty;
    public string Ime { get; set; } = string.Empty;
    public string Prezime { get; set; } = string.Empty;
    public string MobilniTelefon { get; set; } = string.Empty;
    public TipKorisnika Tip { get; set; }

    public string PunoIme => $"{Ime} {Prezime}";
}
