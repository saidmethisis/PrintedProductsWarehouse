# Printed Products Warehouse — Progress Report

**Developer:** Saidjon Alimov (abdulsayidjon_alimov@student.itpu.uz)
**Course:** EPAM University, C# Course Project
**Subject area:** Printed Products Warehouse
**Project window:** 28 Sep 2026 – 27 Dec 2026

## 1. Task

Printed Products Warehouse is a console application for searching the stock of a warehouse
that stores printed products: books, magazines and newspapers. The inventory is read from
pre-formatted data files. The user types commands and parameters, and the application prints
the matching products with their details (ID, title, category, publisher, year, price,
quantity and type-specific fields).

### User stories

| # | As a user I want to…                                              | Command          |
|---|-------------------------------------------------------------------|------------------|
| 1 | quickly find products by any combination of parameters            | `find`           |
| 2 | see product details such as price and quantity                    | `show`, `find`   |
| 3 | browse all products in the inventory sorted in the selected order | `list`           |
| 4 | get a short overview of the stock (units, value, low stock)       | `stats`          |
| 5 | reload the data after the files were changed                      | `reload`         |
| 6 | see the list of available commands at any time                    | `help`           |
| 7 | leave the application                                             | `exit`           |

## 2. Work plan

| Stage | Content                                                              | Planned        | Status          |
|-------|----------------------------------------------------------------------|----------------|-----------------|
| 1     | Task clarification, repository, solution skeleton, report            | 07 Dec         | done (07 Dec)   |
| 2     | Domain layer: entities, value objects, predicates + tests            | 07 Dec         | done (07 Dec)   |
| 3     | Data access layer: CSV/JSON sources, DAO, DAO factory, cache + tests | 08 Dec         | done (07 Dec)   |
| 4     | Service layer: search, sorting, validation, DTOs + tests             | 09 Dec         | done (07 Dec)   |
| 5     | Controller layer: request parsing, commands + tests                  | 10 Dec         | done (07 Dec)   |
| 6     | Presentation layer: console view, table rendering + tests            | 11 Dec         | done (07 Dec)   |
| 7     | Integration: Program, Startup, configuration + integration tests     | 12 Dec         | done (07 Dec)   |
| 8     | Polishing, README, final review, presentation script                 | 13 – 19 Dec    | in progress     |
| 9     | Final commit (7+ days before the deadline)                           | by 20 Dec      |                 |

## 3. Architecture

Layered architecture; every layer is a separate project and only talks to the layer
directly below it through interfaces.

```
Main (Program, Startup, configuration)
  └─ View        ConsoleView ──► IController
       └─ Controller   Controller ──► CommandProvider ──► ICommand ──► IProductService
            └─ Service      ProductService ──► IDaoFactory ──► IProductDao<T>
                 └─ DAL          ProductDao<T> ──► ISource<T> (CSV / JSON), caching decorator
                      └─ Domain       PrintedProduct, Book, Magazine, Newspaper, Range<T>, predicates
```

## 4. Progress log

### 07 Dec 2026
- Requirements analysed, work plan written.
- Git repository and solution skeleton created.
- **Domain:** abstract `PrintedProduct` with `Book`, `Magazine`, `Newspaper`; validation in
  constructors; `Range<T>`; predicates (specification pattern) with `And`/`Or`/`Not`.
- **DAL:** `ISource<T>` with two interchangeable implementations — `CsvSource<T>` (lazy,
  line-by-line, errors with file and line number) and `JsonSource<T>`; `ProductDao<T>` checks
  for duplicate IDs; `CachingProductDao<T>` decorator with invalidation; `DaoFactory`.
- **Service:** `ProductService` searches by any combination of criteria, sorts by any field,
  validates business rules (`ValidationException`), wraps data errors (`ServiceException`),
  returns DTOs; works with every registered product type without changes (open/closed).
- **Controller:** quote-aware input tokenizer, `key=value` arguments, ranges (`10;50`, `10;`,
  `;50`), command pattern (`help`, `list`, `find`, `show`, `stats`, `reload`, `exit`), common
  error handling in a base command, front controller that never throws.
- **View:** `ConsoleView` with start screen (name, version, date, developer), table and detail
  rendering, coloured output through the `IConsole` abstraction.
- **Main:** configuration in a properties file (CSV or JSON data, cache, low-stock threshold),
  `Startup` as composition root.
- **Tests:** NUnit tests for every layer plus end-to-end sessions over the shipped data.
- **CI:** GitHub Actions builds and tests every push.

### 07 Dec 2026 — review
- Independent code review against the evaluation criteria (coupling, duplication, naming,
  exception handling, tests).
- Fixed: enum values such as `category=science,education` were silently combined into a
  wrong value; all text parsing now goes through one `InvariantParser`.
- Fixed: `instock=no` was ignored; it now finds out-of-stock products.
- JSON records with missing properties are rejected, as in CSV.
- Removed duplicated code: base classes for text/range predicates, composite predicates,
  file sources and DAOs; shared "no parameters" check for commands.
- A service test no longer computes its expected values with production code.
- CI now also runs on Windows and plays a scripted session of 30+ commands against the real
  application for both CSV and JSON data.

### 07 Dec 2026 — bonus features
- `LoggingProductService`: decorator that records every service call (arguments, result,
  duration, failures) through `IOperationLog`; `FileOperationLog` writes it to a file and
  switches itself off with a warning if the file cannot be written.
- `DependencyContainer`: hand-written DI container (singleton, transient, instance;
  missing-registration and cycle detection). `Startup` now builds every layer through it.
- New settings `log.enabled` and `log.file`.

### Implemented ideas from "Ideas Worth Implementing"
| Idea                                                   | Where                                            |
|--------------------------------------------------------|--------------------------------------------------|
| Interchangeable data formats (CSV, JSON)               | `DAL/Sources`, `source.format` setting           |
| In-memory cache with refresh strategy                  | `CachingProductDao`, `reload` command            |
| DTOs for the UI with mapping methods                   | `Service/Dto`, `ProductMapper`                   |
| Decorator for extra logic                              | `CachingProductDao` wraps any `IProductDao`      |
| One class per command, dictionary from name to command | `Controller/Commands`, `CommandProvider`         |
| Configuration file choosing implementations            | `Resources/*.properties`, `Startup`              |
| Decorator for a cross-cutting concern (logging)        | `Service/Logging/LoggingProductService`           |
| Custom DI container instantiating the components       | `Main/DependencyInjection/DependencyContainer`     |

### Problems and solutions
- Windows Smart App Control blocks running freshly built unsigned DLLs on the development
  machine. Tests are additionally run in GitHub Actions on every push.
