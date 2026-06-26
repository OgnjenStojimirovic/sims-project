using System.Windows;
using StanoviApp.Models;

namespace StanoviApp.Views;

public partial class AdministratorWindow : Window
{
    private readonly AppServices _servisi;
    private readonly Korisnik _admin;

    public AdministratorWindow(AppServices servisi, Korisnik admin)
    {
        InitializeComponent();
        _servisi = servisi;
        _admin = admin;

        NaslovText.Text = $"Administrator: {_admin.PunoIme}";
        ZgradeView1.Postavi(_servisi.Zgrade);
    }

    private void RegistrujUpravnika_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(U_JmbgBox.Text) ||
            string.IsNullOrWhiteSpace(U_EmailBox.Text) ||
            string.IsNullOrWhiteSpace(U_LozinkaBox.Password) ||
            string.IsNullOrWhiteSpace(U_ImeBox.Text) ||
            string.IsNullOrWhiteSpace(U_PrezimeBox.Text))
        {
            Upozori("Popunite sva obavezna polja (JMBG, email, lozinka, ime, prezime).");
            return;
        }

        var upravnik = new Korisnik
        {
            Jmbg = U_JmbgBox.Text.Trim(),
            Email = U_EmailBox.Text.Trim(),
            Lozinka = U_LozinkaBox.Password,
            Ime = U_ImeBox.Text.Trim(),
            Prezime = U_PrezimeBox.Text.Trim(),
            MobilniTelefon = U_TelefonBox.Text.Trim()
        };

        try
        {
            _servisi.Auth.RegistrujUpravnika(upravnik);
            Info("Upravnik je uspešno registrovan.");
            OcistiUpravnikPolja();
        }
        catch (InvalidOperationException ex)
        {
            Upozori(ex.Message);
        }
    }

    private void UnesiZgradu_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(Z_SifraBox.Text) ||
            string.IsNullOrWhiteSpace(Z_UlicaBox.Text) ||
            string.IsNullOrWhiteSpace(Z_BrojBox.Text) ||
            string.IsNullOrWhiteSpace(Z_NaseljeBox.Text) ||
            string.IsNullOrWhiteSpace(Z_GradBox.Text) ||
            string.IsNullOrWhiteSpace(Z_DrzavaBox.Text) ||
            string.IsNullOrWhiteSpace(Z_JmbgUpravnikaBox.Text))
        {
            Upozori("Popunite sva polja zgrade.");
            return;
        }

        if (!int.TryParse(Z_SpratoviBox.Text.Trim(), out var brojSpratova))
        {
            Upozori("Broj spratova mora biti ceo broj.");
            return;
        }

        var zgrada = new Zgrada
        {
            Sifra = Z_SifraBox.Text.Trim(),
            Ulica = Z_UlicaBox.Text.Trim(),
            Broj = Z_BrojBox.Text.Trim(),
            Naselje = Z_NaseljeBox.Text.Trim(),
            Grad = Z_GradBox.Text.Trim(),
            Drzava = Z_DrzavaBox.Text.Trim(),
            BrojSpratova = brojSpratova,
            JmbgUpravnika = Z_JmbgUpravnikaBox.Text.Trim()
        };

        try
        {
            _servisi.Zgrade.KreirajZgradu(zgrada);
            Info("Zgrada je uneta. Čeka odobrenje upravnika da bi postala vidljiva.");
            OcistiZgradaPolja();
        }
        catch (InvalidOperationException ex)
        {
            Upozori(ex.Message);
        }
    }

    private void Odjava_Click(object sender, RoutedEventArgs e)
    {
        new LoginWindow(_servisi).Show();
        Close();
    }

    private void OcistiUpravnikPolja()
    {
        U_JmbgBox.Clear();
        U_EmailBox.Clear();
        U_LozinkaBox.Clear();
        U_ImeBox.Clear();
        U_PrezimeBox.Clear();
        U_TelefonBox.Clear();
    }

    private void OcistiZgradaPolja()
    {
        Z_SifraBox.Clear();
        Z_UlicaBox.Clear();
        Z_BrojBox.Clear();
        Z_NaseljeBox.Clear();
        Z_GradBox.Clear();
        Z_DrzavaBox.Clear();
        Z_SpratoviBox.Clear();
        Z_JmbgUpravnikaBox.Clear();
    }

    private static void Upozori(string poruka) =>
        MessageBox.Show(poruka, "Obaveštenje", MessageBoxButton.OK, MessageBoxImage.Warning);

    private static void Info(string poruka) =>
        MessageBox.Show(poruka, "Uspeh", MessageBoxButton.OK, MessageBoxImage.Information);
}
