> target_commit: 40746a6158cf6ce0d912ac4ae87fde030a1984ed tree.src: 15f2912d3498fc20ce6fcbce56f6d8b34a920f30

# Graph gate: target

- 102 nodes, 154 edges
- Edges added by harness enrichers: 64

## Required types (profile graph.require)

- node `endpoint`: 5
- node `table`: 1
- edge `routes`: 5
- edge `reads_from`: 7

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

- Commit: `40746a6158cf6ce0d912ac4ae87fde030a1984ed` · analyzed 2026-12-29T17:57:38.597Z
- Languages: csharp, json, csproj · frameworks: Azure Functions, ASP.NET Core, Entity Framework Core
- 102 nodes, 154 edges, 4 layers

## Required node types

| Type | Count | Needed for |
|---|---|---|
| `endpoint` | 5 | entry points for slices (HTTP) |
| `screen` | **0** | UI screens (ledger kind: ui) |
| `page` | **0** | UI pages (alternative to screen) |
| `table` | 1 | data capabilities and data-migration slices |
| `service` | **0** | service boundaries |
| `domain` | 2 | bounded contexts |
| `flow` | 5 | business flows → slice anchors |
| `step` | 19 | flow steps → capabilities |

## Required edge types

| Type | Count | Needed for |
|---|---|---|
| `calls` | 50 | dependency resolution |
| `reads_from` | 7 | data access (read) |
| `writes_to` | 6 | data access (write) |
| `routes` | 5 | UI/HTTP routing |
| `tested_by` | **0** | legacy test inventory |
| `contains_flow` | 5 | domain → flow |
| `flow_step` | 19 | flow → step |

## All node types

`method` 29, `function` 19, `step` 19, `class` 11, `file` 8, `endpoint` 5, `flow` 5, `config` 3, `domain` 2, `table` 1

## All edge types

`calls` 50, `contains` 41, `flow_step` 19, `imports` 13, `reads_from` 7, `writes_to` 6, `routes` 5, `contains_flow` 5, `depends_on` 3, `configures` 3, `validates` 1, `cross_domain` 1

## Nodes from the graph tool's own files

5 node(s), e.g. `function:.ua/.trash-1798567067/tmp/gen.cjs:E`: rebuild the graph
