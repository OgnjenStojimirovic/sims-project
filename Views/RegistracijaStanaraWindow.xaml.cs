using System.Windows;
using StanoviApp.Models;

namespace StanoviApp.Views;

public partial class RegistracijaStanaraWindow : Window
{
    private readonly AppServices _servisi;

    public RegistracijaStanaraWindow(AppServices servisi)
    {
        InitializeComponent();
        _servisi = servisi;
    }

    private void Registruj_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(JmbgBox.Text) ||
            string.IsNullOrWhiteSpace(EmailBox.Text) ||
            string.IsNullOrWhiteSpace(LozinkaBox.Password) ||
            string.IsNullOrWhiteSpace(ImeBox.Text) ||
            string.IsNullOrWhiteSpace(PrezimeBox.Text))
        {
            MessageBox.Show("Popunite sva obavezna polja (JMBG, email, lozinka, ime, prezime).",
                "Greška", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var stanar = new Korisnik
        {
            Jmbg = JmbgBox.Text.Trim(),
            Email = EmailBox.Text.Trim(),
            Lozinka = LozinkaBox.Password,
            Ime = ImeBox.Text.Trim(),
            Prezime = PrezimeBox.Text.Trim(),
            MobilniTelefon = TelefonBox.Text.Trim()
        };

        try
        {
            _servisi.Auth.RegistrujStanara(stanar);
            MessageBox.Show("Uspešna registracija. Sada se možete prijaviti.", "Uspeh",
                MessageBoxButton.OK, MessageBoxImage.Information);
            Close();
        }
        catch (InvalidOperationException ex)
        {
            MessageBox.Show(ex.Message, "Greška", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }
}
