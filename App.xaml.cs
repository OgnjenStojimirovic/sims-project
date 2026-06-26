using System.Windows;
using StanoviApp.Views;

namespace StanoviApp;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var servisi = new AppServices();
        new LoginWindow(servisi).Show();
    }
}
