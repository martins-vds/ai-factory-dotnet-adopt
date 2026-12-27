> target_commit: b99061255908e2f873340087b9a40fed583a1d7b tree.src: ea1087c52f7535768bf1995bc1dca4210497b641

# Graph gate: target

- 87 nodes, 115 edges
- Edges added by harness enrichers: 48

## Required types (profile graph.require)

- node `endpoint`: 5
- node `table`: 1
- edge `routes`: 10
- edge `reads_from`: 5

## Data paths (slice specs data_paths)

- `adopt-book-reads` **endpoint=GET /api/books**: `GET /api/books` →routes `BooksFunctions.ListBooks` →calls `BookQueries.ListAsync` →reads_from `Book`
- `adopt-book-reads` **endpoint=GET /api/books/{id}**: `GET /api/books/{id}` →routes `BooksFunctions.GetBook` →calls `BookQueries.FindAsync` →reads_from `Book`
- `adopt-book-writes` **endpoint=POST /api/books**: `POST /api/books` →routes `BooksCreateFunctions.CreateBook` →calls `BookMutations.CreateAsync` →writes_to `Book` _(not built yet: ABW-301, ABW-302 open)_
- `adopt-book-writes` **endpoint=PUT /api/books/{id}**: `PUT /api/books/{id}` →routes `BooksEditDeleteFunctions.EditBook` →calls `BookMutations.UpdateAsync` →reads_from `Book` _(not built yet: ABW-301, ABW-302 open)_
- `adopt-book-writes` **endpoint=DELETE /api/books/{id}**: `DELETE /api/books/{id}` →routes `BooksEditDeleteFunctions.DeleteBook` →calls `BookMutations.DeleteAsync` →reads_from `Book` _(not built yet: ABW-301, ABW-302 open)_

## Entry points owned by a slice (ADR-0026)

- 5 owned, 0 not owned

## Entry points reaching data (for review)

- 5 of 5 pages/endpoints

## Gate

- PASS

AFS-RESULT gate=graph side=target verdict=pass failures=0 entry_points=5 reaching_data=5 enriched_edges=48

# Graph check: BookCatalog

- Commit: `b99061255908e2f873340087b9a40fed583a1d7b` · analyzed 2026-12-27T20:19:16.111200+00:00
- Languages: csharp, json · frameworks: Azure Functions, Entity Framework Core, ASP.NET Core
- 87 nodes, 115 edges, 4 layers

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
| `step` | 16 | flow steps → capabilities |

## Required edge types

| Type | Count | Needed for |
|---|---|---|
| `calls` | 28 | dependency resolution |
| `reads_from` | 5 | data access (read) |
| `writes_to` | 4 | data access (write) |
| `routes` | 10 | UI/HTTP routing |
| `tested_by` | **0** | legacy test inventory |
| `contains_flow` | 5 | domain → flow |
| `flow_step` | 16 | flow → step |

## All node types

`method` 26, `step` 16, `function` 11, `class` 10, `file` 8, `endpoint` 5, `flow` 5, `config` 3, `domain` 2, `table` 1

## All edge types

`contains` 34, `calls` 28, `flow_step` 16, `routes` 10, `depends_on` 8, `reads_from` 5, `contains_flow` 5, `writes_to` 4, `configures` 3, `validates` 1, `cross_domain` 1
