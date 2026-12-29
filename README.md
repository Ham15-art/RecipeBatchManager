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

## Tech stack

- C# / .NET 10 (LTS)
- WPF / XAML with **MVVM** (data binding, commands, no logic in code-behind)
- Repository pattern with dependency injection
- xUnit unit tests (domain and view models)
- GitHub Actions CI
- SQL Server *(planned)*

## Architecture

```
Wpf  ─────────►  Core  ◄─────────  Infrastructure
(views,          (domain model,    (repository
 view models)     rules, interfaces) implementations)
```

- **Core** has no dependencies: all business rules live here and are unit-tested.
- **Wpf** binds views to view models; view models talk to Core and to the repository interface.
- **Infrastructure** implements the repository. The storage can change (in-memory now, SQL Server next) without touching the UI.

## Status

| Milestone | Content | Status |
|---|---|---|
| 1 | Solution structure, first domain class, unit tests, CI | ✅ done |
| 2 | Domain model: recipes, versions, batches, with tests | ✅ done |
| 3 | Recipe screen with MVVM (in-memory storage) | ✅ done |
| 4 | SQL Server database behind the repository interface | planned |
| 5 | Machine simulator and batch execution screen | planned |
| 6 | Batch history and reports | planned |

## Project structure

```
src/
  RecipeBatchManager.Core/            domain model and rules (no UI, no database)
  RecipeBatchManager.Infrastructure/  repository implementations
  RecipeBatchManager.Wpf/             WPF application (views, view models)
tests/
  RecipeBatchManager.Core.Tests/      unit tests for the domain
  RecipeBatchManager.Wpf.Tests/       unit tests for the view models
docs/
  screenshots/
```

## Build and test

Requires the .NET 10 SDK on Windows.

```
dotnet build
dotnet test
```

## License

MIT