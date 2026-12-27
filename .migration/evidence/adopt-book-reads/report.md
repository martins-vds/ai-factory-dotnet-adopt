# Slice adopt-book-reads — acceptance evidence

- Tickets: ABR-301 (#12), ABR-302 (#13), ABR-303 (#14), ABR-304 (#15) · Commit: `b99061255908e2f873340087b9a40fed583a1d7b` · Date: 2026-12-27 UTC
- Acceptance workflow: [run 52165606704, attempt 1](https://github.com/martins-vds/ai-factory-dotnet-adopt/actions/runs/52165606704), successful on `main`; its artifact was independently verified for this exact commit.
- Auditor: `.migration/evidence/adopt-book-reads/audit.md` · Return: `.migration/returns/ABR-304.afs-auditor.yaml`

## Gates

| Gate | Command | Exit | Notes |
|---|---|---:|---|
| Runtime and harness integrity | `check_runtime.py`; `check_installed.py` | 0 | Profile runtime and pinned harness passed. |
| Services | `afs-services check` | 0 | Real SQL Server test service was available in Actions. |
| Source graph | `check_graph_fresh.py --require source`; `graph_gate.py --side source --require-graph` | 0 | 15/15 entry points reached data. |
| Target graph and ownership | `graph_gate.py --side target --require-graph --enforce-ownership` | 0 | Run-built target graph at the exact commit; 5/5 entry points reached data. |
| Build | `dotnet build --nologo` | 0 | Passed. |
| Idiom | `dotnet format --verify-no-changes` | 0 | Passed. |
| Tests | `dotnet test --nologo` | 0 | 88 passed, 0 failed, 0 skipped. |
| Customer spec | `python .migration/harness/tools/afs-spec run` | 0 | 5 cases passed, 0 failed, 0 pending. |
| CRAP | `crap4csharp --changed --crap-threshold 30` | 0 | Passed. |
| Full mutation | `python .migration/harness/tools/afs-mutation --all` | 0 | Score `.957` (45 killed, 2 survived), `base=all`, threshold `0.8`; survivors are recorded in `.migration/evidence/mutants/ABR-304.md`. |

The verified run journal is `.migration/evidence/runs/ABR-304.md`; the unchanged machine result is `.migration/evidence/acceptance-runs/52165606704-1.json`.

The separate spec-mutation report (`afs-mutation --all --spec`) could not be completed and has no score. The acceptance workflow does not invoke it, and the local attempt could not start the SQL-backed spec reset because SQL Server is unavailable to this ARM64 session. This omission is disclosed for operator review; no spec-mutation result is claimed.

## Characterization (tier A)

The pinned legacy app was recorded in four exchanges (active list, active details, inactive details, missing details). Characterization reported 4/4 predicted/observed matches. The accepted target spec replay passed 5/5 cases. Read JSON, SQL collation/order and missing-result behavior follow the applicable human rulings; the inactive-details case confirms that inactive books remain readable.

## Mutation (full run)

The full mutation score `.957` exceeds the `.8` threshold: 45 killed and 2 survived across 7 files. The survivors concern write-side validation messages and `ValidationProblemDetails` initialization, outside the two read query/function paths. Their exact generated diffs are in `.migration/evidence/mutants/ABR-304.md`. No spec-only mutation score is available (see the disclosed omission above).

## Capability coverage (gate 7)

| Capability | Target components and path | Evidence | Status |
|---|---|---|---|
| `book.list-active` | `BooksFunctions.ListBooks` → `BookQueries.ListAsync` → `Book` | Tier-A observations and replay; adopted SQL-backed active-only, empty-list and ruled collation/order tests; acceptance spec and 88-test run; independent Auditor coverage | `migrated` on this PR |
| `book.read` | `BooksFunctions.GetBook` → `BookQueries.FindAsync` → `Book` | Tier-A observations and replay; inactive and missing-record tests; accepted JSON/empty-body 404 spec; acceptance spec and 88-test run; independent Auditor coverage | `migrated` on this PR |

The acceptance-run target graph shows each read endpoint reaching the `Book` table. The independent Auditor found no missing capability, misplaced responsibility, broken flow, missing integration or untested-path gaps for these two capabilities. No data migration or reconciliation was performed, per ruling martins-vds/ai-factory-dotnet-adopt#11. ABR-302 records that the inventory contains the table name only, not deployed DDL; that limitation remains explicit.

## Human check

`human_check: requested`. The operator should compare the target exchanges from the verified acceptance branch, `afs/acceptance/52165606704-1/exchanges/spec-0.json`, against the pinned legacy recordings and approve the current head of PR #28. This report does not claim human sign-off or approval to merge.
