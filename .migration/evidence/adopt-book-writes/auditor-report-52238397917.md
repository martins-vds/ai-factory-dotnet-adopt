# Adopt book writes — independent re-audit

**Outcome: gate-7 capability coverage found no remaining capability gaps; the audit verdict remains `gaps-remain` pending the required human flow check/sign-off. This is not slice acceptance.** Scope: `book.create`, `book.update`, and `book.delete`, as of target commit `85e150a9dfcea67282a430137d5cd642981486fb` and pinned source `b5a660551c75405a0a1e5ac7e7cdc06379b429c8`. All three ledger entries remain `adopted`; this audit did not edit ledger or Orchestrator returns.

## Verified execution evidence

GitHub identifies [AFS acceptance gates run 52238397917, attempt 1](https://github.com/martins-vds/ai-factory-dotnet-adopt/actions/runs/52238397917/attempts/1) as `workflow_dispatch`, `success`, on `main` at the exact audit commit. The artifact `afs-acceptance-85e150a9dfcea67282a430137d5cd642981486fb-52238397917-1` was fetched from `afs/acceptance/52238397917-1`. The independent command

```text
python .migration/harness/tools/afs-acceptance verify .migration/runs/acceptance-52238397917-1 --commit 85e150a9dfcea67282a430137d5cd642981486fb --run-id 52238397917 --attempt 1
```

returned `status=verified`. Its unchanged machine result is committed at `.migration/evidence/acceptance-runs/52238397917-1.json`; the copied result SHA-256 matches the downloaded `result.json` (`f45f6dbcb0a98a5b8d9f20180024c55328e91640a21779514be4928ee91c9314`). The artifact's full-mutation survivor file is preserved unchanged at `.migration/evidence/mutants/ABW-304-52238397917.md`. Artifact retention expires `2027-01-27T06:38:25Z`; the verified download remains under ignored `.migration/runs/acceptance-52238397917-1`.

| Verified gate | Result |
|---|---|
| Runtime, harness integrity, services, graph freshness, source and target graph gates | Passed |
| `dotnet build --nologo` and `dotnet format --verify-no-changes` | Exit 0 |
| `dotnet test --nologo` | 103 passed, 0 failed, 0 skipped |
| `afs-spec run` | 30 cases, 0 failed, 0 pending |
| `crap4csharp --changed --crap-threshold 30` | Exit 0; tool reported no C# files to analyze |
| `afs-mutation --all` | Score 0.989 against 0.8 threshold; 87 killed, 1 survived, 7 files, `base=all` |

The one survivor is recorded by the tool as `BookMutations.cs:7 String mutation 83` (`+ ""`). It is disclosed, not reclassified as equivalent by this audit. No test/spec/full-mutation gate was rerun locally. The local Auditor service check reported the configured SQL Server image unavailable on this ARM64 host; that does not block this audit because the exact-run service-backed gates were verified.

This session's no-service PR-gate subset also passed build, idiom, and test-health/coupling. `afs-gates` skipped local CRAP and changed-code mutation because the configured SQL Server service is unavailable on this ARM64 host; no test or spec command was run locally. The verified acceptance run supplies CRAP and full-mutation evidence. CI remains responsible for ordinary PR checks.

## A. Graph refresh

- The source graph snapshot is `b5a660551c75405a0a1e5ac7e7cdc06379b429c8`, matching `.migration/source.lock`. `check_graph_fresh.py --require source` and `graph_gate.py --side source` passed. Source graph gate result: 15/15 entry points reach data.
- The acceptance artifact contains the target graph built and gated for commit `85e150a9dfcea67282a430137d5cd642981486fb`; its `graph-check.md` records that commit and source tree hash. The target ownership/data gate passed: 5 owned entry points, 5/5 reaching data. The committed target graph in the checkout is older (`36ba6e27dcf6f4e7d9a725dce8390c3ebc2202bd`) and was not used as acceptance evidence.
- The required independent deterministic working-tree check, `afs-understand --side target --deterministic --working-tree --gate`, also passed. It is a check only, not evidence and not committed.
- Target graph queries of the three `BookMutations` methods show create `writes_to Book`, update `reads_from Book` and `writes_to Book`, and delete `reads_from Book` and `writes_to Book`. The graph-gate shortest paths for update/delete show the read edge, but the complete reached-data list includes `Book`; the method-node edges and inspected persistence code independently confirm writes. No source/code semantic contradiction was found. The stale committed target snapshot is the only graph freshness note.

The complete target data reachability results (not only shortest-path nodes) are:

| Capability / source anchor | Target path in the verified graph | Reached data node(s) |
|---|---|---|
| `book.create` — POST `/Books/Create` → `BooksController.Create` | POST `/api/books` → `BooksCreateFunctions.CreateBook` → `BookMutations.CreateAsync` | `Book` (1) |
| `book.update` — POST `/Books/Edit` → `BooksController.Edit` | PUT `/api/books/{id}` → `BooksEditDeleteFunctions.EditBook` → `BookMutations.UpdateAsync` | `Book` (1) |
| `book.delete` — POST `/Books/Delete/{id}` → `BooksController.DeleteConfirmed` | DELETE `/api/books/{id}` → `BooksEditDeleteFunctions.DeleteBook` → `BookMutations.DeleteAsync` | `Book` (1) |

Each ledger entry's table/data anchor is `Book`, and it appears in that entry's complete reached-data list. The source endpoint paths are from the pinned source graph and were checked against `BooksController.cs:38-108` via `afs-read`. The target flow, route, and method nodes are from the verified acceptance graph.

## B. Top-down findings

The in-scope source form-write actions map to the three owned target JSON endpoints above. The source controller confirms: create validates before stamping `CreatedDate` and saving; edit validates before lookup and copies only title, author, ISBN, year, and active state; delete removes only a found row. Target `BookMutations.CreateAsync`, `UpdateAsync`, and `DeleteAsync`, the endpoint adapters, and target `Book` annotations were inspected at the audited commit.

The target spec and verified HTTP exchanges cover the externally visible REST contract: create `201` with body and `Location`; update `200` with the updated representation; delete `204` empty for an existing row and `404` empty for a missing row. Malformed JSON, wrong-typed fields, required/length/year validation, missing IDs, generated identity/date, update preservation of identity/date, and read-after-write/read-after-delete are covered by the customer spec and SQL-backed test suite in the verified run. These are JSON API transformations from MVC form redirects/re-rendering, not silently claimed as identical HTML behavior; the API boundary follows the closed operator decisions in #21 and the missing-delete decision in #6.

Function authorization attributes and tests establish `AuthorizationLevel.Function` configuration. Live key enforcement is explicitly deferred to the deployment slice by #19 and is not claimed here. The legacy tokenless form 500 is not an API oracle: #38 rules that the form-only behavior does not carry over to the JSON API.

## C. Bottom-up findings

All three non-UI write capabilities reach the `Book` data node. SQL-backed tests in the verified run cover persistence/non-persistence, field updates, server-field preservation, and deletion. The verified customer spec also reads the changed/deleted records through the HTTP API. No additional job, integration, recovery, or background capability is inventoried for this slice. No data migration/reconciliation requirement is represented in these three behavioral ledger entries.

## D. Capability coverage

| Ledger capability | Target components present | Evidence and rules checked | Gap class / result |
|---|---|---|---|
| `book.create` | `BooksCreateFunctions.CreateBook`, `BookMutations.CreateAsync`, `Book` | Source model required/length/year rules; target annotations and validation; free-form short ISBN; generated identity/date; default inactive; response/Location; malformed and wrong-typed JSON; omitted/null/empty optional fields. Spec plus tests passed in the verified run. | No gap found |
| `book.update` | `BooksEditDeleteFunctions.EditBook`, `BookMutations.UpdateAsync`, `Book` | Editable fields and preservation of ID/date; missing ID; validation-before-lookup; required/length/year and binding errors; malformed JSON; omitted/null/empty optional fields. Spec plus tests passed in the verified run. | No gap found |
| `book.delete` | `BooksEditDeleteFunctions.DeleteBook`, `BookMutations.DeleteAsync`, `Book` | Existing/missing ID responses, deletion persistence, and follow-up read returning not found. The 404 divergence from the legacy no-op redirect is explicitly ruled by #6. Spec plus tests passed in the verified run. | No gap found |

The #45 optional-field ruling is reflected in both create and update ledgers: omitted or null ISBN/year are null in the JSON API; empty ISBN remains `""`; empty `publishedYear` produces the legacy-message 400 field error. The verified exchanges independently show create case #2 sent only `Author,Title` and returned null optional fields; #3 sent explicit nulls; #4 sent empty ISBN and returned `""`; #5 sent empty year and returned 400. Update cases #2–#5 likewise exercise omitted, null, empty ISBN, and empty year against an existing record, with expected null/empty/error results. This verifies the actual inputs, not merely case titles.

Prior audit gaps are resolved by implementation/evidence inspected here, not by their closed labels:

- #47, closed by merged PR #49: the create/update optional-field ledger rules now cite #45, and the customer specs distinguish omitted, null, and empty-string inputs. The pinned legacy `create-optional-fields-missing` fixture contains only title and author; its transformed HTTP exchange actually omits ISBN/year. The passed verified spec run includes the cases.
- #48, closed by merged PR #50: transport JSON parsing, binding-error combination, and camelCase translation are in `BookRequestJson`; `BookMutations.Validate` now accepts only a `Book` and emits domain validation errors. The use-case methods retain validation-before-lookup and persistence behavior. The two HTTP adapters translate the errors outward, and tests assert combined binding/required-field messages. This removes the previously reported transport-argument/presentation coupling; no remaining misplaced-responsibility gap was found.

The five gate-7 gap classes are all clear for the three ledger entries: no missing capability, misplaced responsibility, broken flow, missing integration, or untested path was found. The local evidence journal is `.migration/evidence/runs/ABW-304.md`; it preserves prior rows and appends the verified artifact's journal rows unchanged.

## E. Tickets created

None. No new capability gap was found. #47 and #48 are the prior gap tickets and their fixes are independently rechecked above. No ledger statuses or Orchestrator returns were changed.

## F. Final gap list

- Capability gaps: none in `book.create`, `book.update`, or `book.delete`.
- Graph/code gaps: none found; the old committed target graph is stale and was excluded in favor of the verified acceptance graph and the independent deterministic check.
- Acceptance blocker: the required human side-by-side flow check/sign-off is not present. Issue #34's recorded comments concern earlier failed acceptance attempts; the #43 approval explicitly says it approved an audit with gaps and “This is not acceptance.” The #45 optional-field ruling is a contract decision, not a flow sign-off. The approver must compare the verified run's `exchanges/spec-0.json` on branch `afs/acceptance/52238397917-1` against the pinned legacy recordings and record the human outcome.

## G. Assessment

The independent capability-coverage re-audit is complete and finds no capability gap, but the overall Auditor verdict is **`gaps-remain`** because the required human flow check/sign-off has not been supplied. Therefore this report does not accept the slice, does not move ledger entries from `adopted`, and does not authorize an acceptance PR. The Auditor return and handoff record this blocker; the Auditor PR is a review record only, not an acceptance PR or merge request.
