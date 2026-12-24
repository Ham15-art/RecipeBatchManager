# Recipe & Batch Manager

[![CI](https://github.com/Ham15-art/RecipeBatchManager/actions/workflows/ci.yml/badge.svg)](https://github.com/Ham15-art/RecipeBatchManager/actions/workflows/ci.yml)

A WPF desktop application for managing recipes and batches of a simulated
mixing station, in the style of ISA-88 batch control. Built as a portfolio
project for the Microsoft desktop/HMI stack used by machine builders.

## Tech stack

- C# / .NET 10 (LTS)
- WPF / XAML with MVVM *(in progress)*
- SQL Server *(planned)*
- xUnit unit tests
- GitHub Actions CI

## Status

| Milestone | Content | Status |
|---|---|---|
| 1 | Solution structure, first domain class, unit tests, CI | ✅ done |
| 2 | Domain model and business rules with tests | planned |
| 3 | SQL Server database | planned |
| 4 | Recipe screens (WPF, MVVM) | planned |
| 5 | Machine simulator and batch execution | planned |
| 6 | Batch history and reports | planned |

## Project structure

```
src/
  RecipeBatchManager.Core/        domain and business rules (no UI, no database)
  RecipeBatchManager.Wpf/         WPF application
tests/
  RecipeBatchManager.Core.Tests/  unit tests for Core
```

## Build and test

Requires the .NET 10 SDK on Windows.

```
dotnet build
dotnet test
```

## License

MIT