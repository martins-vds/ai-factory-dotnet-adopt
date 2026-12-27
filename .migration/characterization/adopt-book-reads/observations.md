# Adopted book reads — characterization

## Setup and tier

- Tier A recording from source commit `b5a660551c75405a0a1e5ac7e7cdc06379b429c8` was captured on `windows-latest` by the merged `afs-record` workflow (recording PR #24, Actions run 52158369439).
- The committed recording `.migration/characterization/adopt-book-reads.json` contains four real HTTP exchanges against the pinned MVC 5 app and SQL Server LocalDB. The earlier tier-B source-seam tests remain supplemental controller evidence; tier A is the best available characterization tier.
- The target replay uses the independent `.migration/spec` reset's `default` state; source record IDs and target record IDs differ, so each recorded request maps to the corresponding target reset record.

## Legacy test inventory

The pinned repository has no tests targeting `shared-legacy-app`'s MVC 5 controller. Its relevant existing test project is `tests/BookCatalog.Tests`, which references `examples/modernized/src/BookCatalog.Web/BookCatalog.Web.csproj` (`tests/BookCatalog.Tests/BookCatalog.Tests.csproj:24-26`).

- `BehaviorTests.Index_filters_inactive_books_sorts_titles_and_shows_user_agent` (`tests/BookCatalog.Tests/BehaviorTests.cs:27-41`) expects six visible rows, title-sorted, excludes “The Matrix”, and displays the request User-Agent.
- `BehaviorTests.Missing_records_return_404` (`tests/BookCatalog.Tests/BehaviorTests.cs:123-132`) includes `Details` with id `2147483647` and expects 404.
- `BehaviorTests.Imported_record_keeps_identity_nulls_and_full_creation_timestamp_when_edited` (`tests/BookCatalog.Tests/BehaviorTests.cs:134-167`) expects the inactive imported book to be absent from the list and present on details, with its identity, null fields, and creation timestamp preserved through an edit.

These are useful repository test inventory, not observations of the pinned MVC 5 source: their project reference is the modernized example.

## Tier-A source observations and predictions

| Capability / case | Observed from the pinned source recording | Prediction from source | Result |
|---|---|---|---|
| `book.list-active`, active list | `GET /Books` returned 200 HTML with six active seeded books in order: “Clean Code”, “Design Patterns: Elements of Reusable OO Software”, “Jurassic Park”, “The Hitchhiker's Guide to the Galaxy”, “The Lord of the Rings”, and “The Pragmatic Programmer”. The inactive “The Matrix: The Shooting Script” was excluded. | The source `Where(IsActive).OrderBy(Title)` predicts active-only title ordering (`shared-legacy-app/src/BookCatalog.Web/Controllers/BooksController.cs:13-21`). | Match |
| `book.read`, active detail | `GET /Books/Details/1` returned 200 HTML for “The Hitchhiker's Guide to the Galaxy” by Douglas Adams, ISBN `9780345391803`, year 1979, active, added March 15, 2001. | `Find(id)` without an active filter predicts details for the existing id (`BooksController.cs:23-30`). | Match |
| `book.read`, inactive detail | `GET /Books/Details/7` returned 200 HTML for “The Matrix: The Shooting Script” by Andy & Larry Wachowski, ISBN `9781557044488`, year 2001, marked inactive, added November 06, 2001. | `Find(id)` without an active filter predicts an inactive record is still returned (`BooksController.cs:23-30`). | Match |
| `book.read`, missing detail | `GET /Books/Details/2147483647` returned 404 HTML (IIS 10 detailed error page). | A missing `Find(id)` result predicts `HttpNotFound()` (`BooksController.cs:23-29`). | Match |

All four recorded statuses and outcomes match the source predictions. The responses are HTML; they do not supply a legacy JSON oracle. The target replay therefore compares status and ignores body text while separate assertions enforce the approved JSON response from ruling #17.

## Approved divergences and evidence gaps

- The MVC actions return HTML views, not JSON. Expected API field names, nullable fields, `createdDate`, the empty array for an empty list, and an empty-body 404 come from the closed JSON ruling `martins-vds/ai-factory-dotnet-adopt#17`, not from the legacy recordings.
- The source query orders by `Title` only (`BooksController.cs:15`). This seam uses in-memory LINQ, so it does not observe SQL Server ordering or tie behavior. The corrected ruling `martins-vds/ai-factory-dotnet-adopt#18` specifies default `SQL_Latin1_General_CP1_CI_AS` collation (case-insensitive, accent-sensitive) and permits an ascending `Id` tie-break where the legacy order is undefined.
- The adopted Functions triggers declare `AuthorizationLevel.Function`, but this session has no real Azure Functions host/environment that enforces keys. The existing metadata assertion and local host do not establish real-host key enforcement; ruling `martins-vds/ai-factory-dotnet-adopt#19` leaves this review-only and defers live enforcement to a deployment slice. No key material was used or recorded.
- The default spec reset seeds five active and one inactive book. The operator directs in `martins-vds/ai-factory-dotnet-adopt#12` that the empty-list outcome be proved by the adopted SQL-backed tests instead of a spec case; the JSON empty-array contract is ruling #17.
- The controller has no custom error handling around database access; database failures were not induced by the in-memory stand-in. The characterized error outcome is the missing-record 404 only.

## Run evidence

- Tier-A recording artifact: `.migration/characterization/adopt-book-reads.json`; captured by Actions run 52158369439.
- Tier-B supplemental seam suite: `tests/BookCatalog.Characterization.Reads/BookReadCharacterizationTests.cs`, 4/4 passed; see `.migration/evidence/runs/ABR-301.md`.
- Adopted target replay: five cases, 5 passed and 0 failed; result is recorded in `.migration/evidence/runs/ABR-301.md`.
