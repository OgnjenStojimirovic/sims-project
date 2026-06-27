using System.Windows;
using StanoviApp.Models;
using StanoviApp.ViewModels;

namespace StanoviApp.Views;

public partial class UpravnikWindow : Window
{
    private readonly UpravnikViewModel _viewModel;

    public UpravnikWindow(AppServices servisi, Korisnik upravnik)
    {
        InitializeComponent();
        _viewModel = new UpravnikViewModel(servisi, upravnik);
        _viewModel.OdjavaZatrazena += OnOdjavaZatrazena;
        DataContext = _viewModel;
    }

    private void Odjava_Click(object sender, RoutedEventArgs e)
        => _viewModel.ExecuteOdjava();

    private void OnOdjavaZatrazena()
    {
        new LoginWindow(_viewModel.Servisi).Show();
        Close();
    }
}
