using System.Windows;
using StanoviApp.Models;

namespace StanoviApp.ViewModels;

public class LoginViewModel : BaseViewModel
{
    private readonly AppServices _servisi;

    public AppServices Servisi => _servisi;

    private string _email = string.Empty;
    public string Email
    {
        get => _email;
        set { _email = value; OnPropertyChanged(); }
    }

    public event Action<Korisnik>? PrijavaUspesna;
    public event Action? RegistracijaZatrazena;

    public LoginViewModel(AppServices servisi)
    {
        _servisi = servisi;
    }

    public void ExecutePrijava(string lozinka)
    {
        var korisnik = _servisi.Auth.Prijava(Email.Trim(), lozinka);
        if (korisnik is null)
        {
            MessageBox.Show("Pogrešan email ili lozinka.", "Greška",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        PrijavaUspesna?.Invoke(korisnik);
    }

    public void ExecuteOtvoriRegistraciju() => RegistracijaZatrazena?.Invoke();
}
