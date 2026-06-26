using System.Windows;
using System.Windows.Controls;
using StanoviApp.Models;

namespace StanoviApp.Views;

public partial class UpravnikWindow : Window
{
    private readonly AppServices _servisi;
    private readonly Korisnik _upravnik;
    private bool _spreman;

    public UpravnikWindow(AppServices servisi, Korisnik upravnik)
    {
        InitializeComponent();
        _servisi = servisi;
        _upravnik = upravnik;
        _spreman = true;

        NaslovText.Text = $"Upravnik: {_upravnik.PunoIme}";
        ZgradeView1.Postavi(_servisi.Zgrade);

        UcitajZgradeZahteviCombo();
        UcitajZahteve();
        UcitajMojeZgrade();
        UcitajStanZgradeCombo();
    }

    // ---- Zahtevi ----

    private void UcitajZgradeZahteviCombo()
    {
        ZahteviZgradaCombo.Items.Clear();
        ZahteviZgradaCombo.Items.Add(new ComboBoxItem { Content = "— Sve moje zgrade —", Tag = null });

        foreach (var zgrada in _servisi.Zgrade.ZgradeUpravnika(_upravnik.Jmbg))
            ZahteviZgradaCombo.Items.Add(new ComboBoxItem { Content = zgrada.Prikaz, Tag = zgrada });

        ZahteviZgradaCombo.SelectedIndex = 0;
    }

    private void ZahteviFilter_Changed(object sender, SelectionChangedEventArgs e) => UcitajZahteve();

    private void OsveziZahteve_Click(object sender, RoutedEventArgs e) => UcitajZahteve();

    private void UcitajZahteve()
    {
        if (!_spreman)
            return;

        StatusZahteva? filter = ZahteviFilterCombo.SelectedIndex switch
        {
            1 => StatusZahteva.CekaOdobrenje,
            2 => StatusZahteva.Potvrdjen,
            _ => null
        };

        var izabranaZgrada = (ZahteviZgradaCombo.SelectedItem as ComboBoxItem)?.Tag as Zgrada;

        ZahteviGrid.ItemsSource = izabranaZgrada is null
            ? _servisi.Zahtevi.ZahteviZaUpravnika(_upravnik.Jmbg, filter)
            : _servisi.Zahtevi.ZahteviZaZgradu(izabranaZgrada.Sifra, filter);
    }

    private void PotvrdiZahtev_Click(object sender, RoutedEventArgs e)
    {
        if (ZahteviGrid.SelectedItem is not Zahtev zahtev)
        {
            Upozori("Izaberite zahtev iz tabele.");
            return;
        }

        try
        {
            _servisi.Zahtevi.PotvrdiZahtev(zahtev.Id);
            Info("Zahtev je potvrđen.");
            UcitajZahteve();
        }
        catch (InvalidOperationException ex)
        {
            Upozori(ex.Message);
        }
    }

    private void OdbijZahtev_Click(object sender, RoutedEventArgs e)
    {
        if (ZahteviGrid.SelectedItem is not Zahtev zahtev)
        {
            Upozori("Izaberite zahtev iz tabele.");
            return;
        }

        try
        {
            _servisi.Zahtevi.OdbijZahtev(zahtev.Id, RazlogBox.Text);
            Info("Zahtev je odbijen.");
            RazlogBox.Clear();
            UcitajZahteve();
        }
        catch (InvalidOperationException ex)
        {
            Upozori(ex.Message);
        }
    }

    // ---- Moje zgrade ----

    private void OsveziMojeZgrade_Click(object sender, RoutedEventArgs e) => UcitajMojeZgrade();

    private void UcitajMojeZgrade()
    {
        MojeZgradeGrid.ItemsSource = _servisi.Zgrade.ZgradeUpravnika(_upravnik.Jmbg);
    }

    private void PotvrdiZgradu_Click(object sender, RoutedEventArgs e)
    {
        if (MojeZgradeGrid.SelectedItem is not Zgrada zgrada)
        {
            Upozori("Izaberite zgradu iz tabele.");
            return;
        }

        try
        {
            _servisi.Zgrade.OdobriZgradu(zgrada.Sifra, _upravnik.Jmbg);
            Info("Zgrada je odobrena i sada je vidljiva korisnicima.");
            UcitajMojeZgrade();
            ZgradeView1.Postavi(_servisi.Zgrade);
        }
        catch (InvalidOperationException ex)
        {
            Upozori(ex.Message);
        }
    }

    private void OdbijZgradu_Click(object sender, RoutedEventArgs e)
    {
        if (MojeZgradeGrid.SelectedItem is not Zgrada zgrada)
        {
            Upozori("Izaberite zgradu iz tabele.");
            return;
        }

        try
        {
            _servisi.Zgrade.OdbijZgradu(zgrada.Sifra, _upravnik.Jmbg);
            Info("Zgrada je odbijena.");
            UcitajMojeZgrade();
            ZgradeView1.Postavi(_servisi.Zgrade);
        }
        catch (InvalidOperationException ex)
        {
            Upozori(ex.Message);
        }
    }

    // ---- Unos stana ----

    private void UcitajStanZgradeCombo()
    {
        StanZgradaCombo.ItemsSource = _servisi.Zgrade
            .ZgradeUpravnika(_upravnik.Jmbg)
            .Where(z => z.Status == StatusZgrade.Odobrena)
            .ToList();
    }

    private void StanZgrada_Changed(object sender, SelectionChangedEventArgs e) => UcitajStanove();

    private void UcitajStanove()
    {
        if (!_spreman)
            return;

        StanoviGrid.ItemsSource = StanZgradaCombo.SelectedItem is Zgrada zgrada
            ? _servisi.Stanovi.StanoviZgrade(zgrada.Sifra)
            : null;
    }

    private void DodajStan_Click(object sender, RoutedEventArgs e)
    {
        if (StanZgradaCombo.SelectedItem is not Zgrada zgrada)
        {
            Upozori("Izaberite zgradu.");
            return;
        }

        if (!int.TryParse(BrojStanaBox.Text.Trim(), out var brojStana) ||
            !int.TryParse(BrojSobaBox.Text.Trim(), out var brojSoba) ||
            !int.TryParse(MaxStanaraBox.Text.Trim(), out var maxStanara))
        {
            Upozori("Broj stana, broj soba i max broj stanara moraju biti celi brojevi.");
            return;
        }

        var stan = new Stan
        {
            SifraZgrade = zgrada.Sifra,
            BrojStana = brojStana,
            Opis = OpisBox.Text.Trim(),
            BrojSoba = brojSoba,
            MaxBrojStanara = maxStanara
        };

        try
        {
            _servisi.Stanovi.DodajStan(stan, _upravnik.Jmbg);
            Info("Stan je uspešno unet.");
            BrojStanaBox.Clear();
            OpisBox.Clear();
            BrojSobaBox.Clear();
            MaxStanaraBox.Clear();
            UcitajStanove();
        }
        catch (InvalidOperationException ex)
        {
            Upozori(ex.Message);
        }
    }

    // ---- Zajedničko ----

    private void Odjava_Click(object sender, RoutedEventArgs e)
    {
        new LoginWindow(_servisi).Show();
        Close();
    }

    private static void Upozori(string poruka) =>
        MessageBox.Show(poruka, "Obaveštenje", MessageBoxButton.OK, MessageBoxImage.Warning);

    private static void Info(string poruka) =>
        MessageBox.Show(poruka, "Uspeh", MessageBoxButton.OK, MessageBoxImage.Information);
}
