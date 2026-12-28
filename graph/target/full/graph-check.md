> target_commit: 3c9d1ffdbbd5fbad8befb2660aab26424b023ec6 tree.src: 15f2912d3498fc20ce6fcbce56f6d8b34a920f30

# Graph gate: target

- 87 nodes, 123 edges
- Edges added by harness enrichers: 59

## Required types (profile graph.require)

- node `endpoint`: 10
- node `table`: 1
- edge `routes`: 5
- edge `reads_from`: 5

## Data paths (slice specs data_paths)

- `adopt-book-reads` **endpoint=GET /api/books**: `GET /api/books` →routes `BooksFunctions.ListBooks` →calls `BookQueries.ListAsync` →reads_from `Book` — reaches 1 data node(s): Book
- `adopt-book-reads` **endpoint=GET /api/books/{id}**: `GET /api/books/{id}` →routes `BooksFunctions.GetBook` →calls `BookQueries.FindAsync` →reads_from `Book` — reaches 1 data node(s): Book
- `adopt-book-writes` **endpoint=POST /api/books**: `POST /api/books` →routes `BooksCreateFunctions.CreateBook` →calls `BookMutations.CreateAsync` →writes_to `Book` — reaches 1 data node(s): Book
- `adopt-book-writes` **endpoint=PUT /api/books/{id}**: `PUT /api/books/{id}` →routes `BooksEditDeleteFunctions.EditBook` →calls `BookMutations.UpdateAsync` →reads_from `Book` — reaches 1 data node(s): Book
- `adopt-book-writes` **endpoint=DELETE /api/books/{id}**: `DELETE /api/books/{id}` →routes `BooksEditDeleteFunctions.DeleteBook` →calls `BookMutations.DeleteAsync` →reads_from `Book` — reaches 1 data node(s): Book

## Entry points owned by a slice (ADR-0026)

- 5 owned, 5 not owned
  - endpoint=CreateBook (POST /books) (src/BookCatalog.Functions/BooksCreateFunctions.cs) is owned by no slice: reach it from a slice's data_paths.target or list it in its entry_points.target, or remove it
  - endpoint=DeleteBook (DELETE /books/{id}) (src/BookCatalog.Functions/BooksEditDeleteFunctions.cs) is owned by no slice: reach it from a slice's data_paths.target or list it in its entry_points.target, or remove it
  - endpoint=EditBook (PUT /books/{id}) (src/BookCatalog.Functions/BooksEditDeleteFunctions.cs) is owned by no slice: reach it from a slice's data_paths.target or list it in its entry_points.target, or remove it
  - endpoint=GetBook (GET /books/{id}) (src/BookCatalog.Functions/BooksFunctions.cs) is owned by no slice: reach it from a slice's data_paths.target or list it in its entry_points.target, or remove it
  - endpoint=ListBooks (GET /books) (src/BookCatalog.Functions/BooksFunctions.cs) is owned by no slice: reach it from a slice's data_paths.target or list it in its entry_points.target, or remove it

## Entry points reaching data (for review)

- 5 of 10 pages/endpoints
  - no path: endpoint `ListBooks (GET /books)`
  - no path: endpoint `GetBook (GET /books/{id})`
  - no path: endpoint `CreateBook (POST /books)`
  - no path: endpoint `EditBook (PUT /books/{id})`
  - no path: endpoint `DeleteBook (DELETE /books/{id})`

## Gate

- PASS (ownership not enforced here: 5 unowned entry point(s) are warnings; acceptance runs with --enforce-ownership and fails on them)

AFS-RESULT gate=graph side=target verdict=pass failures=0 entry_points=10 reaching_data=5 enriched_edges=59

# Graph check: BookCatalog.Functions

- Commit: `3c9d1ffdbbd5fbad8befb2660aab26424b023ec6` · analyzed 2026-12-28T05:30:00Z
- Languages: csharp · frameworks: Azure Functions, Entity Framework Core
- 87 nodes, 123 edges, 4 layers

## Required node types

| Type | Count | Needed for |
|---|---|---|
| `endpoint` | 10 | entry points for slices (HTTP) |
| `screen` | **0** | UI screens (ledger kind: ui) |
| `page` | **0** | UI pages (alternative to screen) |
| `table` | 1 | data capabilities and data-migration slices |
| `service` | **0** | service boundaries |
| `domain` | 1 | bounded contexts |
| `flow` | 5 | business flows → slice anchors |
| `step` | 18 | flow steps → capabilities |

## Required edge types

| Type | Count | Needed for |
|---|---|---|
| `calls` | 34 | dependency resolution |
| `reads_from` | 5 | data access (read) |
| `writes_to` | 4 | data access (write) |
| `routes` | 5 | UI/HTTP routing |
| `tested_by` | **0** | legacy test inventory |
| `contains_flow` | 5 | domain → flow |
| `flow_step` | 18 | flow → step |

## All node types

`method` 29, `step` 18, `class` 11, `endpoint` 10, `file` 8, `flow` 5, `config` 4, `table` 1, `domain` 1

## All edge types

`calls` 34, `contains` 32, `flow_step` 18, `imports` 10, `depends_on` 6, `reads_from` 5, `routes` 5, `contains_flow` 5, `writes_to` 4, `configures` 3, `related` 1
