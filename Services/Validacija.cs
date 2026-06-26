using System.Text.RegularExpressions;
using StanoviApp.Models;

namespace StanoviApp.Services;

// Centralizovane provere ispravnosti unosa.
// Svaka metoda baca InvalidOperationException sa jasnom porukom,
// koju GUI hvata i prikazuje korisniku.
public static class Validacija
{
    public static void ProveriKorisnika(Korisnik k)
    {
        Obavezno(k.Jmbg, "JMBG");
        Obavezno(k.Email, "Email");
        Obavezno(k.Lozinka, "Lozinka");
        Obavezno(k.Ime, "Ime");
        Obavezno(k.Prezime, "Prezime");
        Obavezno(k.MobilniTelefon, "Mobilni telefon");

        if (!Regex.IsMatch(k.Jmbg, @"^\d{13}$"))
            throw new InvalidOperationException("JMBG mora imati tačno 13 cifara.");

        if (!Regex.IsMatch(k.Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            throw new InvalidOperationException("Email nije u ispravnom formatu (primer: ime@domen.com).");

        if (!Regex.IsMatch(k.MobilniTelefon, @"^\+?\d{6,15}$"))
            throw new InvalidOperationException("Mobilni telefon mora sadržati 6-15 cifara (opciono sa +).");
    }

    public static void ProveriZgradu(Zgrada z)
    {
        Obavezno(z.Sifra, "Šifra");
        Obavezno(z.Ulica, "Ulica");
        Obavezno(z.Broj, "Broj");
        Obavezno(z.Naselje, "Naselje");
        Obavezno(z.Grad, "Grad");
        Obavezno(z.Drzava, "Država");
        Obavezno(z.JmbgUpravnika, "JMBG upravnika");

        if (z.BrojSpratova < 1)
            throw new InvalidOperationException("Broj spratova mora biti veći od 0.");

        if (!Regex.IsMatch(z.JmbgUpravnika, @"^\d{13}$"))
            throw new InvalidOperationException("JMBG upravnika mora imati tačno 13 cifara.");
    }

    public static void ProveriStan(Stan s)
    {
        if (s.BrojStana < 1)
            throw new InvalidOperationException("Broj stana mora biti veći od 0.");

        if (s.BrojSoba < 1)
            throw new InvalidOperationException("Broj soba mora biti veći od 0.");

        if (s.MaxBrojStanara < 1)
            throw new InvalidOperationException("Maksimalan broj stanara mora biti veći od 0.");
    }

    private static void Obavezno(string vrednost, string naziv)
    {
        if (string.IsNullOrWhiteSpace(vrednost))
            throw new InvalidOperationException($"Polje '{naziv}' je obavezno.");
    }
}
