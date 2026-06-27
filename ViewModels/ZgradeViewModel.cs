using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using StanoviApp.Models;
using StanoviApp.Services;

namespace StanoviApp.ViewModels;

public class ZgradeViewModel : BaseViewModel
{
    private readonly ZgradaService _zgradaService;
    private List<Zgrada> _trenutni = new();

    public ObservableCollection<Zgrada> Zgrade { get; } = new();

    private int _sort;
    public int IzabratoSortiranje
    {
        get => _sort;
        set { _sort = value; OnPropertyChanged(); Prikazi(); }
    }

    private int _kriterijum;
    public int IzabraniKriterijum
    {
        get => _kriterijum;
        set { _kriterijum = value; OnPropertyChanged(); }
    }

    private string _vrednost = string.Empty;
    public string VrednostPretrage
    {
        get => _vrednost;
        set { _vrednost = value; OnPropertyChanged(); }
    }

    public ICommand PretragaCommand { get; }
    public ICommand PrikaziSveCommand { get; }

    public ZgradeViewModel(ZgradaService zgradaService)
    {
        _zgradaService = zgradaService;
        PretragaCommand = new RelayCommand(_ => ExecutePretraga());
        PrikaziSveCommand = new RelayCommand(_ => ExecutePrikaziSve());
        ExecutePrikaziSve();
    }

    public void Osvezi() => ExecutePrikaziSve();

    private void ExecutePrikaziSve()
    {
        VrednostPretrage = string.Empty;
        _trenutni = _zgradaService.VidljiveZgrade();
        Prikazi();
    }

    private void Prikazi()
    {
        var lista = IzabratoSortiranje switch
        {
            1 => _zgradaService.SortirajPoSpratovima(_trenutni, rastuce: true),
            2 => _zgradaService.SortirajPoSpratovima(_trenutni, rastuce: false),
            _ => _trenutni
        };

        Zgrade.Clear();
        foreach (var z in lista)
            Zgrade.Add(z);
    }

    private void ExecutePretraga()
    {
        var vrednost = VrednostPretrage.Trim();
        List<Zgrada> rezultat;

        switch (IzabraniKriterijum)
        {
            case 0:
                rezultat = _zgradaService.PretragaPoAdresi(vrednost);
                break;
            case 1:
                rezultat = _zgradaService.PretragaPoNaselju(vrednost);
                break;
            case 2:
                if (!int.TryParse(vrednost, out var spratova))
                { Upozori("Unesite ceo broj za broj spratova."); return; }
                rezultat = _zgradaService.PretragaPoSpratovima(spratova);
                break;
            case 3:
                if (!int.TryParse(vrednost, out var soba))
                { Upozori("Unesite ceo broj za broj soba."); return; }
                rezultat = _zgradaService.PretragaPoBrojuSoba(soba);
                break;
            case 4:
                if (!int.TryParse(vrednost, out var stanara))
                { Upozori("Unesite ceo broj za broj stanara."); return; }
                rezultat = _zgradaService.PretragaPoBrojuStanara(stanara);
                break;
            case 5:
                var poOperatoru = ExecutePretragaSaOperatorom(vrednost);
                if (poOperatoru is null) return;
                rezultat = poOperatoru;
                break;
            default:
                return;
        }

        _trenutni = rezultat;
        Prikazi();
    }

    private List<Zgrada>? ExecutePretragaSaOperatorom(string unos)
    {
        var jeI = unos.Contains('&');
        var jeIli = unos.Contains('|');

        if (jeI == jeIli)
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
            ? _zgradaService.PretragaSobaIStanara(soba, stanara)
            : _zgradaService.PretragaSobaIliStanara(soba, stanara);
    }

    private static void Upozori(string poruka) =>
        MessageBox.Show(poruka, "Pretraga", MessageBoxButton.OK, MessageBoxImage.Warning);
}
