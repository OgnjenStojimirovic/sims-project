using System.Windows;
using System.Windows.Controls;
using StanoviApp.Models;

namespace StanoviApp.Views;

public partial class StanarWindow : Window
{
    private readonly AppServices _servisi;
    private readonly Korisnik _stanar;
    private bool _spreman;

    public StanarWindow(AppServices servisi, Korisnik stanar)
    {
        InitializeComponent();
        _servisi = servisi;
        _stanar = stanar;
        _spreman = true;

        NaslovText.Text = $"Stanar: {_stanar.PunoIme}";
        ZgradeView1.Postavi(_servisi.Zgrade);
        UcitajZgradeCombo();
        UcitajZahteve();
    }

    private void UcitajZgradeCombo()
    {
        ZgradaCombo.ItemsSource = _servisi.Zgrade.VidljiveZgrade();
    }

    private void OsveziZgrade_Click(object sender, RoutedEventArgs e) => UcitajZgradeCombo();

    private void Podnesi_Click(object sender, RoutedEventArgs e)
    {
        if (ZgradaCombo.SelectedItem is not Zgrada zgrada)
        {
            Upozori("Izaberite zgradu.");
            return;
        }

        if (!int.TryParse(BrojStanaBox.Text.Trim(), out var brojStana))
        {
            Upozori("Unesite ispravan broj stana.");
            return;
        }

        if (_servisi.Zahtevi.PostojiUclanjenStanar(zgrada.Sifra, brojStana))
        {
            var odgovor = MessageBox.Show(
                "Za ovaj stan je već učlanjen neki stanar. Proverite da niste pogrešili broj stana.\n\n" +
                "Da li ipak želite da kreirate zahtev?",
                "Upozorenje", MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (odgovor != MessageBoxResult.Yes)
                return;
        }

        _servisi.Zahtevi.KreirajZahtev(_stanar.Jmbg, zgrada.Sifra, brojStana);
        MessageBox.Show("Zahtev je kreiran (status: Čeka odobrenje).", "Uspeh",
            MessageBoxButton.OK, MessageBoxImage.Information);

        BrojStanaBox.Clear();
        UcitajZahteve();
    }

    private void Filter_Changed(object sender, SelectionChangedEventArgs e) => UcitajZahteve();

    private void OsveziZahteve_Click(object sender, RoutedEventArgs e) => UcitajZahteve();

    private void UcitajZahteve()
    {
        if (!_spreman)
            return;

        StatusZahteva? filter = FilterCombo.SelectedIndex switch
        {
            1 => StatusZahteva.CekaOdobrenje,
            2 => StatusZahteva.Potvrdjen,
            3 => StatusZahteva.Odbijen,
            _ => null
        };

        ZahteviGrid.ItemsSource = _servisi.Zahtevi.ZahteviStanara(_stanar.Jmbg, filter);
    }

    private void Povuci_Click(object sender, RoutedEventArgs e)
    {
        if (ZahteviGrid.SelectedItem is not Zahtev zahtev)
        {
            Upozori("Izaberite zahtev iz tabele.");
            return;
        }

        try
        {
            _servisi.Zahtevi.PovuciZahtev(zahtev.Id, _stanar.Jmbg);
            MessageBox.Show("Zahtev je povučen.", "Uspeh",
                MessageBoxButton.OK, MessageBoxImage.Information);
            UcitajZahteve();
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

    private static void Upozori(string poruka) =>
        MessageBox.Show(poruka, "Obaveštenje", MessageBoxButton.OK, MessageBoxImage.Warning);
}
