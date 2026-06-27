using System.Windows;
using System.Windows.Input;
using StanoviApp.Models;

namespace StanoviApp.ViewModels;

public class AdministratorViewModel : BaseViewModel
{
    private readonly AppServices _servisi;
    private readonly Korisnik _admin;

    public AppServices Servisi => _servisi;

    public string Naslov => $"Administrator: {_admin.PunoIme}";

    public ZgradeViewModel ZgradeVM { get; }

    // --- Tab: Registracija upravnika ---

    private string _u_jmbg = string.Empty;
    public string U_Jmbg
    {
        get => _u_jmbg;
        set { _u_jmbg = value; OnPropertyChanged(); }
    }

    private string _u_email = string.Empty;
    public string U_Email
    {
        get => _u_email;
        set { _u_email = value; OnPropertyChanged(); }
    }

    private string _u_ime = string.Empty;
    public string U_Ime
    {
        get => _u_ime;
        set { _u_ime = value; OnPropertyChanged(); }
    }

    private string _u_prezime = string.Empty;
    public string U_Prezime
    {
        get => _u_prezime;
        set { _u_prezime = value; OnPropertyChanged(); }
    }

    private string _u_telefon = string.Empty;
    public string U_Telefon
    {
        get => _u_telefon;
        set { _u_telefon = value; OnPropertyChanged(); }
    }

    // --- Tab: Unos zgrade ---

    private string _z_sifra = string.Empty;
    public string Z_Sifra
    {
        get => _z_sifra;
        set { _z_sifra = value; OnPropertyChanged(); }
    }

    private string _z_ulica = string.Empty;
    public string Z_Ulica
    {
        get => _z_ulica;
        set { _z_ulica = value; OnPropertyChanged(); }
    }

    private string _z_broj = string.Empty;
    public string Z_Broj
    {
        get => _z_broj;
        set { _z_broj = value; OnPropertyChanged(); }
    }

    private string _z_naselje = string.Empty;
    public string Z_Naselje
    {
        get => _z_naselje;
        set { _z_naselje = value; OnPropertyChanged(); }
    }

    private string _z_grad = string.Empty;
    public string Z_Grad
    {
        get => _z_grad;
        set { _z_grad = value; OnPropertyChanged(); }
    }

    private string _z_drzava = string.Empty;
    public string Z_Drzava
    {
        get => _z_drzava;
        set { _z_drzava = value; OnPropertyChanged(); }
    }

    private string _z_spratovi = string.Empty;
    public string Z_Spratovi
    {
        get => _z_spratovi;
        set { _z_spratovi = value; OnPropertyChanged(); }
    }

    private string _z_jmbgUpravnika = string.Empty;
    public string Z_JmbgUpravnika
    {
        get => _z_jmbgUpravnika;
        set { _z_jmbgUpravnika = value; OnPropertyChanged(); }
    }

    public ICommand UnesiZgraduCommand { get; }

    public event Action? OdjavaZatrazena;

    public AdministratorViewModel(AppServices servisi, Korisnik admin)
    {
        _servisi = servisi;
        _admin = admin;

        ZgradeVM = new ZgradeViewModel(_servisi.Zgrade);

        UnesiZgraduCommand = new RelayCommand(_ => ExecuteUnesiZgradu());
    }

    public void ExecuteRegistrujUpravnika(string lozinka)
    {
        if (string.IsNullOrWhiteSpace(U_Jmbg) ||
            string.IsNullOrWhiteSpace(U_Email) ||
            string.IsNullOrWhiteSpace(lozinka) ||
            string.IsNullOrWhiteSpace(U_Ime) ||
            string.IsNullOrWhiteSpace(U_Prezime))
        {
            Upozori("Popunite sva obavezna polja (JMBG, email, lozinka, ime, prezime).");
            return;
        }

        var upravnik = new Korisnik
        {
            Jmbg = U_Jmbg.Trim(),
            Email = U_Email.Trim(),
            Lozinka = lozinka,
            Ime = U_Ime.Trim(),
            Prezime = U_Prezime.Trim(),
            MobilniTelefon = U_Telefon.Trim()
        };

        try
        {
            _servisi.Auth.RegistrujUpravnika(upravnik);
            Info("Upravnik je uspešno registrovan.");
            OcistiUpravnikPolja();
        }
        catch (InvalidOperationException ex) { Upozori(ex.Message); }
    }

    private void ExecuteUnesiZgradu()
    {
        if (string.IsNullOrWhiteSpace(Z_Sifra) ||
            string.IsNullOrWhiteSpace(Z_Ulica) ||
            string.IsNullOrWhiteSpace(Z_Broj) ||
            string.IsNullOrWhiteSpace(Z_Naselje) ||
            string.IsNullOrWhiteSpace(Z_Grad) ||
            string.IsNullOrWhiteSpace(Z_Drzava) ||
            string.IsNullOrWhiteSpace(Z_JmbgUpravnika))
        {
            Upozori("Popunite sva polja zgrade.");
            return;
        }

        if (!int.TryParse(Z_Spratovi.Trim(), out var brojSpratova))
        { Upozori("Broj spratova mora biti ceo broj."); return; }

        var zgrada = new Zgrada
        {
            Sifra = Z_Sifra.Trim(),
            Ulica = Z_Ulica.Trim(),
            Broj = Z_Broj.Trim(),
            Naselje = Z_Naselje.Trim(),
            Grad = Z_Grad.Trim(),
            Drzava = Z_Drzava.Trim(),
            BrojSpratova = brojSpratova,
            JmbgUpravnika = Z_JmbgUpravnika.Trim()
        };

        try
        {
            _servisi.Zgrade.KreirajZgradu(zgrada);
            Info("Zgrada je uneta. Čeka odobrenje upravnika da bi postala vidljiva.");
            OcistiZgradaPolja();
        }
        catch (InvalidOperationException ex) { Upozori(ex.Message); }
    }

    private void OcistiUpravnikPolja()
    {
        U_Jmbg = string.Empty;
        U_Email = string.Empty;
        U_Ime = string.Empty;
        U_Prezime = string.Empty;
        U_Telefon = string.Empty;
    }

    private void OcistiZgradaPolja()
    {
        Z_Sifra = string.Empty;
        Z_Ulica = string.Empty;
        Z_Broj = string.Empty;
        Z_Naselje = string.Empty;
        Z_Grad = string.Empty;
        Z_Drzava = string.Empty;
        Z_Spratovi = string.Empty;
        Z_JmbgUpravnika = string.Empty;
    }

    public void ExecuteOdjava() => OdjavaZatrazena?.Invoke();

    private static void Upozori(string poruka) =>
        MessageBox.Show(poruka, "Obaveštenje", MessageBoxButton.OK, MessageBoxImage.Warning);

    private static void Info(string poruka) =>
        MessageBox.Show(poruka, "Uspeh", MessageBoxButton.OK, MessageBoxImage.Information);
}
