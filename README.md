# ECU Parameter Manager & Automotive Telemetry

[![CI](https://github.com/vantohi923/AutomotiveTelemetrySystem/actions/workflows/ci.yml/badge.svg)](https://github.com/vantohi923/AutomotiveTelemetrySystem/actions/workflows/ci.yml)

Aplicație desktop **C# / .NET 8 (Windows Forms)** care gestionează parametrii unui ECU
(*Electronic Control Unit*, calculatorul unei mașini). Un al doilea tab analizează date de telemetrie.

Utilizatorul poate:

- să vadă toți parametrii;
- să adauge, să editeze și să șteargă parametri;
- să încarce valorile parametrilor dintr-un fișier text;
- să importe un CSV cu distanțe și viteze, să evalueze riscul și să vadă graficul.

## Cuprins

1. [Cum pornesc proiectul](#1-cum-pornesc-proiectul)
2. [Ce este un parametru ECU](#2-ce-este-un-parametru-ecu)
3. [Structura proiectului](#3-structura-proiectului)
4. [Diagrama de clase](#4-diagrama-de-clase)
5. [Ce se întâmplă când apăs „Save”](#5-ce-se-întâmplă-când-apăs-save)
6. [Stocarea: în memorie și în SQLite](#6-stocarea-în-memorie-și-în-sqlite)
7. [Validări la adăugare și editare](#7-validări-la-adăugare-și-editare)
8. [Detectarea suprapunerilor (overlap)](#8-detectarea-suprapunerilor-overlap)
9. [Încărcarea din fișier](#9-încărcarea-din-fișier)
10. [Evoluția designului: string, integer, boolean](#10-evoluția-designului-string-integer-boolean)
11. [Delegate și event](#11-delegate-și-event)
12. [RemoveDuplicates](#12-removeduplicates)
13. [Testele](#13-testele)
14. [Tabul Telemetry](#14-tabul-telemetry)
15. [Întrebări de interviu](#15-întrebări-de-interviu)
16. [Limitări și ce aș adăuga](#16-limitări-și-ce-aș-adăuga)
17. [Migrarea de pe .NET Framework pe .NET 8](#17-migrarea-de-pe-net-framework-pe-net-8)

## 1. Cum pornesc proiectul

Ai nevoie de Windows 10 (versiunea 2004 sau mai nouă) și Visual Studio 2022 (17.8 sau mai nou), cu workload-ul
*.NET desktop development*. Acesta instalează și .NET 8 SDK.

1. Deschide `AutomotiveTelemetrySystem.sln`.
2. Click dreapta pe `AutomotiveTelemetryUI` → **Set as Startup Project**.
3. Apasă **F5**. Pachetele NuGet se descarcă singure la prima compilare.
4. Pentru teste: meniul **Test → Run All Tests**.

Din terminal, cu .NET 8 SDK (sau mai nou) instalat:

```powershell
dotnet build
dotnet test
dotnet run --project AutomotiveTelemetryUI
```

Încearcă apoi butonul **Load values from file...** cu fișierele din `samples/`:

| Fișier | Ce demonstrează |
|---|---|
| `ecu-parameters.txt` | import corect: se schimbă trei valori |
| `ecu-parameters-invalid.txt` | import cu greșeli: se afișează toate erorile și nu se schimbă nimic |
| `telemetry.csv` | date pentru tabul Telemetry |

## 2. Ce este un parametru ECU

Memoria unui ECU este un șir lung de bytes, fiecare cu o adresă. Un parametru este o zonă din acest șir:

| Câmp | Exemplu | Explicație |
|---|---|---|
| `Name` | `SW Version` | numele, unic |
| `StartAddress` | `0x1000` | adresa primului byte |
| `Length` | `8` | câți bytes ocupă |
| `Value` | `1234` | valoarea, păstrată ca text |
| `Type` | `String` | cum se interpretează valoarea |

Ultimul byte ocupat este `EndAddress = StartAddress + Length - 1`.
Pentru exemplul de mai sus: `0x1000 + 8 - 1 = 0x1007`.

Adresele se scriu de obicei în hexazecimal (baza 16): `0x1000` înseamnă 4096.

## 3. Structura proiectului

```text
AutomotiveTelemetrySystem.sln
├── TelemetryCore/                 logica aplicației, fără interfață
│   ├── Ecu/
│   │   ├── EcuParameter.cs              clasa abstractă de bază
│   │   ├── StringParameter.cs           parametru text
│   │   ├── IntegerParameter.cs          parametru număr întreg
│   │   ├── BooleanParameter.cs          parametru true/false
│   │   ├── ParameterType.cs             enum cu tipurile
│   │   ├── EcuParameterFactory.cs       creează clasa potrivită pentru un tip
│   │   ├── OverlapDetector.cs           detectează suprapunerile
│   │   ├── ParameterValidator.cs        regulile de validare
│   │   ├── IParameterRepository.cs      interfața pentru stocare
│   │   ├── InMemoryParameterRepository.cs   stocare într-un Dictionary
│   │   ├── ParameterFileParser.cs       citește textul „Nume = Valoare”
│   │   ├── EcuParameterService.cs       Add, Update, Delete, Import
│   │   ├── ParametersChangedEventArgs.cs    delegate-ul și datele evenimentului
│   │   ├── OperationResult.cs           succes sau listă de erori
│   │   └── AddressParser.cs             transformă "0x1000" în număr
│   ├── Telemetry/                 analiza distanță/viteză
│   └── Utils/StringUtils.cs       RemoveDuplicates
├── TelemetryCore.Data/            salvarea în SQLite, cu Entity Framework Core
│   ├── ParameterRecord.cs         un rând din tabelul Parameters
│   ├── EcuDbContext.cs            tabelul, cheia și regulile coloanelor
│   └── SqliteParameterRepository.cs   implementează IParameterRepository
├── AutomotiveTelemetryUI/         ferestrele Windows Forms
│   ├── Program.cs                 punctul de pornire
│   ├── MainForm.cs                fereastra principală
│   ├── ParameterEditForm.cs       dialogul Add/Edit
│   └── TelemetryControl.cs        tabul Telemetry
├── TelemetryCore.Tests/           teste automate MSTest
└── samples/                       fișiere de încercat
```

**De ce sunt patru proiecte?** Interfața și baza de date depind de logică, dar logica nu știe nimic despre ele.
Așa pot testa logica fără să deschid ferestre și pot schimba Windows Forms cu WPF, sau SQLite cu altă bază de date,
fără să rescriu regulile.

Fișierele `*.Designer.cs` conțin doar poziția și aspectul controalelor. Visual Studio le modifică atunci când
lucrezi în editorul vizual.

**Ordinea recomandată de citit codul:** `EcuParameter` → `StringParameter` → `OverlapDetector` →
`ParameterValidator` → `EcuParameterService` → `MainForm`.

## 4. Diagrama de clase

```mermaid
classDiagram
    class EcuParameter {
        <<abstract>>
        +string Name
        +uint StartAddress
        +int Length
        +string Value
        +long EndAddress
        +ParameterType Type*
        +GetValueErrors()* IEnumerable~string~
    }
    class StringParameter
    class IntegerParameter
    class BooleanParameter
    class EcuParameterFactory {
        <<static>>
        +Create(type, name, startAddress, length, value) EcuParameter
    }
    class OverlapDetector {
        <<static>>
        +AreOverlapping(first, second) bool
    }
    class ParameterValidator {
        +Validate(parameter, others) List~string~
    }
    class IParameterRepository {
        <<interface>>
        +GetAll() List~EcuParameter~
        +Find(name) EcuParameter
        +Add(parameter) void
        +Remove(name) bool
    }
    class InMemoryParameterRepository
    class SqliteParameterRepository
    class ParameterFileParser {
        <<static>>
        +Parse(text, errors) List~ParameterFileEntry~
    }
    class EcuParameterService {
        +ParametersChanged event
        +GetAll() List~EcuParameter~
        +Add(parameter) OperationResult
        +Update(currentName, updated) OperationResult
        +Delete(name) OperationResult
        +ImportValues(text) OperationResult
        +ImportValuesFromFile(path) OperationResult
    }
    class MainForm
    class ParameterEditForm

    EcuParameter <|-- StringParameter
    EcuParameter <|-- IntegerParameter
    EcuParameter <|-- BooleanParameter
    IParameterRepository <|.. InMemoryParameterRepository
    IParameterRepository <|.. SqliteParameterRepository
    InMemoryParameterRepository o-- EcuParameter
    EcuParameterService --> IParameterRepository
    EcuParameterService --> ParameterValidator
    EcuParameterService ..> ParameterFileParser
    EcuParameterService ..> EcuParameterFactory
    ParameterValidator ..> OverlapDetector
    MainForm --> EcuParameterService
    MainForm ..> ParameterEditForm
    ParameterEditForm --> EcuParameterService
```

Cum se citesc săgețile:

| Simbol | Înseamnă | Exemplu |
|---|---|---|
| triunghi, linie plină | moștenire (*este un*) | `StringParameter` este un `EcuParameter` |
| triunghi, linie întreruptă | implementează interfața | `InMemoryParameterRepository` |
| romb | conține o colecție | repository-ul conține parametri |
| săgeată, linie plină | păstrează o referință | serviciul are un repository |
| săgeată, linie întreruptă | doar folosește | validatorul folosește `OverlapDetector` |

## 5. Ce se întâmplă când apăs „Save”

1. `ParameterEditForm` transformă textul din căsuțe în numere (adresa și lungimea).
2. `EcuParameterFactory` creează un `StringParameter`, `IntegerParameter` sau `BooleanParameter`.
3. Formularul apelează `EcuParameterService.Add` sau `Update`.
4. Serviciul cere validatorului lista de erori.
5. Dacă există erori, serviciul întoarce un `OperationResult` cu ele. Fereastra le arată și rămâne deschisă.
6. Dacă nu există erori, parametrul este salvat în repository.
7. Serviciul declanșează evenimentul `ParametersChanged`, iar `MainForm` reîncarcă tabelul.

Interfața nu conține reguli de business. Dacă aș face și o aplicație web, ar folosi același serviciu.

## 6. Stocarea: în memorie și în SQLite

Există două implementări ale aceleiași interfețe, `IParameterRepository`:

| Clasă | Unde ține datele | Folosită de |
|---|---|---|
| `InMemoryParameterRepository` | un `Dictionary`, se pierde la închidere | testele serviciului (rapide, fără fișiere) |
| `SqliteParameterRepository` | fișierul `%LOCALAPPDATA%\AutomotiveTelemetry\ecu-parameters.db` | aplicația |

### În memorie

Parametrii sunt într-un `Dictionary<string, EcuParameter>`, cu numele drept cheie.

**De ce Dictionary și nu List?**

- La import caut fiecare parametru după nume. În `Dictionary` căutarea este, în medie, O(1); în `List` este O(n).
- Cheile sunt unice, deci nu pot exista două nume identice.
- Cu `StringComparer.OrdinalIgnoreCase`, `SW Version` și `sw version` sunt același nume.

**Dezavantajul:** un `Dictionary` nu garantează ordinea, așa că `GetAll()` sortează după adresă.

**De ce există interfața `IParameterRepository`?** Serviciul nu știe unde sunt datele. Pentru o bază de date
am scris o clasă nouă, `SqliteParameterRepository`, și am schimbat o singură linie în `Program.cs`.

### În SQLite, cu Entity Framework Core

`TelemetryCore.Data` e un proiect separat, ca logica să nu depindă de Entity Framework.

- **Un rând nu e un `EcuParameter`.** `EcuParameter` e imutabil și are trei subclase; un rând din tabel e simplu și are
  setteri. `ParameterRecord` e rândul, iar repository-ul le transformă unul în altul, cu `EcuParameterFactory`.
- **Numele e cheia, cu `COLLATE NOCASE`.** Ca în `Dictionary`, `SW Version` și `sw version` sunt același nume, iar baza
  de date refuză al doilea.
- **Tipul e salvat ca text** (`Integer`), nu ca număr: tabelul se citește ușor, iar dacă reordonez `enum`-ul, rândurile
  vechi nu își schimbă sensul.
- **Un `DbContext` scurt pentru fiecare operație**, deschis și închis în aceeași metodă: nu păstrez stare între apeluri.
- **`EnsureCreated()`** creează fișierul și tabelul la prima pornire. Ajunge pentru un singur tabel; dacă structura s-ar
  schimba des, următorul pas ar fi migrările EF Core.
- Parametrii de exemplu se adaugă doar când baza e goală, deci nu se dublează la fiecare pornire.

**Ce n-a mers: un bug ascuns de stocarea în memorie.** La editare, serviciul scotea parametrul vechi din comparație cu
`p != current`, adică după **referință**. În memorie, `Find()` și `GetAll()` întorc exact aceleași obiecte, deci mergea.
SQLite creează obiecte noi la fiecare citire, așa că parametrul rămânea în listă și „exista deja”: **orice editare era
refuzată**. Testul `Service_UpdateAndImport_WorkOnTheDatabase` a prins bug-ul; acum comparația se face după nume.

Testele pentru SQLite (`SqliteParameterRepositoryTests`) folosesc câte un fișier temporar și îl șterg la final.

**De ce este `EcuParameter` imutabil** (proprietăți doar cu `get`)? Nimeni nu poate scrie
`parameter.Length = -5` ocolind validarea. Ca să modific ceva, creez un obiect nou și îl trec prin serviciu.

## 7. Validări la adăugare și editare

| Ce verific | De ce |
|---|---|
| Numele nu este gol | nu ar putea fi identificat |
| Numele nu conține `=`, `;`, `#` sau linie nouă | au rol special în fișierul de import |
| Numele este unic (nu contează literele mari/mici) | importul caută după nume |
| Adresa este hexazecimală (`0x1000`) sau zecimală (`4096`) | altfel nu este o adresă |
| Lungimea este cel puțin 1 byte | un parametru trebuie să ocupe memorie |
| Parametrul nu depășește `0xFFFFFFFF` | adresele au 32 de biți |
| Valoarea nu este goală | |
| **String:** caractere ASCII și text care încape în `Length` | un caracter ocupă un byte |
| **Integer:** număr întreg, lungime 1, 2, 4 sau 8, care încape | pe 1 byte cu semn încap doar -128…127 |
| **Boolean:** `true` sau `false`, lungime 1 | |
| Nu se suprapune cu alt parametru | ar strica valoarea celuilalt |

Validatorul întoarce **toate** erorile găsite, nu doar prima, ca utilizatorul să le repare dintr-o dată.

La editare, versiunea veche a parametrului este scoasă din comparație. Altfel, parametrul s-ar suprapune cu el însuși.

## 8. Detectarea suprapunerilor (overlap)

Doi parametri se suprapun dacă au cel puțin un byte comun:

```csharp
public static bool AreOverlapping(EcuParameter first, EcuParameter second)
{
    return first.StartAddress <= second.EndAddress
        && second.StartAddress <= first.EndAddress;
}
```

(În proiect, metoda verifică și dacă parametrii sunt `null`.)

**Ideea:** două intervale *nu* se suprapun doar dacă unul se termină înainte să înceapă celălalt.
Condiția de mai sus este exact opusul.

```text
Adrese:   100       105       110       115
A         [==========]                            100..109
B                   [==========]                  109..118   → overlap (byte-ul 109)
C                    [==========]                 110..119   → fără overlap cu A
```

**Capcană:** `EndAddress` este `long`, nu `uint`. Pentru adresa `0xFFFFFFFF` și lungimea 4, suma nu încape
în `uint` și ar reveni la un număr mic, iar rezultatul ar fi greșit.

## 9. Încărcarea din fișier

Format: `Nume = Valoare`, cu perechile separate prin `;` sau prin linie nouă. Liniile care încep cu `#` sunt comentarii.

```text
# exemplu
SW Version = 1234; HW Version = 5678
Serial No = ABC123
```

Fișierul schimbă doar **valorile** parametrilor existenți. Nu creează parametri, pentru că nu conține adresa și lungimea.

| Problemă | Unde este tratată |
|---|---|
| Fișierul nu există sau este blocat de alt program | `EcuParameterService` (`IOException`) |
| Nu am dreptul să îl citesc | `EcuParameterService` (`UnauthorizedAccessException`) |
| Este mai mare de 1 MB | `EcuParameterService` |
| Este gol sau are doar comentarii | `ParameterFileParser` |
| Lipsește `=` | `ParameterFileParser` |
| Lipsește numele sau valoarea | `ParameterFileParser` |
| Același parametru apare de două ori | `ParameterFileParser` |
| Parametrul nu există în aplicație | `EcuParameterService` |
| Valoarea este prea lungă sau de alt tip | `GetValueErrors()` al parametrului |

**Totul sau nimic:** dacă o singură linie este greșită, nu se schimbă nicio valoare. Un ECU cu jumătate din date noi
și jumătate vechi ar fi mai periculos decât un import refuzat. Erorile de conținut includ numărul liniei.

**De ce nu arunc excepții pentru date greșite?** O linie greșită într-un fișier este o situație normală, așa că o
raportez în `OperationResult`. Excepțiile le folosesc pentru greșeli de programare (de exemplu un argument `null`)
și le prind pe cele venite de la disc.

## 10. Evoluția designului: string, integer, boolean

Prima variantă ar fi fost o singură clasă cu `Value` de tip `string`. Când apar tipuri noi, soluția rapidă
este un `if` pe tip în validare, în import și peste tot unde se folosește valoarea. Fiecare tip nou ar însemna
modificări în multe locuri.

Soluția din proiect folosește **moștenire și polimorfism**: clasa de bază are ce este comun, iar fiecare clasă
derivată are regulile ei în `GetValueErrors()`. Validatorul apelează `parameter.GetValueErrors()` fără să știe ce tip este.

**Ce fac dacă apare tipul `Double`?**

1. Adaug `Double` în `ParameterType`.
2. Creez clasa `DoubleParameter : EcuParameter`.
3. Adaug un `case` în `EcuParameterFactory`.

Validatorul, serviciul, importul și interfața rămân neschimbate; lista de tipuri din dialog se completează singură din `enum`.
Acesta este principiul **Open/Closed**: deschis pentru extindere, închis pentru modificare.

`Value` rămâne text deoarece așa vine din interfață și din fișier. Tipul decide dacă textul este valid.

## 11. Delegate și event

Un **delegate** este un tip care descrie semnătura unei metode. O variabilă de acest tip poate ține o metodă.
Un **event** este un delegate protejat: alții se pot abona, dar doar clasa care îl deține îl poate declanșa.

```csharp
// 1. Tipul: orice metodă care primește (object, ParametersChangedEventArgs)
public delegate void ParametersChangedEventHandler(object sender, ParametersChangedEventArgs e);

// 2. Evenimentul, în EcuParameterService
public event ParametersChangedEventHandler ParametersChanged;

// 3. Abonarea, în MainForm
_service.ParametersChanged += Service_ParametersChanged;

// 4. Declanșarea, în serviciu
ParametersChanged?.Invoke(this, new ParametersChangedEventArgs(message));
```

**La ce ajută?** Serviciul anunță „s-a schimbat ceva”, fără să știe că există o fereastră.

Am scris delegate-ul explicit ca să se vadă mecanismul. În practică se folosește de obicei cel gata făcut,
`EventHandler<ParametersChangedEventArgs>`. Alte delegate-uri din .NET: `Action` (nu întoarce nimic),
`Func<T, TResult>` (întoarce un rezultat) și `Predicate<T>` (întoarce `bool`).

## 12. RemoveDuplicates

Cerința: elimină caracterele duplicate, păstrează prima apariție și ordinea inițială.

```csharp
public static string RemoveDuplicates(string input)
{
    if (input == null) throw new ArgumentNullException(nameof(input));

    var seen = new HashSet<char>();
    var result = new StringBuilder();

    foreach (char c in input)
    {
        if (seen.Add(c))        // false dacă litera a mai apărut
        {
            result.Append(c);
        }
    }

    return result.ToString();
}
```

`"programming"` → `"progamin"`

- `HashSet` verifică în O(1), în medie, dacă un caracter a mai apărut. Toată metoda este O(n).
- `StringBuilder` evită crearea unui string nou la fiecare literă, pentru că `string` este imutabil.
- `a` și `A` sunt caractere diferite.

## 13. Testele

Testele urmează modelul **Arrange – Act – Assert**: pregătesc datele, apelez metoda, verific rezultatul.

Cazurile pentru overlap, unde primul parametru ocupă mereu bytes 100–109:

| # | Al doilea parametru | Overlap? | Ce verifică |
|---|---|---|---|
| 1 | 200–209 | Nu | departe unul de altul |
| 2 | 110–119 | Nu | lipiți, imediat după |
| 3 | 90–99 | Nu | lipiți, imediat înainte |
| 4 | 109–118 | Da | doar ultimul byte comun |
| 5 | 91–100 | Da | doar primul byte comun |
| 6 | 100–109 | Da | identici |
| 7 | 103–104 | Da | al doilea este în interiorul primului |
| 8 | 50–149 | Da | primul este în interiorul celui de-al doilea |

Fiecare caz este verificat și cu parametrii inversați. Cele mai importante sunt cazurile 2–5: acolo se vede
o greșeală de tip `<` în loc de `<=`.

Celelalte fișiere testează regulile fiecărui tip, adăugarea, editarea, ștergerea, importul, evenimentul,
`RemoveDuplicates` și evaluarea riscului.

`[DataTestMethod]` cu `[DataRow(...)]` rulează același test cu mai multe seturi de date.
`[TestInitialize]` rulează înaintea fiecărui test, deci testele nu se influențează între ele.

**Testele rulează automat** la fiecare push, cu GitHub Actions ([.github/workflows/ci.yml](.github/workflows/ci.yml)):

| Job | Ce face | De ce |
|---|---|---|
| Logic tests (Linux) | rulează testele logicii pe Ubuntu | dovedește că `TelemetryCore` nu depinde de Windows |
| Build and test (Windows) | compilează toată soluția, cu avertismentele tratate ca erori, și rulează testele | prinde și greșelile din interfață |

## 14. Tabul Telemetry

Citește un CSV cu coloanele `TimestampSeconds,DistanceMeters,SpeedKmph` și calculează un nivel de risc.
Regulile sunt verificate în această ordine:

| Condiție | Rezultat |
|---|---|
| viteza ≤ 0 | `Idle` |
| distanța < 5 m și viteza > 30 km/h | `EmergencyBrake` |
| distanța < 15 m și viteza > 50 km/h | `Warning` |
| altfel | `Safe` |

Graficul este desenat cu biblioteca `ScottPlot`. Prima variantă folosea `LiveCharts` 0.9, scrisă doar pentru
.NET Framework; la trecerea pe .NET 8 am înlocuit-o (vezi secțiunea 17).

## 15. Întrebări de interviu

**Povestește-mi despre proiect.**
Este o aplicație Windows Forms care gestionează parametrii unui ECU. Are patru proiecte: logica, salvarea în SQLite,
interfața și testele.
Partea interesantă este validarea: doi parametri nu au voie să ocupe aceeași zonă de memorie.

**De ce clasă abstractă și nu interfață pentru `EcuParameter`?**
Tipurile au date și cod comune (numele, adresa, calculul lui `EndAddress`). O clasă abstractă le poate conține.
Pentru repository am ales o interfață, pentru că acolo există doar un contract, fără cod comun.

**Ce este dependency injection și unde o folosești?**
O clasă primește obiectele de care are nevoie prin constructor, în loc să le creeze singură. `EcuParameterService`
primește repository-ul și validatorul, iar `Program.cs` le creează.

**Ce principii SOLID se văd aici?**
*Single Responsibility*: parserul doar citește textul, validatorul doar verifică.
*Open/Closed*: tipurile noi de parametri.
*Dependency Inversion*: serviciul depinde de `IParameterRepository`, nu de `Dictionary`.

**Ce complexitate are verificarea suprapunerii?**
Pentru un parametru nou îl compar cu toți ceilalți, deci O(n). Ajunge pentru câteva mii de parametri.
Pentru foarte mulți aș ține lista sortată după adresă și aș verifica doar vecinii.

**Care e diferența dintre `abstract` și `virtual`?**
O metodă `abstract` nu are implementare și trebuie suprascrisă. Una `virtual` are o implementare care poate fi suprascrisă.

**Ce face `using (var dialog = ...)`?**
Apelează automat `Dispose()` la final, chiar dacă apare o excepție, și eliberează resursele ferestrei.

**Ce face `yield return`?**
Întoarce elementele unul câte unul, fără să creez eu o listă. Îl folosesc în `GetValueErrors()`.

**Care e diferența dintre .NET Framework și .NET (Core)?**
.NET Framework rulează doar pe Windows, iar 4.8.1 este ultima versiune. .NET 5+ este varianta modernă, care merge și
pe Linux și macOS. Proiectul a pornit pe .NET Framework 4.7.2 și l-am mutat pe .NET 8 (secțiunea 17). Logica,
`TelemetryCore`, țintește `net8.0` simplu, deci rulează și pe Linux; doar interfața are nevoie de Windows.

## 16. Limitări și ce aș adăuga

- Importul din fișier verifică totul înainte să schimbe ceva, dar apoi salvează valorile una câte una, fără o tranzacție.
  Dacă discul cedează exact la mijloc, o parte din valori ar fi salvate. Următorul pas: o tranzacție în repository.
- Baza de date se creează cu `EnsureCreated()`, fără migrări.
- Aplicația nu comunică cu un ECU real; lucrează doar cu lista de parametri.
- O valoare din fișier nu poate conține `;`, pentru că este separator.
- Cititorul CSV din tabul Telemetry sare peste liniile cu mai puțin de trei coloane, fără mesaj.

**Exerciții bune înainte de interviu:** adaugă tipul `Double` urmând pașii din secțiunea 10, apoi scrie
`JsonParameterRepository`, care implementează `IParameterRepository`.

## 17. Migrarea de pe .NET Framework pe .NET 8

Proiectul a fost scris pe .NET Framework 4.7.2. L-am mutat pe .NET 8, pentru că .NET Framework nu mai primește
funcții noi și rulează doar pe Windows.

| Proiect | Înainte | Acum | De ce |
|---|---|---|---|
| `TelemetryCore` | `net472` | `net8.0` | logica nu are interfață, deci nu are nevoie de Windows |
| `TelemetryCore.Tests` | `net472`, MSTest 2 | `net8.0`, MSTest 3 | testele logicii rulează și pe Linux |
| `AutomotiveTelemetryUI` | `net472` | `net8.0-windows10.0.19041.0` | Windows Forms există doar pe Windows |

**Ce a mers fără nicio schimbare:** tot codul din `TelemetryCore` și toate cele 69 de teste. Separarea logicii de
interfață a făcut migrarea mică.

**Ce n-a mers:** biblioteca de grafice `LiveCharts` 0.9 există doar pentru .NET Framework. Se compila pe .NET 8, dar cu
avertismentul `NU1701` („pachetul poate să nu fie compatibil”). Am înlocuit-o cu `ScottPlot` 5, care suportă .NET 8.

**A doua problemă:** și `ScottPlot` dădea `NU1701`, din cauza unei dependențe, `SkiaSharp.Views.WindowsForms`. Am
căutat în pachet: varianta lui pentru .NET 8 cere Windows 10, versiunea 19041 (`net8.0-windows10.0.19041.0`).
Proiectul cerea doar `net8.0-windows`, adică „orice Windows”, așa că NuGet alegea varianta veche, pentru .NET Framework.
Soluția corectă a fost să schimb ținta proiectului, nu să ascund avertismentul. Acum compilarea are 0 avertismente.

**De ce .NET 8 și nu .NET 10?** Visual Studio 2022 deschide proiecte .NET 8, dar nu .NET 10 (pentru acesta e nevoie
de Visual Studio 2026). Trecerea la .NET 10 înseamnă schimbarea unui singur rând, `<TargetFramework>`, în fiecare proiect.
