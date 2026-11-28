# 🐸 Walter Budget 3 — Blazor

![Walter Budget — Your Money Your Future](WalterBudget3/wwwroot/walter-budget-logo.jpg)

A **C# / .NET 10 Blazor Interactive Server** recreation of [Walter Budget](https://github.com/1x4x/walter-budget), with its original glossy **Black Emerald** dark-mode layout and **JSON files as the database**.

## 🖥️ Dashboard preview

![Walter Budget dashboard and payment history](docs/dashboard-preview.svg)

*Illustrated visual reference copied from the original application, not a live browser screenshot.*

## ✨ Features

- **Four budgets** initially, with the ability to create and delete up to **100 budgets**.
- **Nine rows** initially per budget, with the ability to add and remove rows up to **20 items**.
- Rename budgets and edit descriptions and monetary amounts in **C# Blazor** components.
- Green income, red costs, and Swedish krona (kr) totals.
- **Paid** checkboxes for each cost, with a rounded **R** button to reset all checks.
- Calculated **Total costs**, **Total paid**, and **Total sum** on every budget card.
- Immediate JSON saving after edits; the original floating round **+** save button is retained.
- Previous month archived with paid history and exact amounts; new month resets paid checkmarks.
- Read-only historic budget cards with the same layout, selectable by month.
- Original emerald gradients, light green typography, green glow and grid dimensions.
- Original frog/treasure logo used as favicon.

## 🚀 Run

Install the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0).

```bash
cd WalterBudget3
dotnet restore
dotnet run
```

Open the local URL printed in the terminal. SQL Server, MySQL, and EF Core are **not required**.

## 🗂️ Project structure

```text
WalterBudget.Blazor.csproj
Program.cs
Models/Budget.cs                 # Budget, item and ledger entities
Services/BudgetStore.cs         # JSON persistence and month rollover
Components/
  App.razor                     # HTML document
  Routes.razor
  BudgetCard.razor              # C# interactive budget cards
  Pages/Home.razor              # Main dashboard and payment history
wwwroot/
  app.css                       # Exact original Black Emerald CSS
  walter-budget-logo.jpg        # Original logo/fav icon
docs/dashboard-preview.svg      # Original illustrated visual preview
Data/payment-ledger.json        # Generated on first run, ignored by Git
```

## 💾 JSON and migration

All budgets, payments and historical snapshots are stored in **Data/payment-ledger.json**, automatically created on the first run. To retain the original app's payment history, copy the old **Data/payment-ledger.json** into this application's **Data/** folder *before* starting. Alternatively, copy the old **Data/budgets.json** to import budgets without history. Back up your Data folder.

## 🔒 Security

This is a **single-user** app without login or user isolation. Avoid hosting it on the public internet until authentication and access controls are added.

## 🧪 Build

The GitHub Actions workflow runs a .NET 10 release build on pushes to `main`. The screenshot in this README is an illustrated preview, not a verified live capture.
