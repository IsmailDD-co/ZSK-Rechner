# ZSK-Rechner

Webanwendung, die Geldbeträge in Tiere umrechnet und umgekehrt (ZSK: Ziege, Schaf, Kuh).
Übungsprojekt aus meiner Umschulung zum Fachinformatiker für Anwendungsentwicklung, um MVC, Formulare und Datenbankzugriff mit ASP.NET Core zu lernen.

## Funktionen

- Euro in Tiere und Tiere in Euro umrechnen
- Tiere und ihre Werte verwalten
- Die vier Standardtiere sind durch einen Passkey vor Änderungen geschützt

## Technik

- C#, ASP.NET Core MVC, .NET 8
- Entity Framework Core mit SQL Server (LocalDB)
- Razor Views, Bootstrap 5

## Starten

Voraussetzung: .NET 8 SDK, SQL Server LocalDB und das Werkzeug `dotnet-ef`.

```bash
dotnet user-secrets set "TierPasskey" "<eigener Passkey>"
dotnet ef database update
dotnet run
```

Ohne gesetzten Passkey bleiben die Standardtiere gesperrt, alles andere funktioniert normal.
