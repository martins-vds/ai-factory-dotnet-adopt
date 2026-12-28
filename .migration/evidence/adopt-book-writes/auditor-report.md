# Adopt book writes — independent gate-7 audit

**Verdict: gaps remain; not slice acceptance.** The audit covers `book.create`, `book.update`
and `book.delete` as of target commit `1bbaf19949125f62333727de7f2669d49862e1a1`
and source `b5a660551c75405a0a1e5ac7e7cdc06379b429c8`. No ledger status was changed.
ABW-301 characterized, ABW-302 migrated the fix, ABW-303 verified, and ABW-304 audits.

## Verified execution evidence

GitHub identifies [AFS acceptance gates 52198479735, attempt 1](https://github.com/martins-vds/ai-factory-dotnet-adopt/actions/runs/52198479735/attempts/1)
as a successful `workflow_dispatch` on the target repository and commit above, using
`.github/workflows/afs-acceptance.yml`. On this branch, `afs-acceptance verify
.migration/runs/acceptance-52198479735-1 --commit 1bbaf19949125f62333727de7f2669d49862e1a1
--run-id 52198479735 --attempt 1` returned `status=verified`. Its unchanged
[machine result](../acceptance-runs/52198479735-1.json), [journal](../runs/ABW-304.md)
and [survivors](../mutants/ABW-304.md) are preserved. Artifact
`afs-acceptance-1bbaf19949125f62333727de7f2669d49862e1a1-52198479735-1`
expires 2027-01-27 01:12:39 UTC.

| Gate, verified run | Result |
|---|---|
| Runtime, harness integrity, service, source/target graphs, build, idiom | Passed |
| `dotnet test --nologo` | 103 passed, 0 skipped |
| `afs-spec run` | 24 passed, 0 failed or pending |
| `crap4csharp --changed --crap-threshold 30` | Exit 0; no changed C# files analyzed, not a measured CRAP score |
| `afs-mutation --all` | 0.967, threshold 0.8, 88 killed, 3 survived, 7 files, base=all |

This session's `afs-gates --ticket ABW-304` passed build, idiom and test-health but
**skipped** tests, spec, CRAP and changed-code mutation: the local ARM64 Docker host
cannot run the configured SQL Server image. Those local gates are not claimed as run.
The verified Actions run supplies its own SQL-backed tests, spec and full mutation;
it does not prove the untested cases below. See the journal for both runs.

## Graphs and data paths

`check_graph_fresh.py --require source` and `graph_gate.py --side source` passed in
this session. The source graph is at the pinned source SHA. The committed target graph
is stale and was not used. `afs-graph-query --root
.migration/runs/acceptance-52198479735-1` identifies the verified target graph at the
acceptance SHA. With the updated harness, `graph_gate.py --side target --graph
.migration/runs/acceptance-52198479735-1/graph/target/full --enforce-ownership`
passed: all five endpoints owned, all five reach data. Complete reachable-data results
for each in-scope anchor, not merely the shortest path:

| Capability | Source shortest path; all reached data | Target shortest path; all reached data |
|---|---|---|
| create | POST `/Books/Create` → `BooksController.Create` → `Book`; **1: Book** | POST `/api/books` → `BooksCreateFunctions.CreateBook` → `BookMutations.CreateAsync` → `Book`; **1: Book** |
| update | POST `/Books/Edit` → `BooksController.Edit` → `Book`; **1: Book** | PUT `/api/books/{id}` → `BooksEditDeleteFunctions.EditBook` → `BookMutations.UpdateAsync` → `Book`; **1: Book** |
| delete | POST `/Books/Delete/{id}` → `BooksController.DeleteConfirmed` → `Book`; **1: Book** | DELETE `/api/books/{id}` → `BooksEditDeleteFunctions.DeleteBook` → `BookMutations.DeleteAsync` → `Book`; **1: Book** |

The ledger's `Book` data node is present in each list. Graph edges alone do not prove
the effect: source `BooksController.cs:38-108`, read through `afs-read` at the source
pin, and target `BookMutations.cs:76-115` show the actual add, save, update and remove.
No material graph/code contradiction was found. This is not proof of deployed SQL
schema compatibility: the approved slice explicitly excludes a data snapshot.

## Rule and flow coverage

The source model's required/length/year annotations (`Book.cs:10-23`) and create,
edit and delete actions were inspected against target `Book.cs:5-20`, the two HTTP
function classes and `BookMutations.cs:12-132` at the acceptance commit. The
[Tier-A observations](../../characterization/adopt-book-writes/observations.md)
record 36 exchanges, including the follow-up reads. The following are inspected
cases in the passing verified test/spec run, not new local executions.

| Capability and rules | End-to-end evidence and classification |
|---|---|
| **create**: title/author required and ≤200/100, ISBN ≤13 and free-form, year 1800–2100 | Target annotations and shared validation match source rules. `book.create.yaml` cases 1, 4–9 and `BookMutationsTests.CreateAsync_InvalidFieldsRefusedWithoutPersisting` / `CreateAndUpdateAsync_ValidBoundariesPersistUnchanged` cover valid and invalid boundaries; invalid use-case test asserts no row. Preserved. |
| **create**: timestamp, generated id, default active, response and JSON errors | Source stamps local time and redirects; `CreateAsync` generates id and local timestamp then saves; POST returns 201, body and Location. Spec cases 1–3, 10 and `CreateAsync_GeneratesIdentityAndCreationDateAndPersistsFields`, `CreateBook_IgnoresServerFieldsAndUsesOmittedDefaults`, `CreateBook_InvalidJson_ReturnsProblemWithoutPersisting`, and `CreateBook_NonnumericYear_ReturnsFieldErrorWithoutPersisting` cover the effect and relevant responses. 302→201 and form errors→400 are ruled transformations (#21/#39). |
| **create**: optional JSON fields | Omitted/null are exercised, but the ledger claims *empty* becomes null and the case named empty actually sends null (`book.create.yaml:43-54`). #45 rules empty ISBN remains empty and empty year is a 400 field error. Neither outcome is established by that spec case. **Untested/incorrect characterization: #47.** Code suggests the ruled behavior, not an executed boundary proof. |
| **update**: five editable fields, server fields, response, missing id | Source validates first, loads and copies five fields; target validates before lookup and copies the same fields, leaving id/date alone. `book.update.yaml` cases 1, 2, 4 and 5 exercise response, missing id, validation order and GET after PUT; `UpdateAsync_ChangesEditableFieldsButPreservesIdentityAndCreationDate` checks stored values. 302→200 is ruled (#21). |
| **update**: required fields, lengths, ISBN, year, bad JSON | Same target annotations and shared validation as create. Update spec case 3 covers required, ISBN and year errors; title/author overlength are explicitly covered by SQL-backed `UpdateAsync_InvalidFieldsRefusedWithoutPersisting`, not the update HTTP spec. Case 6 covers malformed JSON; `EditBook_NonnumericYear_ReturnsFieldErrorWithoutChangingBook` covers #39 and unchanged data. |
| **update**: optional JSON fields | `EditBook_NullOptionalValuesAndActive_UpdatesBook` checks explicit null; the customer spec does not cover omitted/null/empty JSON boundary outcomes for update. #45 supplies the contract and #47 requires the missing cases and applicable rule reconciliation. **Untested: #47.** |
| **delete**: existing and missing | Source missing delete is a no-op redirect; target removes the found row and returns empty 204, or empty 404 when missing. `book.delete.yaml` cases 1–3 cover both responses and GET after deletion; `DeleteAsync_DeletesOnlyTheRequestedRowAndReturnsFalseWhenMissing` checks only the requested row is removed. Transformations ruled by #21 and #6. |

All three endpoints declare `AuthorizationLevel.Function` (inspected function attributes;
`CreateBook_RequiresFunctionAuthorization` and `BookMutation_RequiresFunctionAuthorization`).
Live enforcement is **not** proved by the local spec host and is explicitly deferred to
deployment by #19. The legacy tokenless form's observed 500 is not replayed per #38.
The legacy form pages themselves are outside this write slice, as its plan states.

## Independent assessment of verifier finding

`BookMutations.Validate` at `BookMutations.cs:117-130` accepts a dictionary of binding
errors and applies `JsonNamingPolicy.CamelCase`; both write HTTP adapters pass their
JSON binding errors into it before invoking the use case (`BooksCreateFunctions.cs:43-47`,
`BooksEditDeleteFunctions.cs:44-48`). This confirms the verifier's minor finding:
transport-specific error composition is coupled to the mutation validator. The profile
specifies clean architecture, although `target.architecture.adrs` is empty. Classify
this as **misplaced**, not a proven broken flow or failed business validation.
[#48](https://github.com/martins-vds/ai-factory-dotnet-adopt/issues/48) records the
follow-up for create and update; any refactor must retain combined error behavior and
validation-before-lookup.

## Gap disposition and human check

| Class | Ledger entries | Ticket | Finding |
|---|---|---|---|
| untested | book.create, book.update | [#47](https://github.com/martins-vds/ai-factory-dotnet-adopt/issues/47) | Correct the optional-field rule/spec and cover omitted, null and empty-string JSON outcomes. |
| misplaced | book.create, book.update | [#48](https://github.com/martins-vds/ai-factory-dotnet-adopt/issues/48) | Separate request binding/presentation errors from use-case validation without changing behavior. |

#45 is the operator's optional-fields decision, not a slice sign-off. The required
human flow check/sign-off has not been supplied. #47 requires a fresh acceptance run
after its characterization fix. A green run and this audit do not accept the slice.
