using StanoviApp.Models;
using StanoviApp.Repositories;

namespace StanoviApp.Services;

// Prijava na sistem i registracija korisnika (stanara i upravnika).
public class AuthService
{
    private readonly KorisnikRepository _korisnici;

    public AuthService(KorisnikRepository korisnici)
    {
        _korisnici = korisnici;
    }

    // Vraća korisnika ako su email i lozinka ispravni, inače null.
    public Korisnik? Prijava(string email, string lozinka)
    {
        var korisnik = _korisnici.NadjiPoEmailu(email);
        if (korisnik is null || korisnik.Lozinka != lozinka)
            return null;

        return korisnik;
    }

    // Registracija stanara. Email i JMBG moraju biti jedinstveni.
    public Korisnik RegistrujStanara(Korisnik noviKorisnik)
    {
        noviKorisnik.Tip = TipKorisnika.Stanar;
        DodajUzProveruJedinstvenosti(noviKorisnik);
        return noviKorisnik;
    }

    // Registracija upravnika od strane administratora.
    public Korisnik RegistrujUpravnika(Korisnik noviKorisnik)
    {
        noviKorisnik.Tip = TipKorisnika.Upravnik;
        DodajUzProveruJedinstvenosti(noviKorisnik);
        return noviKorisnik;
    }

    private void DodajUzProveruJedinstvenosti(Korisnik korisnik)
    {
        Validacija.ProveriKorisnika(korisnik);

        if (_korisnici.NadjiPoEmailu(korisnik.Email) is not null)
            throw new InvalidOperationException("Korisnik sa unetim email-om već postoji.");

        if (_korisnici.NadjiPoJmbg(korisnik.Jmbg) is not null)
            throw new InvalidOperationException("Korisnik sa unetim JMBG-om već postoji.");

        _korisnici.Dodaj(korisnik);
    }
}
