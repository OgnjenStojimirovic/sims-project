using System.Windows;
using StanoviApp.Models;
using StanoviApp.ViewModels;

namespace StanoviApp.Views;

public partial class AdministratorWindow : Window
{
    private readonly AdministratorViewModel _viewModel;

    public AdministratorWindow(AppServices servisi, Korisnik admin)
    {
        InitializeComponent();
        _viewModel = new AdministratorViewModel(servisi, admin);
        _viewModel.OdjavaZatrazena += OnOdjavaZatrazena;
        DataContext = _viewModel;
    }

    private void RegistrujUpravnika_Click(object sender, RoutedEventArgs e)
        => _viewModel.ExecuteRegistrujUpravnika(U_LozinkaBox.Password);

    private void Odjava_Click(object sender, RoutedEventArgs e)
        => _viewModel.ExecuteOdjava();

    private void OnOdjavaZatrazena()
    {
        new LoginWindow(_viewModel.Servisi).Show();
        Close();
    }
}
