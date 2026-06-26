using StanoviApp.Models;

namespace StanoviApp.Repositories;

public class StanRepository : FileRepository<Stan>
{
    public StanRepository() : base("stanovi.csv") { }

    protected override string Zaglavlje =>
        "BrojStana;Opis;BrojSoba;MaxBrojStanara;SifraZgrade";

    protected override string USlog(Stan s) => Red(
        Broj(s.BrojStana), Polje(s.Opis), Broj(s.BrojSoba),
        Broj(s.MaxBrojStanara), Polje(s.SifraZgrade));

    protected override Stan IzSloga(string[] p) => new()
    {
        BrojStana = Broj(p[0]),
        Opis = p[1],
        BrojSoba = Broj(p[2]),
        MaxBrojStanara = Broj(p[3]),
        SifraZgrade = p[4]
    };

    public List<Stan> SviStanovi() => UcitajSve();

    public List<Stan> StanoviZgrade(string sifraZgrade) =>
        UcitajSve().Where(s => s.SifraZgrade == sifraZgrade).ToList();

    public Stan? Nadji(string sifraZgrade, int brojStana) =>
        UcitajSve().FirstOrDefault(s =>
            s.SifraZgrade == sifraZgrade && s.BrojStana == brojStana);

    public void Dodaj(Stan stan)
    {
        var svi = UcitajSve();
        svi.Add(stan);
        SacuvajSve(svi);
    }
}
