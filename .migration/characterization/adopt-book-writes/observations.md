# Adopted book writes — characterization

## Setup and tier

- Tier-A recording `.migration/characterization/adopt-book-writes.json` contains 36 HTTP exchanges captured on
  the Windows runner at source SHA `b5a660551c75405a0a1e5ac7e7cdc06379b429c8` on 2026-12-27.
- The exchanges run in order against one freshly seeded MVC 5 app and database. Writes earlier in the scenario
  explain later records: the first successful create is id 8, the edit changes seeded id 1, and the delete
  removes seeded id 2.
- The append-only recording check and the per-exchange source-SHA/status matrix passed; see
  `.migration/evidence/runs/ABW-301.md`.

## Legacy test inventory

The pinned repository has no tests targeting the `shared-legacy-app` MVC 5 controller. Its relevant
`tests/BookCatalog.Tests` project instead references the modernized example
(`tests/BookCatalog.Tests/BookCatalog.Tests.csproj:24-26`). These tests are inventory, not observations of the
pinned MVC app:

- `Invalid_input_does_not_create_a_record` covers empty title and author and years 1799 and 2101
  (`tests/BookCatalog.Tests/BehaviorTests.cs:43-58`).
- `Long_title_is_rejected_by_server_validation` covers a 201-character title
  (`BehaviorTests.cs:60-68`).
- `Writes_require_an_antiforgery_token` expects 400 in the source repository's separate modernized MVC example
  (`BehaviorTests.cs:70-80`, project reference `BookCatalog.Tests.csproj:24-26`). It is not a test of this
  repository's adopted target. The pinned legacy MVC app's tokenless POST is observed as 500; ruling
  `martins-vds/ai-factory-dotnet-adopt#38` says that status is not carried into the JSON API and the target
  asserts no status for the tokenless-form scenario.
- `Crud_preserves_creation_time_and_persists_across_hosts` covers redirects, edits, unchanged creation time,
  persistence and deletion (`BehaviorTests.cs:82-121`).
- `Missing_records_return_404` covers missing edit and delete **GET** forms, not missing POST delete
  (`BehaviorTests.cs:123-132`).
- `Imported_record_keeps_identity_nulls_and_full_creation_timestamp_when_edited` covers identity, nullable
  fields and creation timestamp during an edit (`BehaviorTests.cs:134-167`).

## Observed versus predicted

The source predictions follow `shared-legacy-app/src/BookCatalog.Web/Controllers/BooksController.cs:38-108`
and the model annotations at `shared-legacy-app/src/BookCatalog.Web/Models/Book.cs:10-28`.
Every recorded outcome matched those predictions (36 matches, 0 differences).

