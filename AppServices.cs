using StanoviApp.Repositories;
using StanoviApp.Services;

namespace StanoviApp;

// Kreira repozitorijume i servise jednom i deli ih svim prozorima.
public class AppServices
{
    public AuthService Auth { get; }
    public ZgradaService Zgrade { get; }
    public StanService Stanovi { get; }
    public ZahtevService Zahtevi { get; }

    public AppServices()
    {
        var korisnikRepo = new KorisnikRepository();
        var zgradaRepo = new ZgradaRepository();
        var stanRepo = new StanRepository();
        var zahtevRepo = new ZahtevRepository();

        Auth = new AuthService(korisnikRepo);
        Zgrade = new ZgradaService(zgradaRepo, stanRepo, korisnikRepo);
        Stanovi = new StanService(stanRepo, zgradaRepo);
        Zahtevi = new ZahtevService(zahtevRepo, zgradaRepo);
    }
}
