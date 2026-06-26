using StanoviApp.Models;
using StanoviApp.Repositories;

namespace StanoviApp.Services;

// Poslovna logika za zgrade: prikaz, sortiranje, pretraga i odobravanje.
public class ZgradaService
{
    private readonly ZgradaRepository _zgrade;
    private readonly StanRepository _stanovi;
    private readonly KorisnikRepository _korisnici;

    public ZgradaService(ZgradaRepository zgrade, StanRepository stanovi, KorisnikRepository korisnici)
    {
        _zgrade = zgrade;
        _stanovi = stanovi;
        _korisnici = korisnici;
    }

    // Samo odobrene zgrade su vidljive običnim korisnicima.
    public List<Zgrada> VidljiveZgrade() =>
        _zgrade.SveZgrade().Where(z => z.Status == StatusZgrade.Odobrena).ToList();

    public List<Zgrada> SortirajPoSpratovima(IEnumerable<Zgrada> zgrade, bool rastuce = true)
    {
        return rastuce
            ? zgrade.OrderBy(z => z.BrojSpratova).ToList()
            : zgrade.OrderByDescending(z => z.BrojSpratova).ToList();
    }

    // ---- Pretraga (radi samo nad vidljivim zgradama) ----

    public List<Zgrada> PretragaPoAdresi(string upit) =>
        VidljiveZgrade()
            .Where(z => Sadrzi(z.Adresa, upit))
            .ToList();

    public List<Zgrada> PretragaPoNaselju(string upit) =>
        VidljiveZgrade()
            .Where(z => Sadrzi(z.Naselje, upit))
            .ToList();

    public List<Zgrada> PretragaPoSpratovima(int brojSpratova) =>
        VidljiveZgrade()
            .Where(z => z.BrojSpratova == brojSpratova)
            .ToList();

    // Zgrade koje sadrže stan sa traženim brojem soba.
    public List<Zgrada> PretragaPoBrojuSoba(int brojSoba) =>
        ZgradeSaStanom(s => s.BrojSoba == brojSoba);

    // Zgrade koje sadrže stan sa traženim brojem stanara.
    public List<Zgrada> PretragaPoBrojuStanara(int brojStanara) =>
        ZgradeSaStanom(s => s.MaxBrojStanara == brojStanara);

    // Pretraga "soba & stanara": isti stan mora imati i traženi broj soba i broj stanara.
    public List<Zgrada> PretragaSobaIStanara(int brojSoba, int brojStanara) =>
        ZgradeSaStanom(s => s.BrojSoba == brojSoba && s.MaxBrojStanara == brojStanara);

    // Pretraga "soba | stanara": zgrada ima stan sa traženim brojem soba
    // ILI stan sa traženim brojem stanara (ne nužno isti stan).
    public List<Zgrada> PretragaSobaIliStanara(int brojSoba, int brojStanara) =>
        ZgradeSaStanom(s => s.BrojSoba == brojSoba || s.MaxBrojStanara == brojStanara);

    private List<Zgrada> ZgradeSaStanom(Func<Stan, bool> uslov)
    {
        return VidljiveZgrade()
            .Where(z => _stanovi.StanoviZgrade(z.Sifra).Any(uslov))
            .ToList();
    }

    private static bool Sadrzi(string tekst, string upit) =>
        tekst.Contains(upit.Trim(), StringComparison.OrdinalIgnoreCase);

    // ---- Administrator / Upravnik ----

    public void KreirajZgradu(Zgrada zgrada)
    {
        Validacija.ProveriZgradu(zgrada);

        if (_zgrade.NadjiPoSifri(zgrada.Sifra) is not null)
            throw new InvalidOperationException("Zgrada sa unetom šifrom već postoji.");

        var upravnik = _korisnici.NadjiPoJmbg(zgrada.JmbgUpravnika);
        if (upravnik is null || upravnik.Tip != TipKorisnika.Upravnik)
            throw new InvalidOperationException("Ne postoji upravnik sa unetim JMBG-om.");

        zgrada.Status = StatusZgrade.NaCekanju;
        _zgrade.Dodaj(zgrada);
    }

    public List<Zgrada> ZgradeUpravnika(string jmbgUpravnika) =>
        _zgrade.ZgradeUpravnika(jmbgUpravnika);

    public void OdobriZgradu(string sifra, string jmbgUpravnika) =>
        PromeniStatusZgrade(sifra, jmbgUpravnika, StatusZgrade.Odobrena);

    public void OdbijZgradu(string sifra, string jmbgUpravnika) =>
        PromeniStatusZgrade(sifra, jmbgUpravnika, StatusZgrade.Odbijena);

    private void PromeniStatusZgrade(string sifra, string jmbgUpravnika, StatusZgrade noviStatus)
    {
        var zgrada = _zgrade.NadjiPoSifri(sifra)
            ?? throw new InvalidOperationException("Zgrada ne postoji.");

        if (zgrada.JmbgUpravnika != jmbgUpravnika)
            throw new InvalidOperationException("Nije vaša zgrada.");

        zgrada.Status = noviStatus;
        _zgrade.Izmeni(zgrada);
    }
}
