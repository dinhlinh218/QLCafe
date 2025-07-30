# MyWinFormsApp (.NET 8 WinForms)

Minimal starter for a Windows Forms app on .NET 8.

## Open & Run
1. Install **Visual Studio 2022 (17.8+)** with .NET 8 workload or **.NET SDK 8.x**.
2. Open `MyWinFormsApp.csproj`.
3. Press **F5**.

## Optional EF Core
Uncomment EF packages in `.csproj`, then:
```
dotnet restore
dotnet ef migrations add InitialCreate
dotnet ef database update
```
