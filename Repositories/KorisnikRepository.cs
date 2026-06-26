using StanoviApp.Models;

namespace StanoviApp.Repositories;

public class KorisnikRepository : FileRepository<Korisnik>
{
    public KorisnikRepository() : base("korisnici.csv") { }

    protected override string Zaglavlje =>
        "Jmbg;Email;Lozinka;Ime;Prezime;MobilniTelefon;Tip";

    protected override string USlog(Korisnik k) => Red(
        Polje(k.Jmbg), Polje(k.Email), Polje(k.Lozinka), Polje(k.Ime),
        Polje(k.Prezime), Polje(k.MobilniTelefon), k.Tip.ToString());

    protected override Korisnik IzSloga(string[] p) => new()
    {
        Jmbg = p[0],
        Email = p[1],
        Lozinka = p[2],
        Ime = p[3],
        Prezime = p[4],
        MobilniTelefon = p[5],
        Tip = Enum.Parse<TipKorisnika>(p[6])
    };

    public List<Korisnik> SviKorisnici() => UcitajSve();

    public Korisnik? NadjiPoEmailu(string email) =>
        UcitajSve().FirstOrDefault(k =>
            k.Email.Equals(email, StringComparison.OrdinalIgnoreCase));

    public Korisnik? NadjiPoJmbg(string jmbg) =>
        UcitajSve().FirstOrDefault(k => k.Jmbg == jmbg);

    public void Dodaj(Korisnik korisnik)
    {
        var svi = UcitajSve();
        svi.Add(korisnik);
        SacuvajSve(svi);
    }
}
