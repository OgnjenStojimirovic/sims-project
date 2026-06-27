using System.Windows;
using StanoviApp.Models;

namespace StanoviApp.ViewModels;

public class RegistracijaViewModel : BaseViewModel
{
    private readonly AppServices _servisi;

    private string _jmbg = string.Empty;
    public string Jmbg
    {
        get => _jmbg;
        set { _jmbg = value; OnPropertyChanged(); }
    }

    private string _email = string.Empty;
    public string Email
    {
        get => _email;
        set { _email = value; OnPropertyChanged(); }
    }

    private string _ime = string.Empty;
    public string Ime
    {
        get => _ime;
        set { _ime = value; OnPropertyChanged(); }
    }

    private string _prezime = string.Empty;
    public string Prezime
    {
        get => _prezime;
        set { _prezime = value; OnPropertyChanged(); }
    }

    private string _telefon = string.Empty;
    public string Telefon
    {
        get => _telefon;
        set { _telefon = value; OnPropertyChanged(); }
    }

    public event Action? RegistracijaUspesna;

    public RegistracijaViewModel(AppServices servisi)
    {
        _servisi = servisi;
    }

    public void ExecuteRegistruj(string lozinka)
    {
        if (string.IsNullOrWhiteSpace(Jmbg) ||
            string.IsNullOrWhiteSpace(Email) ||
            string.IsNullOrWhiteSpace(lozinka) ||
            string.IsNullOrWhiteSpace(Ime) ||
            string.IsNullOrWhiteSpace(Prezime))
        {
            MessageBox.Show("Popunite sva obavezna polja (JMBG, email, lozinka, ime, prezime).",
                "Greška", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var stanar = new Korisnik
        {
            Jmbg = Jmbg.Trim(),
            Email = Email.Trim(),
            Lozinka = lozinka,
            Ime = Ime.Trim(),
            Prezime = Prezime.Trim(),
            MobilniTelefon = Telefon.Trim()
        };

        try
        {
            _servisi.Auth.RegistrujStanara(stanar);
            MessageBox.Show("Uspešna registracija. Sada se možete prijaviti.", "Uspeh",
                MessageBoxButton.OK, MessageBoxImage.Information);
            RegistracijaUspesna?.Invoke();
        }
        catch (InvalidOperationException ex)
        {
            MessageBox.Show(ex.Message, "Greška", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }
}
