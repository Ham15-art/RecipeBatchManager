# Recipe & Batch Manager

[![CI](https://github.com/Ham15-art/RecipeBatchManager/actions/workflows/ci.yml/badge.svg)](https://github.com/Ham15-art/RecipeBatchManager/actions/workflows/ci.yml)

A WPF desktop application for managing recipes and batches of a simulated
mixing station, in the style of ISA-88 batch control. Built as a portfolio
project for the Microsoft desktop/HMI stack used by machine builders.

![Recipe screen](docs/screenshots/recipes.png)

## Features

- Recipes with **versioning**: Draft → Released → Obsolete
- Exactly one released version per recipe; releasing a new version retires the old one automatically
- Batch lifecycle as a **state machine**: Created → Running → Completed / Aborted
- Business rules enforced in a tested domain model, shown on screen as **interlocks** (buttons enabled only when an action is allowed)
- Recipes and versions are stored in **SQL Server** and survive a restart; duplicate product codes are rejected

## Getting started

Requirements: Windows, .NET 10 SDK, SQL Server LocalDB (installed with Visual Studio).

1. Clone the repository and open `RecipeBatchManager.slnx` in Visual Studio.
2. Set `RecipeBatchManager.Wpf` as the startup project and press F5.
3. On first start, the app creates its database `RecipeBatchManager` on LocalDB
   from the EF Core migrations and adds two demo recipes.

## Tech stack

- C# / .NET 10 (LTS)
- WPF / XAML with **MVVM** (data binding, commands, no logic in code-behind)
- **SQL Server LocalDB** with **Entity Framework Core 10** (code-first, migrations)
- Repository pattern with dependency injection
- **xUnit**: unit tests (domain, view models) and integration tests (SQL Server)
- GitHub Actions CI

## Architecture

```
Wpf  ─────────►  Core  ◄─────────  Infrastructure
(views,          (domain model,    (EF Core, SQL Server,
 view models)     rules, interfaces) repositories)
```

- **Core** has no dependencies: all business rules live here and are unit-tested.
- **Wpf** binds views to view models; view models talk to Core and to the repository interface only.
- **Infrastructure** implements the repository with EF Core and SQL Server. The UI never knows which storage is used: the switch from in-memory to SQL Server changed only the composition root in `App.xaml.cs`.

## Testing

| Project | Kind | What it checks |
|---|---|---|
| `Core.Tests` | Unit tests | Domain rules: limits, version lifecycle, batch states |
| `Wpf.Tests` | Unit tests | View model behavior, with an in-memory repository |
| `Infrastructure.Tests` | Integration tests | EF Core mapping, migrations and repository against a real SQL Server test database |

Run all tests with `dotnet test`. CI runs them on every push on a Windows runner.

## Project structure

```
src/
  RecipeBatchManager.Core/                  domain model and rules (no UI, no database)
  RecipeBatchManager.Infrastructure/        EF Core DbContext, migrations, repositories
  RecipeBatchManager.Wpf/                   WPF application (views, view models)
tests/
  RecipeBatchManager.Core.Tests/            unit tests for the domain
  RecipeBatchManager.Wpf.Tests/             unit tests for the view models
  RecipeBatchManager.Infrastructure.Tests/  integration tests against SQL Server
docs/
  screenshots/
```

## Status

| Milestone | Content | Status |
|---|---|---|
| 1 | Solution structure, first domain class, unit tests, CI | ✅ done |
| 2 | Domain model: recipes, versions, batches, with tests | ✅ done |
| 3 | Recipe screen with MVVM (in-memory storage) | ✅ done |
| 4 | SQL Server persistence with EF Core | ✅ done |
| 5 | Machine simulator and batch execution screen | planned |
| 6 | Batch history and reports | planned |

## License

MIT