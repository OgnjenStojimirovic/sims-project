using System.Windows;
using System.Windows.Controls;
using StanoviApp.Models;
using StanoviApp.Services;

namespace StanoviApp.Views;

public partial class ZgradeView : UserControl
{
    private ZgradaService? _zgradaService;

    // Trenutno prikazan skup (rezultat pretrage ili sve zgrade), pre sortiranja.
    private List<Zgrada> _trenutni = new();

    public ZgradeView()
    {
        InitializeComponent();
    }

    // Prozor poziva ovu metodu da prosledi servis i učita podatke.
    public void Postavi(ZgradaService zgradaService)
    {
        _zgradaService = zgradaService;
        PrikaziSve();
    }

    private void PrikaziSve_Click(object sender, RoutedEventArgs e) => PrikaziSve();

    private void PrikaziSve()
    {
        if (_zgradaService is null)
            return;

        VrednostBox.Clear();
        _trenutni = _zgradaService.VidljiveZgrade();
        Prikazi();
    }

    private void Sort_Changed(object sender, SelectionChangedEventArgs e) => Prikazi();

    // Primeni izabrano sortiranje na trenutno prikazan skup.
    private void Prikazi()
    {
        if (_zgradaService is null)
            return;

        var lista = _trenutni;
        if (SortCombo.SelectedIndex == 1)
            lista = _zgradaService.SortirajPoSpratovima(lista, rastuce: true);
        else if (SortCombo.SelectedIndex == 2)
            lista = _zgradaService.SortirajPoSpratovima(lista, rastuce: false);

        ZgradeGrid.ItemsSource = lista;
    }

    private void Pretrazi_Click(object sender, RoutedEventArgs e)
    {
        if (_zgradaService is null)
            return;

        var vrednost = VrednostBox.Text.Trim();
        List<Zgrada> rezultat;

        switch (KriterijumCombo.SelectedIndex)
        {
            case 0:
                rezultat = _zgradaService.PretragaPoAdresi(vrednost);
                break;
            case 1:
                rezultat = _zgradaService.PretragaPoNaselju(vrednost);
                break;
            case 2:
                if (!int.TryParse(vrednost, out var spratova)) { Upozori("Unesite ceo broj za broj spratova."); return; }
                rezultat = _zgradaService.PretragaPoSpratovima(spratova);
                break;
            case 3:
                if (!int.TryParse(vrednost, out var soba)) { Upozori("Unesite ceo broj za broj soba."); return; }
                rezultat = _zgradaService.PretragaPoBrojuSoba(soba);
                break;
            case 4:
                if (!int.TryParse(vrednost, out var stanara)) { Upozori("Unesite ceo broj za broj stanara."); return; }
                rezultat = _zgradaService.PretragaPoBrojuStanara(stanara);
                break;
            case 5:
                var poOperatoru = PretragaSaOperatorom(vrednost);
                if (poOperatoru is null) return;
                rezultat = poOperatoru;
                break;
            default:
                return;
        }

        _trenutni = rezultat;
        Prikazi();
    }

    // Parsira upit oblika "soba & stanara" ili "soba | stanara".
    private List<Zgrada>? PretragaSaOperatorom(string unos)
    {
        var jeI = unos.Contains('&');
        var jeIli = unos.Contains('|');

        if (jeI == jeIli) // mora tačno jedan operator
        {
            Upozori("Upit mora sadržati tačno jedan operator: & ili |.");
            return null;
        }

        var delovi = unos.Split(jeI ? '&' : '|');
        if (delovi.Length != 2 ||
            !int.TryParse(delovi[0].Trim(), out var soba) ||
            !int.TryParse(delovi[1].Trim(), out var stanara))
        {
            Upozori("Format nije ispravan. Primer: 2 & 3");
            return null;
        }

        return jeI
            ? _zgradaService!.PretragaSobaIStanara(soba, stanara)
            : _zgradaService!.PretragaSobaIliStanara(soba, stanara);
    }

    private static void Upozori(string poruka) =>
        MessageBox.Show(poruka, "Pretraga", MessageBoxButton.OK, MessageBoxImage.Warning);
}
