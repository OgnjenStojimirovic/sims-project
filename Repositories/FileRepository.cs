using System.Globalization;
using System.IO;
using System.Text;

namespace StanoviApp.Repositories;

// Bazna klasa koja čuva entitete u CSV datoteku (jedan red = jedan entitet).
// Prvi red je zaglavlje. Konkretni repozitorijum definiše kako se entitet
// pretvara u red (USlog) i kako se red pretvara u entitet (IzSloga).
public abstract class FileRepository<T>
{
    private const char Separator = ';';
    private readonly string _putanja;

    protected FileRepository(string imeFajla)
    {
        var folder = "Data";
        Directory.CreateDirectory(folder);
        _putanja = Path.Combine(folder, imeFajla);
    }

    // Zaglavlje CSV fajla (nazivi kolona razdvojeni ';').
    protected abstract string Zaglavlje { get; }

    // Pretvara jedan entitet u jedan CSV red.
    protected abstract string USlog(T entitet);

    // Pravi entitet iz polja jednog CSV reda.
    protected abstract T IzSloga(string[] polja);

    protected List<T> UcitajSve()
    {
        var rezultat = new List<T>();
        if (!File.Exists(_putanja))
            return rezultat;

        var linije = File.ReadAllLines(_putanja, Encoding.UTF8);

        // Prvi red je zaglavlje, pa ga preskačemo.
        for (var i = 1; i < linije.Length; i++)
        {
            if (string.IsNullOrWhiteSpace(linije[i]))
                continue;

            var polja = linije[i].Split(Separator);
            rezultat.Add(IzSloga(polja));
        }

        return rezultat;
    }

    protected void SacuvajSve(List<T> entiteti)
    {
        var builder = new StringBuilder();
        builder.AppendLine(Zaglavlje);
        foreach (var entitet in entiteti)
            builder.AppendLine(USlog(entitet));

        File.WriteAllText(_putanja, builder.ToString(), Encoding.UTF8);
    }

    // Spaja polja u jedan CSV red.
    protected static string Red(params string[] polja) =>
        string.Join(Separator, polja);

    // Čisti tekstualno polje da separator/prelom reda ne pokvari CSV.
    protected static string Polje(string vrednost) =>
        vrednost.Replace(Separator, ',').Replace('\r', ' ').Replace('\n', ' ');

    // Pomoćno za zapis celog broja u neutralnom formatu.
    protected static string Broj(int vrednost) =>
        vrednost.ToString(CultureInfo.InvariantCulture);

    // Pomoćno za čitanje celog broja u neutralnom formatu.
    protected static int Broj(string vrednost) =>
        int.Parse(vrednost, CultureInfo.InvariantCulture);
}
