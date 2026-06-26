# Upravljanje zgradama i stanovima — GUI verzija (WPF, .NET 8)

Grafička aplikacija (WPF) koja koristi iste Model / Repository / Service slojeve kao konzolna verzija.
GUI sloj (prozori) je u folderu `Views/`. Podaci se čuvaju u CSV datotekama u `Data/`
(`korisnici.csv`, `zgrade.csv`, `stanovi.csv`, `zahtevi.csv`).

## Šta je potrebno (WPF radi samo na Windows-u!)

- Windows
- .NET 8 SDK (Desktop) — dolazi uz Visual Studio 2022 (workload „.NET desktop development“)

## Pokretanje

Visual Studio: otvori `StanoviApp.Wpf.csproj` → Start (F5).
Komandna linija (Windows): `cd StanoviApp.Wpf` pa `dotnet run`.

## Početni nalozi (već postoje u podacima)

| Uloga         | Email                | Lozinka       |
|---------------|----------------------|---------------|
| Administrator | admin@gmail.com      | admin123      |
| Upravnik      | upravnik@gmail.com   | upranvik123   |
| Stanar        | ogi@gmail.com        | ogi123        |

## Početni podaci (vezani za Novi Sad)

- 5 zgrada (3 odobrene i vidljive: Grbavica, Liman, Rotkvarija; 2 na čekanju: Liman, Centar) — sve pripadaju upravniku.
- 5 stanova raspoređenih po odobrenim zgradama.
- 4 zahteva stanara „ogi“ (potvrđen, dva na čekanju, jedan odbijen sa razlogom) — pogodno za demonstraciju filtera.

Demo ideje: prijava kao upravnik → tab „Moje zgrade“ → odobri zgradu na čekanju; tab „Zahtevi“ → potvrdi/odbij zahtev.
Prijava kao ogi → tab „Zgrade“ (prikaz + pretraga, npr. naselje „an“ → Liman, ili „2 & 3“) → podnesi zahtev
(za stan Z001/1 dobićeš upozorenje jer je već zauzet).

## Provere unosa (validacije)

- JMBG mora imati tačno 13 cifara; email mora biti ispravnog formata; telefon 6-15 cifara.
- Obavezna polja ne smeju biti prazna.
- Broj spratova / soba / stanara / stana mora biti veći od 0.
- Zgrada se ne može uneti sa nepostojećim upravnikom, niti sa već postojećom šifrom.
- Email i JMBG moraju biti jedinstveni pri registraciji.

## Prozori (Views/)

- `LoginWindow` — prijava + registracija stanara
- `RegistracijaStanaraWindow` — forma za registraciju
- `ZgradeView` — zajednička kontrola: prikaz i pretraga zgrada u jednoj tabeli (sortiranje + pretraga + „Prikaži sve“)
- `StanarWindow`, `UpravnikWindow`, `AdministratorWindow` — meniji po ulogama (TabControl)
