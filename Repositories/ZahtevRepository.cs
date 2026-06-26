using System.Globalization;
using StanoviApp.Models;

namespace StanoviApp.Repositories;

public class ZahtevRepository : FileRepository<Zahtev>
{
    public ZahtevRepository() : base("zahtevi.csv") { }

    protected override string Zaglavlje =>
        "Id;JmbgStanara;SifraZgrade;BrojStana;DatumKreiranja;Status;RazlogOdbijanja";

    protected override string USlog(Zahtev z) => Red(
        Broj(z.Id), Polje(z.JmbgStanara), Polje(z.SifraZgrade), Broj(z.BrojStana),
        z.DatumKreiranja.ToString("o", CultureInfo.InvariantCulture),
        z.Status.ToString(), Polje(z.RazlogOdbijanja));

    protected override Zahtev IzSloga(string[] p) => new()
    {
        Id = Broj(p[0]),
        JmbgStanara = p[1],
        SifraZgrade = p[2],
        BrojStana = Broj(p[3]),
        DatumKreiranja = DateTime.Parse(p[4], CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind),
        Status = Enum.Parse<StatusZahteva>(p[5]),
        RazlogOdbijanja = p.Length > 6 ? p[6] : string.Empty
    };

    public List<Zahtev> SviZahtevi() => UcitajSve();

    public List<Zahtev> ZahteviStanara(string jmbgStanara) =>
        UcitajSve().Where(z => z.JmbgStanara == jmbgStanara).ToList();

    public List<Zahtev> ZahteviZgrade(string sifraZgrade) =>
        UcitajSve().Where(z => z.SifraZgrade == sifraZgrade).ToList();

    public Zahtev? NadjiPoId(int id) =>
        UcitajSve().FirstOrDefault(z => z.Id == id);

    public void Dodaj(Zahtev zahtev)
    {
        var svi = UcitajSve();
        zahtev.Id = svi.Count == 0 ? 1 : svi.Max(z => z.Id) + 1;
        svi.Add(zahtev);
        SacuvajSve(svi);
    }

    public void Izmeni(Zahtev zahtev)
    {
        var svi = UcitajSve();
        var indeks = svi.FindIndex(z => z.Id == zahtev.Id);
        if (indeks == -1)
            throw new InvalidOperationException("Zahtev ne postoji.");

        svi[indeks] = zahtev;
        SacuvajSve(svi);
    }

    public void Obrisi(int id)
    {
        var svi = UcitajSve();
        svi.RemoveAll(z => z.Id == id);
        SacuvajSve(svi);
    }
}