| Recording exchanges | Observed result | Source prediction |
|---|---|---|
| `create-without-antiforgery` | 500; response names the missing `__RequestVerificationToken` cookie and contains `HttpAntiForgeryException` details. | The POST anti-forgery filter rejects a tokenless request before the action runs. |
| `create-short-isbn` | 302 to `/`; ISBN `X` was accepted. `list-after-create` and `details-after-create` return 200 and show the inserted “Recorded write book” (id 8), author, ISBN and year. | A valid model is saved and redirected; the follow-up pages show the saved row. |
| `create-missing-title`, `create-empty-title` | 200 form response with “The Title field is required.” | Required validation fails before saving and the form is rendered again. |
| `create-missing-author`, `create-empty-author` | 200 form response with “The Author field is required.” | Required validation fails before saving and the form is rendered again. |
| `create-title-199`, `create-title-200` | 302 to `/`. | Titles through 200 characters pass validation. |
| `create-title-201` | 200 form response with “The field Title must be a string with a maximum length of 200.” | A title over 200 characters fails validation. |
| `create-author-99`, `create-author-100` | 302 to `/`. | Authors through 100 characters pass validation. |
| `create-author-101` | 200 form response with “The field Author must be a string with a maximum length of 100.” | An author over 100 characters fails validation. |
| `create-isbn-12`, `create-isbn-13` | 302 to `/`; `X` in the earlier create also passed. | Optional ISBN text through 13 characters is accepted without format validation. |
| `create-isbn-14` | 200 form response with “The field ISBN must be a string with a maximum length of 13.” | ISBN over 13 characters fails validation. |
| `create-optional-fields-empty`, `create-optional-fields-missing` | 302 to `/`; empty or omitted optional fields did not reject the create. | Optional ISBN and year bind as empty/null; omitted checkbox binds false. |
| `list-after-optional-fields` | 200; confirms the scenario continued to list after the successful optional-field creates. | Saved valid creates remain visible through the list action. |
| `create-year-1799`, `create-year-2101` | 200 form responses with “The field Published Year must be between 1800 and 2100.” | Years outside the inclusive range fail validation. |
| `create-year-1800`, `create-year-1801`, `create-year-2099`, `create-year-2100` | 302 to `/`. | Years within the inclusive range pass validation. |
| `create-year-nonnumeric` | 200 form response with “The value 'not-a-year' is not valid for Published Year.” | MVC model binding reports the invalid integer field and returns the form. |
| `edit-existing` | 302 to `/`. `details-after-edit` returns 200 with the new title, author, ISBN, year and inactive state; Date Added remains March 15, 2001. | The existing id is found, the five editable fields are copied and creation date is untouched. |
| `edit-invalid` | 200 form response with “The Title field is required.” `details-after-invalid-edit` remains 200 and still shows the previously edited book. | Invalid model state prevents the lookup/save and leaves the stored row unchanged. |
| `edit-missing` | 404 for a valid edit of a missing id. | A valid model passes validation, then the missing-id lookup returns not found. |
| `edit-missing-invalid` | 200 form response with “The Title field is required.” | Model-state validation precedes the missing-id lookup. |
| `delete-existing` | 302 to `/`; `details-after-delete` returns 404 for id 2. | A found row is deleted and the action redirects. |
| `delete-missing` | 302 to `/` with the same redirect as the existing-id delete. | A missing row is a no-op, followed by the redirect. |

## Approved divergences and findings

- Ruling `martins-vds/ai-factory-dotnet-adopt#20` preserves arbitrary short ISBN text. `book.create` pins the
  accepted `X` value; the source recording also shows it accepted.
- Ruling `martins-vds/ai-factory-dotnet-adopt#21` defines the JSON routes and contract. The source's 302 success
  redirects become create 201 with `Location` and a book body, update 200 with a book body, and delete 204 with
  an empty body. Invalid form redisplays (200) become 400 validation-problem JSON.
- Ruling `martins-vds/ai-factory-dotnet-adopt#38` determines the tokenless-write behavior: the recorded legacy
  500 is not carried over, and the target asserts no status for this scenario. The recording is evidence only;
  no spec case replays `create-without-antiforgery`. The separate source-repository `BehaviorTests` result of
  400 does not describe this repository's adopted target.
- Ruling `martins-vds/ai-factory-dotnet-adopt#6` changes missing DELETE from the recorded 302 no-op redirect
  to 404 with an empty body.
- Ruling `martins-vds/ai-factory-dotnet-adopt#19` requires function authorization on the adopted triggers but
  defers live key enforcement to deployment. The local spec host does not prove key enforcement.
- The recording proves the source's nonnumeric-year message. Ruling `martins-vds/ai-factory-dotnet-adopt#39`
  requires a wrongly typed field in well-formed JSON to return a validation problem with the legacy
  model-binding field message. CI run 52179884618 observed a generic invalid-JSON problem instead; the
  `book.create` ledger records this divergence for ABW-302 to fix.

## Customer spec

The three spec files under `.migration/spec/adopt-book-writes/` replay source exchanges where the recorded
input maps directly to JSON (for example omitted optional fields and the delete routes). For form payloads
whose text-encoded checkbox/year values are not JSON booleans/integers, cases send equivalent typed JSON from
the recorded fields and cite the recording plus ruling #21. The update effect case replays the recorded
post-update Details response after creating and editing a target book through its public API.
