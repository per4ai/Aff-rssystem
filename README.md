# Affärssystem

En stationär affärsapplikation i C# och .NET 8 för lagerhantering, kassaflöde och kvittohantering.

## Dokumentation

Öppna den visuella projektpresentationen i **[docs/index.html](docs/index.html)**.

## Funktioner

- Hantera och söka produkter i lager
- Lägg till, ta bort och fylla på produkter
- Bearbeta köp och återbäringar i kassan
- Visa, skriva ut och exportera kvitton som PDF
- Spara lagerdata i CSV

## Teknisk översikt

- **Plattform:** .NET 8 Windows Forms
- **Språk:** C#
- **Datalager:** CSV-filer
- **PDF:** QuestPDF
- **Huvudmodeller:** `Product`, `Category`, `Movie`, `Book` och `VideoGame`

## Köra projektet

Öppna `Affärssystem.sln` i Visual Studio på Windows och kör projektet. Programmet förutsätter att målplattformen stöder Windows Forms.