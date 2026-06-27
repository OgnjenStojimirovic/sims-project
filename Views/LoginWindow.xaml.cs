using System.Windows;
using StanoviApp.Models;
using StanoviApp.ViewModels;

namespace StanoviApp.Views;

public partial class LoginWindow : Window
{
    private readonly LoginViewModel _viewModel;

    public LoginWindow(AppServices servisi)
    {
        InitializeComponent();
        _viewModel = new LoginViewModel(servisi);
        _viewModel.PrijavaUspesna += OnPrijavaUspesna;
        _viewModel.RegistracijaZatrazena += OnRegistracijaZatrazena;
        DataContext = _viewModel;
    }

    private void Prijava_Click(object sender, RoutedEventArgs e)
        => _viewModel.ExecutePrijava(LozinkaBox.Password);

    private void Registracija_Click(object sender, RoutedEventArgs e)
        => _viewModel.ExecuteOtvoriRegistraciju();

    private void OnPrijavaUspesna(Korisnik korisnik)
    {
        Window glavni = korisnik.Tip switch
        {
            TipKorisnika.Stanar        => new StanarWindow(_viewModel.Servisi, korisnik),
            TipKorisnika.Upravnik      => new UpravnikWindow(_viewModel.Servisi, korisnik),
            TipKorisnika.Administrator => new AdministratorWindow(_viewModel.Servisi, korisnik),
            _ => throw new InvalidOperationException("Nepoznat tip korisnika.")
        };
        glavni.Show();
        Close();
    }

    private void OnRegistracijaZatrazena()
        => new RegistracijaStanaraWindow(_viewModel.Servisi) { Owner = this }.ShowDialog();
}
