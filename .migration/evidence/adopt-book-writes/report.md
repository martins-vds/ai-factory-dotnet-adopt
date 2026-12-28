# Slice adopt-book-writes — acceptance evidence

- Tickets: ABW-301 (#31), ABW-302 (#32), ABW-303 (#33), ABW-304 (#34), fixes #47 and #48 · Commit: `85e150a9dfcea67282a430137d5cd642981486fb` · Date: 2026-12-28 UTC
- [Acceptance run 52238397917, attempt 1](https://github.com/martins-vds/ai-factory-dotnet-adopt/actions/runs/52238397917/attempts/1) succeeded on `main`; its artifact was independently verified against that exact commit.
- Independent Auditor: merged PR #59, `.migration/evidence/adopt-book-writes/auditor-report-52238397917.md` and `.migration/returns/ABW-304.afs-auditor.yaml`, verdict `complete`.

## Gates

| Gate | Command | Exit | Notes |
|---|---|---:|---|
| Runtime, harness, services and graphs | Acceptance run preflights and graph gates | 0 | Real SQL Server available in Actions; source 15/15 and target 5/5 entry points reached data, target ownership passed. |
| Build | `dotnet build --nologo` | 0 | Passed. |
| Idiom | `dotnet format --verify-no-changes` | 0 | Passed. |
| Tests | `dotnet test --nologo` | 0 | 103 passed, none failed or skipped. |
| Customer spec | `python .migration/harness/tools/afs-spec run` | 0 | 30 cases passed, none failed or pending. |
| CRAP | `crap4csharp --changed --crap-threshold 30` | 0 | Reported no C# files to analyze. |
| Full mutation | `python .migration/harness/tools/afs-mutation --all` | 0 | Score 0.989, 87 killed and 1 survivor, `base=all`, threshold 0.8. |

The verified run journal is `.migration/evidence/runs/ABW-304.md`; the unchanged machine result is `.migration/evidence/acceptance-runs/52238397917-1.json`.

## Characterization (tier A)

The 36 pinned legacy recordings and 30 passing target spec cases cover create, update and delete, including persistence, validation, optional-field boundaries and missing records. The API transport and observable differences follow rulings #6, #19, #20, #21, #38, #39 and #45. See the independent Auditor report for case-level comparisons and the capability review.

## Mutation

The full mutation survivor is `BookMutations.cs:7` string mutation 83; its generated diff is in `.migration/evidence/mutants/ABW-304-52238397917.md`. It is disclosed, not asserted equivalent.

spec_mutation_score: "n/a: the SQL Server test service can't run on this arm64 host (afs-where); not measured"

## Disclosed items

- The separate `afs-mutation --all --spec` report was not measured: its SQL-backed baseline failed locally. The failed attempt and its `score=n/a error=spec-baseline` are recorded in `.migration/evidence/runs/34.md`; no spec-mutation score or survivor inventory is claimed. This is a report, not a gate.
- CRAP exited successfully but reported no C# files to analyze.
- The target graph committed before the run was stale; the run-built graph at the audited commit passed instead.
- Per #11, no data migration or reconciliation was performed; the adopted baseline inventories the `Book` table name, not deployed DDL. Live function-key enforcement is deferred by #19.

## Capability coverage (gate 7)

| Capability | Target components | Evidence | Status |
|---|---|---|---|
| `book.create` | `BooksCreateFunctions.CreateBook` → `BookMutations.CreateAsync` → `Book` | Tier-A recordings, 30-case spec, SQL-backed tests and independent Auditor coverage | `migrated` on this PR |
| `book.update` | `BooksEditDeleteFunctions.EditBook` → `BookMutations.UpdateAsync` → `Book` | Tier-A recordings, optional-field cases, SQL-backed tests and independent Auditor coverage | `migrated` on this PR |
| `book.delete` | `BooksEditDeleteFunctions.DeleteBook` → `BookMutations.DeleteAsync` → `Book` | Tier-A recordings, missing-delete ruling, SQL-backed tests and independent Auditor coverage | `migrated` on this PR |

The independently reviewed run graph shows all three paths reaching `Book`; the Auditor found no capability gaps.

## Human check

`human_check: passed`. Configured approver `martins-vds` recorded a delegated side-by-side comparison of the legacy recordings and the verified run's exchanges as passed, with no follow-up issues: [#34 comment 8142102258](https://github.com/martins-vds/ai-factory-dotnet-adopt/issues/34#issuecomment-8142102258). Approval of this acceptance PR remains a separate human decision.
