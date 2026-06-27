using System.Windows;
using StanoviApp.Models;
using StanoviApp.ViewModels;

namespace StanoviApp.Views;

public partial class StanarWindow : Window
{
    private readonly StanarViewModel _viewModel;

    public StanarWindow(AppServices servisi, Korisnik stanar)
    {
        InitializeComponent();
        _viewModel = new StanarViewModel(servisi, stanar);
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
