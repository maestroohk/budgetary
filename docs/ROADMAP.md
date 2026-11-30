# Budgetary — Study Roadmap

Tick a box (`[x]`) when the lesson is done **and** you can retype it from memory.
Commit after every lesson. The next unticked box is where you start.

Visual version: https://claude.ai/artifact/7UGo5t25bj7jhKF7QdtM95

## Phase 0 — Setup and tooling
- [ ] 0.1 Install the .NET 10 SDK, an editor and Git
- [ ] 0.2 The dotnet CLI: new, build, run, sln, add reference
- [ ] 0.3 Git basics: init, commit, push, pull
- [ ] Drill: create a solution with a console project from the terminal without notes

## Phase 1 — C# foundations (`src/Budgetary.Cli`)
- [ ] 1.1 Hello Budgetary: Program.cs, Console, string interpolation
- [ ] 1.2 Types and money: int, decimal vs double, bool, var, const, DateOnly
- [ ] 1.3 Control flow: if, switch expressions, loops, a menu loop
- [ ] 1.4 Methods: parameters, return values, static, expression bodies
- [ ] 1.5 Collections: arrays, List<T>, Dictionary<K,V>
- [ ] 1.6 Parsing and errors: TryParse, exceptions, nullable reference types
- [ ] Drill: rebuild the console menu that adds expenses and prints a balance

## Phase 2 — Object-oriented modelling (`src/Budgetary.Domain`)
- [ ] 2.1 Classes, constructors, properties, encapsulation: Account
- [ ] 2.2 Records, immutability and enums: Transaction, TransactionType
- [ ] 2.3 Value objects: a Money type with currency, equality and operators
- [ ] 2.4 Interfaces and polymorphism: ITransactionRepository
- [ ] 2.5 Class libraries, namespaces, access modifiers: extract Domain
- [ ] 2.6 SOLID in practice and the Result pattern
- [ ] Drill: write Money and Account from memory, including the currency-mixing rule

## Phase 3 — Testing (`tests/Budgetary.Domain.Tests`)
- [ ] 3.1 xUnit: Fact, Theory, Arrange-Act-Assert
- [ ] 3.2 Testing Money and Account, including rounding edge cases
- [ ] 3.3 Fakes and mocks with NSubstitute
- [ ] 3.4 Test-driven development: monthly category budgets
- [ ] Drill: test-drive "an account cannot go below its overdraft limit"

## Phase 4 — LINQ, generics and functional C#
- [ ] 4.1 Lambdas, Func, Action and delegates
- [ ] 4.2 LINQ: Where, Select, GroupBy, Sum, OrderBy for spending reports
- [ ] 4.3 Generics: generic methods, classes and constraints
- [ ] 4.4 Extension methods and advanced pattern matching
- [ ] 4.5 Events: raise BudgetExceeded
- [ ] Drill: "spending by category this month" in one LINQ query

## Phase 5 — Files, JSON and async
- [ ] 5.1 File I/O, paths, using and IDisposable
- [ ] 5.2 Import a bank CSV statement, with CultureInfo and bad rows
- [ ] 5.3 System.Text.Json: save and load your data
- [ ] 5.4 async/await, Task, CancellationToken, IAsyncEnumerable
- [ ] Drill: an async CSV importer that skips and reports invalid rows

## Phase 6 — App structure: DI, configuration, logging (`src/Budgetary.Application`)
- [ ] 6.1 The Generic Host and dependency injection lifetimes
- [ ] 6.2 Configuration, appsettings.json, the options pattern, user secrets
- [ ] 6.3 ILogger and structured logging
- [ ] 6.4 Use cases as application services
- [ ] Drill: wire a new use case into DI and log its result

## Phase 7 — Databases with EF Core (`src/Budgetary.Infrastructure`)
- [ ] 7.1 DbContext, entities and SQLite
- [ ] 7.2 Migrations, relationships, value conversions for Money
- [ ] 7.3 Efficient queries: tracking, Include, projections, paging
- [ ] 7.4 Database transactions and optimistic concurrency
- [ ] 7.5 Integration tests against a real database
- [ ] Drill: a new entity, its migration and a paged query from scratch

## Phase 8 — Web API with ASP.NET Core (`src/Budgetary.Api`)
- [ ] 8.1 Minimal APIs: routes, endpoints, request and response DTOs
- [ ] 8.2 Validation, ProblemDetails and error-handling middleware
- [ ] 8.3 OpenAPI and .http request files
- [ ] 8.4 Authentication with JWT and authorization policies
- [ ] 8.5 API integration tests with WebApplicationFactory
- [ ] Drill: CRUD endpoint group for categories with validation and a test

## Phase 9 — Fintech-grade backend
- [ ] 9.1 Double-entry ledger: every journal entry balances
- [ ] 9.2 Idempotency keys for transfers
- [ ] 9.3 Multi-currency and rounding: MidpointRounding.ToEven
- [ ] 9.4 Audit trail and immutable history
- [ ] 9.5 Background services: recurring payments and the outbox pattern
- [ ] 9.6 Resilient HTTP: HttpClientFactory, retries, an FX rate API
- [ ] Drill: an idempotent transfer with balanced ledger entries in one transaction

## Phase 10 — User interfaces (`src/Budgetary.Web`)
- [ ] 10.1 Blazor components, parameters and binding
- [ ] 10.2 Forms, validation and calling the API
- [ ] 10.3 A dashboard with charts and state
- [ ] 10.4 Optional: a desktop app with Avalonia on the same core
- [ ] Drill: a filterable transactions page, end to end

## Phase 11 — Libraries, engines and performance (`src/Budgetary.Money`)
- [ ] 11.1 Package Budgetary.Money as a NuGet library with XML docs and versioning
- [ ] 11.2 A categorisation rules engine using the strategy pattern
- [ ] 11.3 Performance: Span<T>, allocations, BenchmarkDotNet
- [ ] 11.4 Concurrency: Parallel, Channels, locks and thread safety
- [ ] Drill: add a rule type to the engine, with a benchmark and a test

## Phase 12 — Ship it
- [ ] 12.1 Containerise the API with Docker
- [ ] 12.2 GitHub Actions: build and test on every push
- [ ] 12.3 Health checks and OpenTelemetry
- [ ] 12.4 Capstone: build savings goals end to end, without AI
