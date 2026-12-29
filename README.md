# Fantasy League

Desktop aplikacija za vođenje fantasy fudbalske lige. Korisnik sastavlja tim od fudbalera u okviru budžeta, tim dobija bodove na osnovu učinka igrača po kolima, a timovi se rangiraju u tabeli lige.

Projekat je urađen za predmet **Dizajn i razvoj softvera**.

## Funkcionalnosti

**Menadžer**

- registracija i prijava
- pregled, pretraga i filtriranje igrača
- pravljenje tima, dodavanje i uklanjanje igrača, izbor kapitena
- pregled tabele lige i bodova po igračima
- čuvanje PDF izveštaja sa tabelom lige i sastavom tima

**Administrator** može sve što i menadžer, a uz to:

- dodavanje, izmena i brisanje igrača
- dodavanje kola, unos učinka igrača, zaključavanje i otključavanje kola
- promena sistema bodovanja
- uvoz i izvoz igrača u JSON i XML formatu

## Pravila igre

- Tim ima najviše 11 igrača u formaciji 1-4-4-2 (golman, odbrana, vezni red, napad).
- Budžet tima je 100 M.
- Najviše 3 igrača mogu biti iz istog kluba.
- Korisnik može imati jedan tim u ligi.
- Kapiten donosi duple bodove.
- Boduju se samo zaključana kola, a učinak u zaključanom kolu ne može da se menja.

### Bodovanje

| Događaj | Klasično | Samo golovi |
|---|---|---|
| Igrao manje od 60 minuta | 1 | 0 |
| Igrao 60 ili više minuta | 2 | 0 |
| Gol golmana ili odbrane | 6 | 1 |
| Gol veznog igrača | 5 | 1 |
| Gol napadača | 4 | 1 |
| Asistencija | 3 | 0 |
| Čista mreža, golman ili odbrana (60+ min) | 4 | 0 |
| Čista mreža, vezni (60+ min) | 1 | 0 |
| Žuti karton | -1 | 0 |
| Crveni karton | -3 | 0 |

## Tehnologije

- C# i .NET 10
- WPF, MVVM arhitektura
- Entity Framework Core 10 i SQLite
- System.Text.Json i XmlSerializer
- xUnit
- QuestPDF (Community licenca)

## Struktura projekta

| Projekat | Sadržaj |
|---|---|
| `FantasyLeague.Core` | modeli, baza i migracije, servisi, ViewModel klase |
| `FantasyLeague.App` | WPF ekrani, dijalozi i pokretanje aplikacije |
| `FantasyLeague.Tests` | unit testovi |

`App` i `Tests` zavise od `Core` projekta, a `Core` ne zavisi od WPF-a.

## Dizajn šabloni

| Šablon | Gde se koristi | Namena |
|---|---|---|
| Singleton | `Sesija` | jedna sesija prijavljenog korisnika u celoj aplikaciji |
| Factory | `FabrikaBodovanja` | pravi sistem bodovanja prema podešavanju lige |
| Strategy | `ISistemBodovanja` | zamenljivi načini bodovanja |
| Command | `RelayCommand` | akcije dugmadi odvojene od izgleda |

## Pokretanje

Potrebni su Windows i [.NET 10 SDK](https://dotnet.microsoft.com/download).

**Visual Studio**

1. Klonirati repozitorijum i otvoriti solution `FantasyLeague`.
2. Postaviti `FantasyLeague.App` kao startup projekat.
3. Pokrenuti sa F5.

**Komandna linija**, iz glavnog foldera projekta:

```
dotnet run --project FantasyLeague.App
```

Baza se pravi automatski pri prvom pokretanju, zajedno sa početnim igračima, ligom i administratorskim nalogom. Nalazi se na putanji:

```
%LOCALAPPDATA%\FantasyLeague\fantasy.db
```

Za povratak na početno stanje dovoljno je zatvoriti aplikaciju i obrisati taj fajl.

### Nalog za testiranje

| Uloga | Korisničko ime | Lozinka |
|---|---|---|
| Administrator | `admin` | `admin123` |

Menadžerski nalog se pravi registracijom u aplikaciji.

### Podaci za uvoz

Fajl `Podaci/igraci_premier_liga.json` sadrži 120 igrača Premier lige. Uvozi se na ekranu **Uvoz i izvoz**, kada je prijavljen administrator.

## Testovi

```
dotnet test
```

Testovi pokrivaju ViewModel klase, pravila sastava tima, bodovanje i tabelu, serijalizaciju i pravila uvoza. Umesto baze i prozora koriste lažne servise.

## Poznata ograničenja

- Bodovi se za sva kola računaju prema trenutnom sastavu tima, jer se sastav ne čuva posebno za svako kolo.
- Aplikacija radi sa jednom ligom i lokalnom bazom.