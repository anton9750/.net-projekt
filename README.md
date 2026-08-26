# .NET Starter

Et lille, rent .NET-projekt til at komme i gang i VS Code.

## Forudsætninger

- [.NET 8 SDK](https://dotnet.microsoft.com/download) skal være installeret
- VS Code med extensionen **C# Dev Kit** (foreslås automatisk, se `.vscode/extensions.json`)

## Kom i gang

1. **Åbn mappen i VS Code**
2. **Genskab afhængigheder** (VS Code gør det ofte selv, ellers i terminalen):
   ```bash
   dotnet restore
   ```
3. **Kør programmet**:
   - Tryk **F5** for at bygge og starte `DotnetStarter` med debugger, eller
   - Kør i terminalen:
     ```bash
     dotnet run --project src/DotnetStarter
     ```

## Kør tests

```bash
dotnet test
```

## Projektstruktur

```
dotnet-starter/
├── DotnetStarter.sln
├── src/DotnetStarter/
│   ├── DotnetStarter.csproj
│   ├── Program.cs        # Programmets indgang
│   └── Calculator.cs     # Eksempel på egen kode/funktioner
├── tests/DotnetStarter.Tests/
│   ├── DotnetStarter.Tests.csproj
│   └── CalculatorTests.cs
├── .gitignore
└── .vscode/               # Klar til brug i VS Code (F5 virker med det samme)
```

Tilføj bare din egen kode i `src/DotnetStarter/`, og skriv tests i `tests/DotnetStarter.Tests/`.
