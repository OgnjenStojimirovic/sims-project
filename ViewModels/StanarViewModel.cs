using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using StanoviApp.Models;

namespace StanoviApp.ViewModels;

public class StanarViewModel : BaseViewModel
{
    private readonly AppServices _servisi;
    private readonly Korisnik _stanar;

    public AppServices Servisi => _servisi;

    public string Naslov => $"Stanar: {_stanar.PunoIme}";

    public ZgradeViewModel ZgradeVM { get; }

    public ObservableCollection<Zgrada> ZgradeZaZahtev { get; } = new();

    private Zgrada? _izabranaZgrada;
    public Zgrada? IzabranaZgrada
    {
        get => _izabranaZgrada;
        set { _izabranaZgrada = value; OnPropertyChanged(); }
    }

    private string _brojStana = string.Empty;
    public string BrojStana
    {
        get => _brojStana;
        set { _brojStana = value; OnPropertyChanged(); }
    }

    public ObservableCollection<Zahtev> Zahtevi { get; } = new();
    private List<Zahtev> _sviZahtevi = new();

    private Zahtev? _izabraniZahtev;
    public Zahtev? IzabraniZahtev
    {
        get => _izabraniZahtev;
        set { _izabraniZahtev = value; OnPropertyChanged(); }
    }

    public List<string> FilterOpcije { get; } = new()
        { "Svi", "Na čekanju", "Potvrđeni", "Odbijeni" };

    private string _izabraniFilter = "Svi";
    public string IzabraniFilter
    {
        get => _izabraniFilter;
        set { _izabraniFilter = value; OnPropertyChanged(); PrimeniFilt(); }
    }

    public ICommand PodnesiZahtevCommand { get; }
    public ICommand OsveziZgradeCommand { get; }
    public ICommand OsveziZahteveCommand { get; }
    public ICommand PovuciZahtevCommand { get; }

    public event Action? OdjavaZatrazena;

    public StanarViewModel(AppServices servisi, Korisnik stanar)
    {
        _servisi = servisi;
        _stanar = stanar;

        ZgradeVM = new ZgradeViewModel(_servisi.Zgrade);

        PodnesiZahtevCommand = new RelayCommand(_ => ExecutePodnesiZahtev());
        OsveziZgradeCommand = new RelayCommand(_ => UcitajZgradeZaZahtev());
        OsveziZahteveCommand = new RelayCommand(_ => UcitajZahteve());
        PovuciZahtevCommand = new RelayCommand(_ => ExecutePovuciZahtev());

        UcitajZgradeZaZahtev();
        UcitajZahteve();
    }

    private void UcitajZgradeZaZahtev()
    {
        ZgradeZaZahtev.Clear();
        foreach (var z in _servisi.Zgrade.VidljiveZgrade())
            ZgradeZaZahtev.Add(z);
    }

    private void UcitajZahteve()
    {
        _sviZahtevi = _servisi.Zahtevi.ZahteviStanara(_stanar.Jmbg, null);
        PrimeniFilt();
    }

    private void PrimeniFilt()
    {
        StatusZahteva? status = IzabraniFilter switch
        {
            "Na čekanju"  => StatusZahteva.CekaOdobrenje,
            "Potvrđeni"   => StatusZahteva.Potvrdjen,
            "Odbijeni"    => StatusZahteva.Odbijen,
            _             => null
        };

        Zahtevi.Clear();
        foreach (var z in _sviZahtevi.Where(z => status is null || z.Status == status))
            Zahtevi.Add(z);
    }

    private void ExecutePodnesiZahtev()
    {
        if (IzabranaZgrada is null)
        { Upozori("Izaberite zgradu."); return; }

        if (!int.TryParse(BrojStana.Trim(), out var brojStana))
        { Upozori("Unesite ispravan broj stana."); return; }

        if (_servisi.Zahtevi.PostojiUclanjenStanar(IzabranaZgrada.Sifra, brojStana))
        {
            var odgovor = MessageBox.Show(
                "Za ovaj stan je već učlanjen neki stanar. Proverite da niste pogrešili broj stana.\n\n" +
                "Da li ipak želite da kreirate zahtev?",
                "Upozorenje", MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (odgovor != MessageBoxResult.Yes)
                return;
        }

        _servisi.Zahtevi.KreirajZahtev(_stanar.Jmbg, IzabranaZgrada.Sifra, brojStana);
        MessageBox.Show("Zahtev je kreiran (status: Čeka odobrenje).", "Uspeh",
            MessageBoxButton.OK, MessageBoxImage.Information);

        BrojStana = string.Empty;
        UcitajZahteve();
    }

    private void ExecutePovuciZahtev()
    {
        if (IzabraniZahtev is null)
        { Upozori("Izaberite zahtev iz tabele."); return; }

        try
        {
            _servisi.Zahtevi.PovuciZahtev(IzabraniZahtev.Id, _stanar.Jmbg);
            MessageBox.Show("Zahtev je povučen.", "Uspeh",
                MessageBoxButton.OK, MessageBoxImage.Information);
            UcitajZahteve();
        }
        catch (InvalidOperationException ex)
        {
            Upozori(ex.Message);
        }
    }

    public void ExecuteOdjava() => OdjavaZatrazena?.Invoke();

    private static void Upozori(string poruka) =>
        MessageBox.Show(poruka, "Obaveštenje", MessageBoxButton.OK, MessageBoxImage.Warning);
}
