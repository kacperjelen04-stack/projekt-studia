# CommerceFlow — Etap 1: interfejs + produkty

Pierwszy etap zaliczeniowego projektu C#/.NET Blazor, przygotowany z myślą o macOS.

## Wymagania
- .NET 10 SDK (sprawdzenie: `dotnet --version`)
- Przeglądarka oraz opcjonalnie VS Code + C# Dev Kit

## Uruchomienie na MacBooku

```bash
cd CommerceFlow
dotnet restore
dotnet run --launch-profile http
```

Otwórz **http://localhost:5080**.

## Co działa?
- Dashboard z realnymi danymi pobieranymi z bieżącego katalogu.
- Lista produktów, wyszukiwanie i filtr kategorii.
- Dodawanie, edycja i usuwanie produktów (z potwierdzeniem).
- Walidacja formularzy, unikalne SKU, zablokowany ujemny stan magazynowy.
- Podział na `Domain`, `Application`, `Infrastructure` i UI.
- Przykładowe dane startowe.

## Co jeszcze NIE działa?
- **Brak SQL i trwałości danych** — repozytorium jest w pamięci RAM. Po nowym połączeniu lub restarcie dane startują od nowa.
- Zamówienia, klienci, rabaty, raporty sprzedaży — kolejne etapy.
- Nie jest to jeszcze pełny projekt do oddania.

## OOP pokazane w tym etapie
- `Product`: klasa i obiekty.
- Prywatne settery i `Update`: enkapsulacja oraz kontrola poprawności.
- `IProductRepository`: interfejs i odseparowanie logiki od sposobu przechowywania.
- `ProductService`: logika aplikacji (SRP / zależność od abstrakcji).

W Etapie 2 `InMemoryProductRepository` zastąpimy implementacją wykorzystującą SQLite i EF Core.

## Pierwsze commity

```bash
git init
git add .
git commit -m "feat: start CommerceFlow Blazor dashboard and products CRUD"
```

Kolejne commity rób po każdej istotnej zmianie. Nie odkładaj ich do końca projektu.

## Ważne
Kod nie był kompilowany w środowisku przygotowania plików (brak SDK .NET). W razie ewentualnego komunikatu kompilatora prześlij treść błędu.
