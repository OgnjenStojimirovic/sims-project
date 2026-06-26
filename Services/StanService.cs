using StanoviApp.Models;
using StanoviApp.Repositories;

namespace StanoviApp.Services;

// Unos i prikaz stanova. Stanove unosi upravnik u svoje zgrade.
public class StanService
{
    private readonly StanRepository _stanovi;
    private readonly ZgradaRepository _zgrade;

    public StanService(StanRepository stanovi, ZgradaRepository zgrade)
    {
        _stanovi = stanovi;
        _zgrade = zgrade;
    }

    public List<Stan> StanoviZgrade(string sifraZgrade) =>
        _stanovi.StanoviZgrade(sifraZgrade);

    public void DodajStan(Stan stan, string jmbgUpravnika)
    {
        Validacija.ProveriStan(stan);

        var zgrada = _zgrade.NadjiPoSifri(stan.SifraZgrade)
            ?? throw new InvalidOperationException("Zgrada ne postoji.");

        if (zgrada.JmbgUpravnika != jmbgUpravnika)
            throw new InvalidOperationException("Možete unositi stanove samo u svoje zgrade.");

        if (_stanovi.Nadji(stan.SifraZgrade, stan.BrojStana) is not null)
            throw new InvalidOperationException("Stan sa tim brojem već postoji u ovoj zgradi.");

        _stanovi.Dodaj(stan);
    }
}
