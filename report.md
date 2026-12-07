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

| Stage | Content                                                              | Planned        | Status |
|-------|----------------------------------------------------------------------|----------------|--------|
| 1     | Task clarification, repository, solution skeleton, report            | 07 Dec         | done   |
| 2     | Domain layer: entities, value objects, predicates + tests            | 07 Dec         |        |
| 3     | Data access layer: CSV/JSON sources, DAO, DAO factory, cache + tests | 08 Dec         |        |
| 4     | Service layer: search, sorting, validation, DTOs + tests             | 09 Dec         |        |
| 5     | Controller layer: request parsing, commands + tests                  | 10 Dec         |        |
| 6     | Presentation layer: console view, table rendering + tests            | 11 Dec         |        |
| 7     | Integration: Program, Startup, configuration + integration tests     | 12 Dec         |        |
| 8     | Polishing, README, final review, presentation script                 | 13 – 19 Dec    |        |
| 9     | Final commit (7+ days before the deadline)                           | by 20 Dec      |        |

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
