using System.Windows;
using StanoviApp.Models;

namespace StanoviApp.Views;

public partial class LoginWindow : Window
{
    private readonly AppServices _servisi;

    public LoginWindow(AppServices servisi)
    {
        InitializeComponent();
        _servisi = servisi;
    }

    private void Prijava_Click(object sender, RoutedEventArgs e)
    {
        var korisnik = _servisi.Auth.Prijava(EmailBox.Text.Trim(), LozinkaBox.Password);
        if (korisnik is null)
        {
            MessageBox.Show("Pogrešan email ili lozinka.", "Greška",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        Window glavni = korisnik.Tip switch
        {
            TipKorisnika.Stanar => new StanarWindow(_servisi, korisnik),
            TipKorisnika.Upravnik => new UpravnikWindow(_servisi, korisnik),
            TipKorisnika.Administrator => new AdministratorWindow(_servisi, korisnik),
            _ => throw new InvalidOperationException("Nepoznat tip korisnika.")
        };

        glavni.Show();
        Close();
    }

    private void Registracija_Click(object sender, RoutedEventArgs e)
    {
        new RegistracijaStanaraWindow(_servisi) { Owner = this }.ShowDialog();
    }
}
