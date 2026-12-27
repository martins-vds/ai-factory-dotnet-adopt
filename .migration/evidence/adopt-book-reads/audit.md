# Independent gate-7 audit — adopt-book-reads (ABR-304)

- Scope: `book.list-active`, `book.read`
- Audited target commit: `b99061255908e2f873340087b9a40fed583a1d7b`
- Source pin: `b5a660551c75405a0a1e5ac7e7cdc06379b429c8`
- Actions run: [52165606704, attempt 1](https://github.com/martins-vds/ai-factory-dotnet-adopt/actions/runs/52165606704)
- Artifact: `afs-acceptance-b99061255908e2f873340087b9a40fed583a1d7b-52165606704-1`
  (verified; currently retained through 2027-01-26 20:27:40 UTC)
- Audit basis: acceptance-run target graph, code, customer specs, characterization, test code, and
  durable journals. Ledger status labels were not treated as proof.

## A. Graph refresh

- Source: `python .migration/harness/tools/check_graph_fresh.py --require source` and
  `python .migration/harness/tools/graph_gate.py --side source` passed in this audit. The source
  snapshot matches the pinned SHA; the gate reports 107 nodes, 135 edges, 15/15 entry points
  reaching data, and both read paths ending at `Book`.
- Target: audited the graph built and gated by the acceptance workflow for this exact commit, not
  the committed target graph (whose snapshot is `36ba6e27dcf6f4e7d9a725dce8390c3ebc2202bd`).
  The artifact `result.json` and target `SNAPSHOT.txt` both identify
  `b99061255908e2f873340087b9a40fed583a1d7b`; the recorded target graph gate passed with 87 nodes,
  115 edges, 5/5 entry points reaching data, and ownership enforced.
- Run-graph paths and data reachability:
  - `GET /api/books` → `BooksFunctions.ListBooks` → `BookQueries.ListAsync` → `Book`
  - `GET /api/books/{id}` → `BooksFunctions.GetBook` → `BookQueries.FindAsync` → `Book`
  The target graph contains one table node, `Book`; each capability's path reaches that node. The
  query functions also each have a direct `reads_from` edge to this table.
- Source graph paths are `GET /Books` → `BooksController.Index` → `Book` and
  `GET /Books/Details/{id}` → `BooksController.Details` → `Book`. The source file confirms these
  controller actions and their query behavior at lines 13–31.
- No graph-content inconsistency was found. When the acceptance graph was queried via a temporary
  standard graph-query root, the CLI printed `built at ?`; this is a display limitation of that
  query context. The acceptance result and graph snapshot independently establish the exact build
  commit, and the graph gate passed.

## B. Top-down findings

The two source read entry points map to the owned target HTTP functions documented in the plan and
specs. `BooksFunctions.ListBooks` returns an OK result containing the query result; `GetBook`
returns OK for a found record and 404 when absent. The accepted spec run passed all 5 cases.

- `book.list-active`: `BookQueries.ListAsync` applies `IsActive`, SQL Server collation
  `SQL_Latin1_General_CP1_CI_AS`, then ascending `Id`. Tests cover inactive exclusion, empty result,
  and collation/tie ordering. The customer spec checks active-list JSON and collation cases.
- `book.read`: `FindAsync` filters by id only, so inactive records remain readable. Tests cover an
  inactive record and a missing record; the spec covers active details, inactive details, and the
  approved empty-body 404.
- The legacy MVC actions return HTML while the target API returns JSON. This is an explicit,
  closed ruling (#17), not a silent behavior loss. The SQL ordering rule is explicitly ruled (#18).
  Both functions declare `AuthorizationLevel.Function`; real-host key enforcement is explicitly
  deferred by closed ruling #19 to a deployment slice and is not claimed as proved here.

## C. Bottom-up findings

The run-built graph, target code, and tests agree end to end: each read function calls its matching
query method; the query methods use `AsNoTracking()` and read the `Books` DbSet; the EF Core context
exposes `DbSet<Book>`. The graph's only table node is `Book`. No additional data node, missing
integration, or detached read path was found. No data migration or reconciliation was performed
or claimed; it is outside this audit's authorization.

## D. Capability coverage

| Ledger capability | Target counterpart and data path | Inspected/passing evidence | Gap class |
|---|---|---|---|
| `book.list-active` | `BooksFunctions.ListBooks` → `BookQueries.ListAsync` → `Book` | Source controller lines 13–21; `BookQueriesTests` active-only, empty-list and SQL ordering cases; `BooksFunctionsTests` empty result and function authorization metadata; `BooksHttpTests` empty JSON array; list specs; acceptance spec 5/5 and test suite 88/88 | None |
| `book.read` | `BooksFunctions.GetBook` → `BookQueries.FindAsync` → `Book` | Source controller lines 23–31; `BookQueriesTests` inactive and missing cases; `BooksFunctionsTests` existing inactive and missing cases; `BooksHttpTests` 404/empty body; details specs; acceptance spec 5/5 and test suite 88/88 | None |

Across the five gate-7 classes: no missing capability, misplaced responsibility, broken flow,
missing integration, or untested path was found for these two read capabilities.

## E. Tickets created

None. No unresolved gate-7 gap was observed, so no gap ticket was warranted.

## F. Final gap list

None for the audited slice capabilities. The HTML-to-JSON representation and real-host key
enforcement boundary are documented by rulings #17 and #19 respectively; they are not unrecorded
deltas. The SQL ordering behavior is governed by ruling #18.

## G. Assessment

**Independent gate-7 verdict: complete** for `book.list-active` and `book.read` at the audited
acceptance commit. This is not human sign-off or approval to merge; the Program Orchestrator still
owns the slice report, ticket reconciliation, acceptance return, and human-check process.

The verified Actions run was `workflow_dispatch`, repo `martins-vds/ai-factory-dotnet-adopt`,
branch `main`, source SHA `b99061255908e2f873340087b9a40fed583a1d7b`, attempt 1, conclusion
`success`. `afs-acceptance verify` also passed against that exact commit/run/attempt. Its build,
idiom, tests (88/88), spec (5/5), CRAP, source graph, target graph and full mutation steps passed.
Full mutation was exactly **`.957`** (`45` killed, `2` survived, `base=all`, threshold `0.8`).
The two survivors are the validation-message string mutation in `BookMutations.cs` and a
`ValidationProblemDetails` initializer mutation in `BooksEditDeleteFunctions.cs`; neither is in
the read query/function paths reviewed above.

Evidence limitation for the operator: the workflow plan contains `mutation_full-0` (`afs-mutation
--all`) but does **not** run the separate `afs-mutation --all --spec` report required by the
slice-acceptance skill. No spec-mutation score is available or claimed; this is a report omission,
not a failed acceptance gate or a gate-7 gap. The local SQL Server service is unavailable on this
ARM64 host. No local database test was substituted or claimed; the verified x64 Actions run
started its real test services and passed its tests. The verified result bytes, unchanged
acceptance journal rows, and mutation survivors are archived at the evidence paths linked from
the Auditor return.
