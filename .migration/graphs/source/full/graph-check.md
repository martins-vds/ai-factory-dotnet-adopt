> source: microsoft/dotnet-modernization-for-beginners@b5a660551c75405a0a1e5ac7e7cdc06379b429c8 source_sha: b5a660551c75405a0a1e5ac7e7cdc06379b429c8

# Graph gate: source

- 107 nodes, 135 edges
- Edges added by harness enrichers: 58

## Required types (profile graph.require)

- node `table`: 1
- node `endpoint`: 10
- node `page`: 5
- edge `reads_from`: 6
- edge `writes_to`: 4
- edge `routes`: 28

## Data paths (slice specs data_paths)

- none declared

## Entry points reaching data (for review)

- 15 of 15 pages/endpoints

## Gate

- PASS

AFS-RESULT gate=graph side=source verdict=pass failures=0 entry_points=15 reaching_data=15 enriched_edges=58

# Graph check: BookCatalog

- Commit: `b5a660551c75405a0a1e5ac7e7cdc06379b429c8` · analyzed 2026-12-27T05:05:40.169Z
- Languages: csharp, css, markdown · frameworks: ASP.NET MVC, Entity Framework 6
- 107 nodes, 135 edges, 5 layers

## Required node types

| Type | Count | Needed for |
|---|---|---|
| `endpoint` | 10 | entry points for slices (HTTP) |
| `screen` | **0** | UI screens (ledger kind: ui) |
| `page` | 5 | UI pages (alternative to screen) |
| `table` | 1 | data capabilities and data-migration slices |
| `service` | **0** | service boundaries |
| `domain` | 2 | bounded contexts |
| `flow` | 6 | business flows → slice anchors |
| `step` | 22 | flow steps → capabilities |

## Required edge types

| Type | Count | Needed for |
|---|---|---|
| `calls` | 9 | dependency resolution |
| `reads_from` | 6 | data access (read) |
| `writes_to` | 4 | data access (write) |
| `routes` | 28 | UI/HTTP routing |
| `tested_by` | **0** | legacy test inventory |
| `contains_flow` | 6 | domain → flow |
| `flow_step` | 22 | flow → step |

## All node types

`step` 22, `method` 21, `file` 16, `endpoint` 10, `function` 9, `config` 7, `class` 7, `flow` 6, `page` 5, `domain` 2, `document` 1, `table` 1

## All edge types

`contains` 29, `routes` 28, `flow_step` 22, `depends_on` 21, `calls` 9, `configures` 7, `reads_from` 6, `contains_flow` 6, `writes_to` 4, `documents` 1, `related` 1, `cross_domain` 1
