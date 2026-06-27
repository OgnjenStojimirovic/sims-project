using System.Windows;
using StanoviApp.ViewModels;

namespace StanoviApp.Views;

public partial class RegistracijaStanaraWindow : Window
{
    private readonly RegistracijaViewModel _viewModel;

    public RegistracijaStanaraWindow(AppServices servisi)
    {
        InitializeComponent();
        _viewModel = new RegistracijaViewModel(servisi);
        _viewModel.RegistracijaUspesna += Close;
        DataContext = _viewModel;
    }

    private void Registruj_Click(object sender, RoutedEventArgs e)
        => _viewModel.ExecuteRegistruj(LozinkaBox.Password);
}
