using StanoviApp.Models;

namespace StanoviApp.Repositories;

public class ZgradaRepository : FileRepository<Zgrada>
{
    public ZgradaRepository() : base("zgrade.csv") { }

    protected override string Zaglavlje =>
        "Sifra;Ulica;Broj;Naselje;Grad;Drzava;BrojSpratova;JmbgUpravnika;Status";

    protected override string USlog(Zgrada z) => Red(
        Polje(z.Sifra), Polje(z.Ulica), Polje(z.Broj), Polje(z.Naselje),
        Polje(z.Grad), Polje(z.Drzava), Broj(z.BrojSpratova),
        Polje(z.JmbgUpravnika), z.Status.ToString());

    protected override Zgrada IzSloga(string[] p) => new()
    {
        Sifra = p[0],
        Ulica = p[1],
        Broj = p[2],
        Naselje = p[3],
        Grad = p[4],
        Drzava = p[5],
        BrojSpratova = Broj(p[6]),
        JmbgUpravnika = p[7],
        Status = Enum.Parse<StatusZgrade>(p[8])
    };

    public List<Zgrada> SveZgrade() => UcitajSve();

    public Zgrada? NadjiPoSifri(string sifra) =>
        UcitajSve().FirstOrDefault(z =>
            z.Sifra.Equals(sifra, StringComparison.OrdinalIgnoreCase));

    public List<Zgrada> ZgradeUpravnika(string jmbgUpravnika) =>
        UcitajSve().Where(z => z.JmbgUpravnika == jmbgUpravnika).ToList();

    public void Dodaj(Zgrada zgrada)
    {
        var sve = UcitajSve();
        sve.Add(zgrada);
        SacuvajSve(sve);
    }

    public void Izmeni(Zgrada zgrada)
    {
        var sve = UcitajSve();
        var indeks = sve.FindIndex(z => z.Sifra == zgrada.Sifra);
        if (indeks == -1)
            throw new InvalidOperationException("Zgrada ne postoji.");

        sve[indeks] = zgrada;
        SacuvajSve(sve);
    }
}
