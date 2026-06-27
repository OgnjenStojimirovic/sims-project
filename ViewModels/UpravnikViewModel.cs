using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using StanoviApp.Models;

namespace StanoviApp.ViewModels;

public class UpravnikViewModel : BaseViewModel
{
    private readonly AppServices _servisi;
    private readonly Korisnik _upravnik;

    public AppServices Servisi => _servisi;

    public string Naslov => $"Upravnik: {_upravnik.PunoIme}";

    public ZgradeViewModel ZgradeVM { get; }

    // --- Tab: Zahtevi ---

    public ObservableCollection<ZgradaOpcija> ZahteviZgradeOpcije { get; } = new();

    private ZgradaOpcija? _izabranaZgradaOpcija;
    public ZgradaOpcija? IzabranaZgradaOpcija
    {
        get => _izabranaZgradaOpcija;
        set { _izabranaZgradaOpcija = value; OnPropertyChanged(); UcitajZahteve(); }
    }

    public List<string> ZahteviFilterOpcije { get; } = new()
        { "Na čekanju i potvrđeni", "Samo na čekanju", "Samo potvrđeni" };

    private string _izabraniZahteviFilter = "Na čekanju i potvrđeni";
    public string IzabraniZahteviFilter
    {
        get => _izabraniZahteviFilter;
        set { _izabraniZahteviFilter = value; OnPropertyChanged(); UcitajZahteve(); }
    }

    public ObservableCollection<Zahtev> Zahtevi { get; } = new();

    private Zahtev? _izabraniZahtev;
    public Zahtev? IzabraniZahtev
    {
        get => _izabraniZahtev;
        set { _izabraniZahtev = value; OnPropertyChanged(); }
    }

    private string _razlogOdbijanja = string.Empty;
    public string RazlogOdbijanja
    {
        get => _razlogOdbijanja;
        set { _razlogOdbijanja = value; OnPropertyChanged(); }
    }

    public ICommand PotvrdiZahtevCommand { get; }
    public ICommand OdbijZahtevCommand { get; }
    public ICommand OsveziZahteveCommand { get; }

    // --- Tab: Moje zgrade ---

    public ObservableCollection<Zgrada> MojeZgrade { get; } = new();

    private Zgrada? _izabranaZgrada;
    public Zgrada? IzabranaZgrada
    {
        get => _izabranaZgrada;
        set { _izabranaZgrada = value; OnPropertyChanged(); }
    }

    public ICommand PotvrdiZgraduCommand { get; }
    public ICommand OdbijZgraduCommand { get; }
    public ICommand OsveziMojeZgradeCommand { get; }

    // --- Tab: Unos stana ---

    public ObservableCollection<Zgrada> OdobreneZgrade { get; } = new();

    private Zgrada? _stanZgrada;
    public Zgrada? StanZgrada
    {
        get => _stanZgrada;
        set { _stanZgrada = value; OnPropertyChanged(); UcitajStanove(); }
    }

    private string _brojStana = string.Empty;
    public string BrojStana
    {
        get => _brojStana;
        set { _brojStana = value; OnPropertyChanged(); }
    }

    private string _opis = string.Empty;
    public string Opis
    {
        get => _opis;
        set { _opis = value; OnPropertyChanged(); }
    }

    private string _brojSoba = string.Empty;
    public string BrojSoba
    {
        get => _brojSoba;
        set { _brojSoba = value; OnPropertyChanged(); }
    }

    private string _maxStanara = string.Empty;
    public string MaxStanara
    {
        get => _maxStanara;
        set { _maxStanara = value; OnPropertyChanged(); }
    }

    public ObservableCollection<Stan> Stanovi { get; } = new();

    public ICommand DodajStanCommand { get; }

    public event Action? OdjavaZatrazena;

    public UpravnikViewModel(AppServices servisi, Korisnik upravnik)
    {
        _servisi = servisi;
        _upravnik = upravnik;

        ZgradeVM = new ZgradeViewModel(_servisi.Zgrade);

        PotvrdiZahtevCommand = new RelayCommand(_ => ExecutePotvrdiZahtev());
        OdbijZahtevCommand = new RelayCommand(_ => ExecuteOdbijZahtev());
        OsveziZahteveCommand = new RelayCommand(_ => UcitajZahteve());
        PotvrdiZgraduCommand = new RelayCommand(_ => ExecutePotvrdiZgradu());
        OdbijZgraduCommand = new RelayCommand(_ => ExecuteOdbijZgradu());
        OsveziMojeZgradeCommand = new RelayCommand(_ => UcitajMojeZgrade());
        DodajStanCommand = new RelayCommand(_ => ExecuteDodajStan());

        UcitajZahteviCombo();
        UcitajZahteve();
        UcitajMojeZgrade();
        UcitajOdobreneZgrade();
    }

    private void UcitajZahteviCombo()
    {
        ZahteviZgradeOpcije.Clear();
        ZahteviZgradeOpcije.Add(new ZgradaOpcija("— Sve moje zgrade —", null));
        foreach (var z in _servisi.Zgrade.ZgradeUpravnika(_upravnik.Jmbg))
            ZahteviZgradeOpcije.Add(new ZgradaOpcija(z.Prikaz, z));

        _izabranaZgradaOpcija = ZahteviZgradeOpcije[0];
        OnPropertyChanged(nameof(IzabranaZgradaOpcija));
    }

