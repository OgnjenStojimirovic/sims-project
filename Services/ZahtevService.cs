using StanoviApp.Models;
using StanoviApp.Repositories;

namespace StanoviApp.Services;

// Kreiranje, prikaz, povlačenje i obrada zahteva za pristup stanu.
public class ZahtevService
{
    private readonly ZahtevRepository _zahtevi;
    private readonly ZgradaRepository _zgrade;

    public ZahtevService(ZahtevRepository zahtevi, ZgradaRepository zgrade)
    {
        _zahtevi = zahtevi;
        _zgrade = zgrade;
    }

    // Da li je za dati stan već učlanjen (potvrđen) neki stanar.
    public bool PostojiUclanjenStanar(string sifraZgrade, int brojStana) =>
        _zahtevi.ZahteviZgrade(sifraZgrade)
            .Any(z => z.BrojStana == brojStana && z.Status == StatusZahteva.Potvrdjen);

    public Zahtev KreirajZahtev(string jmbgStanara, string sifraZgrade, int brojStana)
    {
        var zahtev = new Zahtev
        {
            JmbgStanara = jmbgStanara,
            SifraZgrade = sifraZgrade,
            BrojStana = brojStana,
            DatumKreiranja = DateTime.Now,
            Status = StatusZahteva.CekaOdobrenje
        };

        _zahtevi.Dodaj(zahtev);
        return zahtev;
    }

    public List<Zahtev> ZahteviStanara(string jmbgStanara, StatusZahteva? filter = null) =>
        Filtriraj(_zahtevi.ZahteviStanara(jmbgStanara), filter);

    public void PovuciZahtev(int id, string jmbgStanara)
    {
        var zahtev = _zahtevi.NadjiPoId(id)
            ?? throw new InvalidOperationException("Zahtev ne postoji.");

        if (zahtev.JmbgStanara != jmbgStanara)
            throw new InvalidOperationException("Možete povući samo svoje zahteve.");

        if (zahtev.Status != StatusZahteva.CekaOdobrenje)
            throw new InvalidOperationException("Moguće je povući samo zahteve na čekanju.");

        _zahtevi.Obrisi(id);
    }

    // Zahtevi za sve zgrade jednog upravnika (na čekanju + potvrđeni).
    public List<Zahtev> ZahteviZaUpravnika(string jmbgUpravnika, StatusZahteva? filter = null)
    {
        var mojeSifre = _zgrade.ZgradeUpravnika(jmbgUpravnika)
            .Select(z => z.Sifra)
            .ToHashSet();

        var zahtevi = _zahtevi.SviZahtevi()
            .Where(z => mojeSifre.Contains(z.SifraZgrade))
            .Where(z => z.Status != StatusZahteva.Odbijen)
            .ToList();

        return Filtriraj(zahtevi, filter);
    }

    public List<Zahtev> ZahteviZaZgradu(string sifraZgrade, StatusZahteva? filter = null)
    {
        var zahtevi = _zahtevi.ZahteviZgrade(sifraZgrade)
            .Where(z => z.Status != StatusZahteva.Odbijen)
            .ToList();

        return Filtriraj(zahtevi, filter);
    }

    public void PotvrdiZahtev(int id)
    {
        var zahtev = DohvatiNaCekanju(id);
        zahtev.Status = StatusZahteva.Potvrdjen;
        _zahtevi.Izmeni(zahtev);
    }

    public void OdbijZahtev(int id, string razlog)
    {
        if (string.IsNullOrWhiteSpace(razlog))
            throw new InvalidOperationException("Obrazloženje odbijanja je obavezno.");

        var zahtev = DohvatiNaCekanju(id);
        zahtev.Status = StatusZahteva.Odbijen;
        zahtev.RazlogOdbijanja = razlog.Trim();
        _zahtevi.Izmeni(zahtev);
    }

    private Zahtev DohvatiNaCekanju(int id)
    {
        var zahtev = _zahtevi.NadjiPoId(id)
            ?? throw new InvalidOperationException("Zahtev ne postoji.");

        if (zahtev.Status != StatusZahteva.CekaOdobrenje)
            throw new InvalidOperationException("Moguće je obraditi samo zahteve na čekanju.");

        return zahtev;
    }

    private static List<Zahtev> Filtriraj(List<Zahtev> zahtevi, StatusZahteva? filter) =>
        filter is null
            ? zahtevi
            : zahtevi.Where(z => z.Status == filter).ToList();
}
