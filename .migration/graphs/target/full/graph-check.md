> target_commit: 36ba6e27dcf6f4e7d9a725dce8390c3ebc2202bd tree.src: ea1087c52f7535768bf1995bc1dca4210497b641

# Graph gate: target

- 87 nodes, 121 edges
- Edges added by harness enrichers: 48

## Required types (profile graph.require)

- node `endpoint`: 5
- node `table`: 1
- edge `routes`: 15
- edge `reads_from`: 5

## Data paths (slice specs data_paths)

- none declared

## Entry points owned by a slice (ADR-0026)

- 5 adopted, unverified (ADR-0112): warnings until an adoption slice owns them
- 0 owned, 0 not owned

## Entry points reaching data (for review)

- 5 of 5 pages/endpoints

## Gate

- PASS

AFS-RESULT gate=graph side=target verdict=pass failures=0 entry_points=5 reaching_data=5 enriched_edges=48

# Graph check: BookCatalog.Functions

- Commit: `36ba6e27dcf6f4e7d9a725dce8390c3ebc2202bd` · analyzed 2026-12-27T05:06:21.867Z
- Languages: csharp, csproj, json · frameworks: Azure Functions, Entity Framework Core
- 87 nodes, 121 edges, 4 layers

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
| `routes` | 15 | UI/HTTP routing |
| `tested_by` | **0** | legacy test inventory |
| `contains_flow` | 5 | domain → flow |
| `flow_step` | 16 | flow → step |

## All node types

`method` 26, `step` 16, `function` 11, `class` 10, `file` 8, `endpoint` 5, `flow` 5, `config` 3, `domain` 2, `table` 1

## All edge types

`contains` 34, `calls` 28, `flow_step` 16, `routes` 15, `depends_on` 9, `reads_from` 5, `contains_flow` 5, `writes_to` 4, `configures` 3, `validates` 1, `cross_domain` 1
