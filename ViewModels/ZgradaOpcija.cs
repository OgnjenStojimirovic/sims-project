using StanoviApp.Models;

namespace StanoviApp.ViewModels;

public class ZgradaOpcija
{
    public string Prikaz { get; }
    public Zgrada? Zgrada { get; }

    public ZgradaOpcija(string prikaz, Zgrada? zgrada)
    {
        Prikaz = prikaz;
        Zgrada = zgrada;
    }
}
