# Adopted book reads — characterization

## Setup and tier

- Tier B at source commit `b5a660551c75405a0a1e5ac7e7cdc06379b429c8`; the Linux session has no IIS Express, LocalDB, or .NET Framework 4.8 host.
- `tests/BookCatalog.Characterization.Reads/BookReadCharacterizationTests.cs` compiles the pinned controller and model from a writable `afs-source-copy`. MVC result/context and `ApplicationDbContext` are compile-only stand-ins; the context uses an in-memory collection.
- The stand-ins characterize controller decisions and returned models, not SQL Server collation, HTML rendering, a live database, or HTTP transport.

## Legacy test inventory

The pinned repository has no tests targeting `shared-legacy-app`'s MVC 5 controller. Its relevant existing test project is `tests/BookCatalog.Tests`, which references `examples/modernized/src/BookCatalog.Web/BookCatalog.Web.csproj` (`tests/BookCatalog.Tests/BookCatalog.Tests.csproj:24-26`).

- `BehaviorTests.Index_filters_inactive_books_sorts_titles_and_shows_user_agent` (`tests/BookCatalog.Tests/BehaviorTests.cs:27-41`) expects six visible rows, title-sorted, excludes “The Matrix”, and displays the request User-Agent.
- `BehaviorTests.Missing_records_return_404` (`tests/BookCatalog.Tests/BehaviorTests.cs:123-132`) includes `Details` with id `2147483647` and expects 404.
- `BehaviorTests.Imported_record_keeps_identity_nulls_and_full_creation_timestamp_when_edited` (`tests/BookCatalog.Tests/BehaviorTests.cs:134-167`) expects the inactive imported book to be absent from the list and present on details, with its identity, null fields, and creation timestamp preserved through an edit.

These are useful repository test inventory, not observations of the pinned MVC 5 source: their project reference is the modernized example.

## Source observations and predictions

| Capability / case | Observed from the pinned source at the tier-B seam | Prediction from source | Result |
|---|---|---|---|
| `book.list-active`, active and inactive records | With active titles “Zulu” and “Alpha” and inactive “Hidden”, `Index` returns a `ViewResult` whose model contains only the active books in title order. | `Where(b => b.IsActive).OrderBy(b => b.Title)` predicts the same two books and order (`shared-legacy-app/src/BookCatalog.Web/Controllers/BooksController.cs:13-21`). | Match |
| `book.list-active`, no active records | With only an inactive record, `Index` returns an empty list in its view model. | The active filter predicts zero rows (`BooksController.cs:15`). | Match |
| `book.read`, inactive record | `Details(7)` returns a `ViewResult` with the inactive record. | `Find(id)` with no `IsActive` filter predicts the record is returned (`BooksController.cs:23-30`). | Match |
| `book.read`, missing record | `Details(int.MaxValue)` returns `HttpNotFoundResult` (404). | A missing result from `Find(id)` predicts `HttpNotFound()` (`BooksController.cs:23-29`). | Match |

The characterization tests passed 4/4. The four predictions above match; no discrepancy was observed.

## Approved divergences and evidence gaps

- The MVC actions return HTML views, not JSON. Expected API field names, nullable fields, `createdDate`, the empty array for an empty list, and an empty-body 404 come from the closed JSON ruling `martins-vds/ai-factory-dotnet-adopt#17`, not from a legacy JSON recording.
- The source query orders by `Title` only (`BooksController.cs:15`). This seam uses in-memory LINQ, so it does not observe SQL Server ordering or tie behavior. The corrected ruling `martins-vds/ai-factory-dotnet-adopt#18` specifies default `SQL_Latin1_General_CP1_CI_AS` collation (case-insensitive, accent-sensitive) and permits an ascending `Id` tie-break where the legacy order is undefined.
- The adopted Functions triggers declare `AuthorizationLevel.Function`, but this session has no real Azure Functions host/environment that enforces keys. The existing metadata assertion and local host do not establish real-host key enforcement; ruling `martins-vds/ai-factory-dotnet-adopt#19` leaves this review-only and defers live enforcement to a deployment slice. No key material was used or recorded.
- The default spec reset seeds five active and one inactive book. The operator directs in `martins-vds/ai-factory-dotnet-adopt#12` that the empty-list outcome be proved by the adopted SQL-backed tests instead of a spec case; the JSON empty-array contract is ruling #17.
- The controller has no custom error handling around database access; database failures were not induced by the in-memory stand-in. The characterized error outcome is the missing-record 404 only.

## Run evidence

- `dotnet test tests/BookCatalog.Characterization.Reads/BookCatalog.Characterization.Reads.csproj --nologo -p:LegacySourceRoot=/tmp/abr-301-source`
- Run journal: `.migration/evidence/runs/ABR-301.md` (`characterization-tests`, exit 0, 4 passed).
