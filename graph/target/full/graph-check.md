> target_commit: 85e150a9dfcea67282a430137d5cd642981486fb tree.src: 15f2912d3498fc20ce6fcbce56f6d8b34a920f30

# Graph gate: target

- 99 nodes, 148 edges
- Edges added by harness enrichers: 64

## Required types (profile graph.require)

- node `endpoint`: 5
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

- 5 owned, 0 not owned

## Entry points reaching data (for review)

- 5 of 5 pages/endpoints

## Gate

- PASS

AFS-RESULT gate=graph side=target verdict=pass failures=0 entry_points=5 reaching_data=5 enriched_edges=64

# Graph check: BookCatalog.Functions

- Commit: `85e150a9dfcea67282a430137d5cd642981486fb` · analyzed 2026-12-28T06:21:14.532Z
- Languages: csharp · frameworks: Azure Functions, ASP.NET Core, Entity Framework Core
- 99 nodes, 148 edges, 4 layers

## Required node types

| Type | Count | Needed for |
|---|---|---|
| `endpoint` | 5 | entry points for slices (HTTP) |
| `screen` | **0** | UI screens (ledger kind: ui) |
| `page` | **0** | UI pages (alternative to screen) |
| `table` | 1 | data capabilities and data-migration slices |
| `service` | **0** | service boundaries |
| `domain` | 3 | bounded contexts |
| `flow` | 6 | business flows → slice anchors |
| `step` | 20 | flow steps → capabilities |

## Required edge types

| Type | Count | Needed for |
|---|---|---|
| `calls` | 44 | dependency resolution |
| `reads_from` | 5 | data access (read) |
| `writes_to` | 4 | data access (write) |
| `routes` | 5 | UI/HTTP routing |
| `tested_by` | **0** | legacy test inventory |
| `contains_flow` | 6 | domain → flow |
| `flow_step` | 20 | flow → step |

## All node types

`method` 29, `step` 20, `function` 13, `class` 11, `file` 8, `flow` 6, `endpoint` 5, `config` 3, `domain` 3, `table` 1

## All edge types

`calls` 44, `contains` 38, `flow_step` 20, `depends_on` 17, `configures` 6, `contains_flow` 6, `reads_from` 5, `routes` 5, `writes_to` 4, `cross_domain` 2, `validates` 1
