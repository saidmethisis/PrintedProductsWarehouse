| `show`   | `show BK-0005` or `show id=BK-0005`                   |# Printed Products Warehouse

Console application for searching the inventory of a warehouse of printed products —
books, magazines and newspapers. EPAM University C# course project.

**Developer:** Saidjon Alimov · abdulsayidjon_alimov@student.itpu.uz

## Requirements

- .NET SDK 10.0
- No third-party libraries in the application; tests use NUnit.

## Run

```bash
dotnet run --project src/PrintedProductsWarehouse.Main              # CSV data (Resources/app.properties)
dotnet run --project src/PrintedProductsWarehouse.Main -- app-json  # JSON data (Resources/app-json.properties)
dotnet test                                                         # all unit and integration tests
```

## Commands

| Command  | Example                                              | What it does                               |
|----------|------------------------------------------------------|--------------------------------------------|
| `help`   | `help`                                               | List the commands                          |
| `list`   | `list type=book sort=price order=desc`               | All products in the selected order         |
| `find`   | `find category=science price=10;30 instock=yes`      | Search by any combination of filters       |
| `show`   | `show BK-0005`                                       | Full details of one product                |
| `stats`  | `stats`                                              | Totals: titles, units, value, low stock    |
| `reload` | `reload`                                             | Read the data files again                  |
| `exit`   | `exit`                                               | Close the application                      |

**Filters for `find`:** `id`, `title`, `author`, `publisher` (text, case-insensitive substring;
`id` is exact), `type` (book, magazine, newspaper), `category`, `price`, `qty`, `year`, `instock` (`yes` = in stock, `no` = out of stock).

**Ranges:** `price=10;50` (between), `price=10;` (from 10), `price=;50` (up to 50), `year=2020` (exact).

**Sorting:** `sort=id|title|type|category|publisher|year|price|qty`, `order=asc|desc`.

Values with spaces go in quotes: `find title="war and peace"`.

## Architecture

Layered architecture; each layer is a separate project that references only the project of the
layer directly below it and calls it only through interfaces obtained from factories
(`IDaoFactory`, `IServiceFactory`, `IControllerFactory`, `IViewFactory`). Only `Main` knows the
concrete classes of every layer.

Data that travels upwards is passed as immutable objects: the service returns DTOs
(`ProductDto`, `InventorySummaryDto`), the controller wraps them in a `Response`, and the view only
reads them. Domain entities never leave the service layer. The search request uses the domain
value types `ProductType`, `ProductCategory` and `Range<T>` as its vocabulary, so the controller
reads these enums and ranges but never touches entities, DAOs or data files.

```
PrintedProductsWarehouse.Main        Program, Startup (composition root), configuration
  └─ PrintedProductsWarehouse.View         ConsoleView, ResponseRenderer, TextTable, IConsole
       └─ PrintedProductsWarehouse.Controller   Controller, CommandProvider, commands, Request/Response
            └─ PrintedProductsWarehouse.Service      ProductService, validation, sorting, DTOs
                 └─ PrintedProductsWarehouse.DAL          CsvSource, JsonSource, ProductDao, CachingProductDao, DaoFactory
                      └─ PrintedProductsWarehouse.Domain       PrintedProduct, Book, Magazine, Newspaper, Range, predicates
```

Patterns used: DAO, abstract factory + singleton-style default instances, command,
specification (predicates), decorator (caching DAO, logging service), template method (record
parsers, service commands, file sources), DTO, front controller, dependency injection.

### Dependency injection and configuration

`Startup` registers every component in a small hand-written `DependencyContainer`
(`Main/DependencyInjection`): singletons and transients, created on first use, with clear errors
for missing registrations and dependency cycles. The configuration file decides which
implementations are registered, so the behaviour changes without changing code:

| Setting              | Effect                                                              |
|----------------------|---------------------------------------------------------------------|
| `source.format`      | `csv` → `CsvSource`, `json` → `JsonSource`                          |
| `cache.enabled`      | wraps each DAO in `CachingProductDao`                                |
| `log.enabled`        | wraps the service in `LoggingProductService`                        |
| `log.file`           | where the operation log is written (`logs/operations.log`)           |
| `stock.lowThreshold` | quantity at or below which `stats` reports low stock                |

### Operation log

With `log.enabled=true` every service call is appended to `logs/operations.log` next to the
application, for example:

```
2026-12-07 16:29:32 | Search(category=Science, price=10;30; sort=Id Ascending) | OK, 2 result(s) | 17 ms
2026-12-07 16:29:32 | Search(price=-5;; sort=Id Ascending) | FAILED, ValidationException: Price cannot be negative. | 0 ms
```

The log is a decorator around `IProductService`, so the service itself contains no logging code.

### Data files

`src/PrintedProductsWarehouse.Main/Data/` contains the inventory in two formats.
CSV files use `;` as separator, the first line is a header, blank lines and lines starting
with `#` are ignored. Malformed lines are reported with the file name and line number.

| File             | Columns                                                                  |
|------------------|--------------------------------------------------------------------------|
| `books.csv`      | Id;Title;Category;Publisher;Price;Quantity;Year;Author;Isbn;Pages;Cover  |
| `magazines.csv`  | Id;Title;Category;Publisher;Price;Quantity;Year;Issue;Periodicity        |
| `newspapers.csv` | Id;Title;Category;Publisher;Price;Quantity;IssueDate;Periodicity;Language |

## Tests

`tests/PrintedProductsWarehouse.Tests` — NUnit tests for every layer: entities and predicates,
CSV/JSON parsing and error handling, DAO caching, service search/sort/validation, request
parsing and every command, console view rendering, configuration and end-to-end sessions over
the shipped data files. In-memory sources and fakes keep unit tests independent of files.