    private void UcitajZahteve()
    {
        StatusZahteva? filter = IzabraniZahteviFilter switch
        {
            "Samo na čekanju" => StatusZahteva.CekaOdobrenje,
            "Samo potvrđeni"  => StatusZahteva.Potvrdjen,
            _                 => null
        };

        var izabranaZgrada = IzabranaZgradaOpcija?.Zgrada;
        var lista = izabranaZgrada is null
            ? _servisi.Zahtevi.ZahteviZaUpravnika(_upravnik.Jmbg, filter)
            : _servisi.Zahtevi.ZahteviZaZgradu(izabranaZgrada.Sifra, filter);

        Zahtevi.Clear();
        foreach (var z in lista)
            Zahtevi.Add(z);
    }

    private void ExecutePotvrdiZahtev()
    {
        if (IzabraniZahtev is null) { Upozori("Izaberite zahtev iz tabele."); return; }
        try
        {
            _servisi.Zahtevi.PotvrdiZahtev(IzabraniZahtev.Id);
            Info("Zahtev je potvrđen.");
            UcitajZahteve();
        }
        catch (InvalidOperationException ex) { Upozori(ex.Message); }
    }

    private void ExecuteOdbijZahtev()
    {
        if (IzabraniZahtev is null) { Upozori("Izaberite zahtev iz tabele."); return; }
        try
        {
            _servisi.Zahtevi.OdbijZahtev(IzabraniZahtev.Id, RazlogOdbijanja);
            Info("Zahtev je odbijen.");
            RazlogOdbijanja = string.Empty;
            UcitajZahteve();
        }
        catch (InvalidOperationException ex) { Upozori(ex.Message); }
    }

    private void UcitajMojeZgrade()
    {
        MojeZgrade.Clear();
        foreach (var z in _servisi.Zgrade.ZgradeUpravnika(_upravnik.Jmbg))
            MojeZgrade.Add(z);
    }

    private void ExecutePotvrdiZgradu()
    {
        if (IzabranaZgrada is null) { Upozori("Izaberite zgradu iz tabele."); return; }
        try
        {
            _servisi.Zgrade.OdobriZgradu(IzabranaZgrada.Sifra, _upravnik.Jmbg);
            Info("Zgrada je odobrena i sada je vidljiva korisnicima.");
            UcitajMojeZgrade();
            ZgradeVM.Osvezi();
            UcitajOdobreneZgrade();
        }
        catch (InvalidOperationException ex) { Upozori(ex.Message); }
    }

    private void ExecuteOdbijZgradu()
    {
        if (IzabranaZgrada is null) { Upozori("Izaberite zgradu iz tabele."); return; }
        try
        {
            _servisi.Zgrade.OdbijZgradu(IzabranaZgrada.Sifra, _upravnik.Jmbg);
            Info("Zgrada je odbijena.");
            UcitajMojeZgrade();
            ZgradeVM.Osvezi();
        }
        catch (InvalidOperationException ex) { Upozori(ex.Message); }
    }

    private void UcitajOdobreneZgrade()
    {
        OdobreneZgrade.Clear();
        foreach (var z in _servisi.Zgrade.ZgradeUpravnika(_upravnik.Jmbg)
                     .Where(z => z.Status == StatusZgrade.Odobrena))
            OdobreneZgrade.Add(z);
    }

    private void UcitajStanove()
    {
        Stanovi.Clear();
        if (StanZgrada is null) return;
        foreach (var s in _servisi.Stanovi.StanoviZgrade(StanZgrada.Sifra))
            Stanovi.Add(s);
    }

    private void ExecuteDodajStan()
    {
        if (StanZgrada is null) { Upozori("Izaberite zgradu."); return; }

        if (!int.TryParse(BrojStana.Trim(), out var brojStana) ||
            !int.TryParse(BrojSoba.Trim(), out var brojSoba) ||
            !int.TryParse(MaxStanara.Trim(), out var maxStanara))
        {
            Upozori("Broj stana, broj soba i max broj stanara moraju biti celi brojevi.");
            return;
        }

        var stan = new Stan
        {
            SifraZgrade = StanZgrada.Sifra,
            BrojStana = brojStana,
            Opis = Opis.Trim(),
            BrojSoba = brojSoba,
            MaxBrojStanara = maxStanara
        };

        try
        {
            _servisi.Stanovi.DodajStan(stan, _upravnik.Jmbg);
            Info("Stan je uspešno unet.");
            BrojStana = string.Empty;
            Opis = string.Empty;
            BrojSoba = string.Empty;
            MaxStanara = string.Empty;
            UcitajStanove();
        }
        catch (InvalidOperationException ex) { Upozori(ex.Message); }
    }

    public void ExecuteOdjava() => OdjavaZatrazena?.Invoke();

    private static void Upozori(string poruka) =>
        MessageBox.Show(poruka, "Obaveštenje", MessageBoxButton.OK, MessageBoxImage.Warning);

    private static void Info(string poruka) =>
        MessageBox.Show(poruka, "Uspeh", MessageBoxButton.OK, MessageBoxImage.Information);
}
