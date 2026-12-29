# Final API migration audit

## A. Graph refresh

The audited execution commit is `60b333576baf0d523141f2e43308545f17cc428d`;
the pinned source is `b5a660551c75405a0a1e5ac7e7cdc06379b429c8`.
In this session `check_graph_fresh.py --require source` passed and
`graph_gate.py --side source` passed: 107 nodes, 135 edges and 15/15
page/endpoint nodes reaching data. The source snapshot matches the source
checkout and lock. The committed target graph is stale and was not used.

The target graph inspected here is from the independently verified
[acceptance run 52585156152, attempt 1](https://github.com/martins-vds/ai-factory-dotnet-adopt/actions/runs/52585156152),
at the audited commit, not the committed target graph. Its
[`graph-check.md`](https://github.com/martins-vds/ai-factory-dotnet-adopt/blob/afs/acceptance/52585156152-1/graph/target/full/graph-check.md)
records 84 nodes, 119 edges, five owned endpoints, and 5/5 reaching `Book`.
Every listed shortest path reaches one data node, `Book`. The update and
delete nodes have both read and write edges to `Book`; their shortest paths
show only the read edge. `BookMutations.cs` confirms the saves and deletion.
No code/graph inconsistency affecting the audit was found.

## B. Top-down findings

The source graph and `shared-legacy-app/src/BookCatalog.Web/Controllers/BooksController.cs:13-108`,
`App_Start/RouteConfig.cs:12-16`, and all five `Views/Books/*.cshtml` were
inspected at the pinned source. The root route, `/Books` and `/Books/Index`
lead to the list; details, create, edit and delete have the corresponding
GET pages, and create, edit and delete have POST actions. These are all ten
source graph endpoint nodes and five page nodes.

| Source screen or route | In-scope behavior and disposition |
|---|---|
| Index, including `/`, `/Books`, `/Books/Index` | Active-only title-ordered list maps to `GET /api/books`. The empty state and links, row presentation, displayed current time and User-Agent banner are UI, not delivered by the API. |
| Details GET | Record lookup, including inactive records and missing-id 404, maps to `GET /api/books/{id}`. The HTML fields, formatting and navigation are not delivered. |
| Create GET and POST | The form is not delivered; validated creation maps to `POST /api/books`, with JSON 201 and `Location` instead of an MVC redirect. |
| Edit GET and POST | The prefilled form is not delivered; lookup and validated update map to `GET` and `PUT /api/books/{id}`, with JSON 200 instead of a redirect. |
| Delete GET and POST | The confirmation page is not delivered; deletion maps to `DELETE /api/books/{id}`, with 204 instead of a redirect. A missing delete returns 404 rather than the legacy no-op redirect (#6). |

The form controls, validation displays, confirmation, navigation and
anti-forgery tokens therefore are **not** claimed as delivered UI. #17 and
#21 approve the JSON boundary; #38 rules out carrying over the legacy
tokenless-form 500. The operator's [API-only decision #68](https://github.com/martins-vds/ai-factory-dotnet-adopt/issues/68#issuecomment-8166715779)
and decision map #67 exclude delivery of the legacy UI.

## C. Bottom-up findings

The source domain graph has five Book workflows plus application startup.
`Global.asax.cs:14-31` creates a data directory, initializes the EF6
database, seeds samples when empty and registers MVC configuration;
`Models/ApplicationDbContext.cs:21-42` confirms the initializer and seed.
The target `Program.cs` instead configures the Functions host, SQL Server
context and query/mutation services; it neither creates nor seeds the
database. MVC startup and sample-data initialization are not claimed
preserved. The approved destination adopts the five APIs, not legacy UI,
deployment, or production data/cutover (#67, #68, #11). The target assumes
a separately provisioned database; the source's initializer is not a data
migration and the test reset is not production reconciliation.

The source application inventory contains the Book controller, model,
database context, MVC configuration and views; no separate background job,
queue or external integration was identified. The in-scope database
integration is EF Core/SQL Server through `BookCatalogDbContext` and
`Program.cs`. All five HTTP triggers declare `AuthorizationLevel.Function`.
That configuration is in scope; deployment and proof of live key
enforcement are excluded (#19, #68). `DateTime.Now` is used for creation
in both implementations; deployed time-zone equivalence is not established.
No deployed DDL, production data reconciliation, deployment or cutover
is established by this audit.

## D. Capability coverage

The target implementation and final ABW-306 spec inputs were checked against
the verified run, not against the older slice runs. Its unchanged machine
result is [52585156152-1.json](../acceptance-runs/52585156152-1.json);
the original gate rows are in [AFA-401.md](../runs/AFA-401.md). The run
used real SQL Server, passed 103 tests with none skipped, and passed all 38
customer-spec cases, including eight added wrong-type cases. CRAP reported
eight files, zero over threshold, although `ReadAsync` had N/A coverage.
Full test mutation reported 87 killed, one survivor, score `0.989`, base
`all`, threshold `0.8`; the survivor is the non-serialized exception message.

| Ledger capability | Re-proved source-to-target path and passing evidence |
|---|---|
| `book.list-active` | `BooksController.Index` → `BooksFunctions.ListBooks` → `BookQueries.ListAsync` → `Book`: active filter, SQL CI/AS title collation and ID tie-break (#18); list spec cases 1–2 and SQL-backed empty-list test. |
| `book.read` | `Details` → `BooksFunctions.GetBook` → `BookQueries.FindAsync` → `Book`: active or inactive record and empty-body missing 404 (#17); read cases 1–3. |
| `book.create` | `Create` POST → `BooksCreateFunctions.CreateBook` → `BookMutations.CreateAsync` → `Book`: field validation, timestamp, persistence and ruled 201; create cases 1–16 and mutation tests. |
| `book.update` | `Edit` POST → `BooksEditDeleteFunctions.EditBook` → `BookMutations.UpdateAsync` → `Book`: validate before lookup, editable fields, preserved identity and creation time, missing 404; update cases 1–14 and mutation tests. |
| `book.delete` | `DeleteConfirmed` → `BooksEditDeleteFunctions.DeleteBook` → `BookMutations.DeleteAsync` → `Book`: remove existing, 204, and ruled missing 404; delete cases 1–3 and mutation tests. |

`Book.cs` and the source model carry the same required, length and year
constraints. Short arbitrary ISBNs are accepted (#20); omitted/null
optional fields and JSON empty strings follow #45; wrong types use the
field-specific ProblemDetails contract (#39). These are deliberate
transport rulings, not claims that MVC responses are identical.

For #71, the published [spec-mutation run 52553150533](https://github.com/martins-vds/ai-factory-dotnet-adopt/actions/runs/52553150533)
ran at `493fd1d2c8d13f188d89d92188bb8755ae1829b8`; `src`, tests and specs
are unchanged between it and the audited commit. Its
[log and survivor diffs](https://github.com/martins-vds/ai-factory-dotnet-adopt/tree/afs/spec-mutation/52553150533-1)
report 17 killed and three survived, score `0.850`: **20 of 33 generated
mutants were sampled**, not an exhaustive spec-mutation result. The
exception message is not serialized, and each `ContentTypes.Add` survivor
is bypassed by its `ProblemResult.ExecuteResultAsync`, which explicitly
sets the response content type. The final spec asserts the served title,
content type and wrong-field messages. This supports equivalence of those
three sampled survivors, not a claim about the 13 unrun mutants.

The five boundary gap classes were considered: no missing capability,
misplaced responsibility, broken flow, missing integration or untested
in-scope path was established by this sweep. This is not a claim that
every possible input combination is tested.

## E. Tickets created

None: no actual in-scope capability gap was established, so no fix
dependencies or sequencing are asserted. #71 remains open in the tracker;
its operator-requested post-ABW-306 report and the sample limitation are
accounted for above, not treated as an exhaustive mutation gate.

## F. Final gap list

No unresolved in-scope UI-fidelity, non-UI-fidelity, top-down, bottom-up,
graph-inconsistency or integration gap was established. UI delivery,
live deployed authorization and production data/cutover are excluded,
not silently counted as complete. The old committed target graph is stale;
the verified run-built graph is the evidence used instead. The source
startup seed and UI presentation are not implemented by this API.

## G. Assessment

**Complete for the approved five-capability API-only destination**, as of
`60b333576baf0d523141f2e43308545f17cc428d`, subject to normal review of
this report and not a deployment or cutover approval. The prior human
side-by-side checks cover the read and write flows: [read PR #29 review](https://github.com/martins-vds/ai-factory-dotnet-adopt/pull/29)
and [write #34 comment](https://github.com/martins-vds/ai-factory-dotnet-adopt/issues/34#issuecomment-8142102258).
Those checks predate the final spec additions; no separate human
side-by-side check of the new run's exchanges is claimed.

The acceptance artifact `afs-acceptance-60b333576baf0d523141f2e43308545f17cc428d-52585156152-1`
is retained by Actions for 30 days, until 2027-01-28 18:41:01 UTC; the
published evidence branch and committed machine result are linked above.
The verified run proves its recorded execution inputs and gates, not
production readiness or behavior beyond the exercised evidence.
