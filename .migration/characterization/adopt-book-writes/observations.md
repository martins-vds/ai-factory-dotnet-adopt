# Adopted book writes — recording preparation

## Status

The tier-A recording has not yet been made. The operator must dispatch the recorder on this branch using
`.migration/characterization/requests/adopt-book-writes.yaml`. No outcomes below are observations from that
request. After the recording is committed, compare each exchange with its prediction, investigate differences,
and write the customer spec from the recording and the approved rulings.

## Legacy test inventory

The pinned repository has no tests targeting the `shared-legacy-app` MVC 5 controller. Its relevant
`tests/BookCatalog.Tests` project instead references the modernized example
(`tests/BookCatalog.Tests/BookCatalog.Tests.csproj:24-26`). These tests are inventory, not observations of the
pinned MVC app:

- `Invalid_input_does_not_create_a_record` covers empty title and author and years 1799 and 2101; the modernized
  app returns 200 and retains seven books (`tests/BookCatalog.Tests/BehaviorTests.cs:43-58`).
- `Long_title_is_rejected_by_server_validation` covers 201 characters and a maximum-length message
  (`BehaviorTests.cs:60-68`).
- `Writes_require_an_antiforgery_token` expects 400 for tokenless create, edit and delete in the modernized app
  (`BehaviorTests.cs:70-80`); that is not evidence of the MVC 5 status.
- `Crud_preserves_creation_time_and_persists_across_hosts` covers redirects, edits including an inactive book,
  unchanged creation time, persistence and deletion (`BehaviorTests.cs:82-121`).
- `Missing_records_return_404` covers the missing edit and delete **GET** forms, not missing POST delete
  (`BehaviorTests.cs:123-132`).
- `Imported_record_keeps_identity_nulls_and_full_creation_timestamp_when_edited` covers identity, nullable
  fields and creation timestamp during an edit (`BehaviorTests.cs:134-167`).

## Predictions to compare with the recording

The source is pinned at `b5a660551c75405a0a1e5ac7e7cdc06379b429c8`.

- Valid creates stamp `DateTime.Now`, save, and redirect; invalid model input re-renders the form without saving
  (`shared-legacy-app/src/BookCatalog.Web/Controllers/BooksController.cs:38-51`). Title and author are required
  and limited to 200 and 100 characters; ISBN is optional and limited to 13; year is optional and ranges from
  1800 to 2100 (`shared-legacy-app/src/BookCatalog.Web/Models/Book.cs:10-23`).
- A valid edit looks up the submitted id, copies the five editable fields, preserves the existing creation
  timestamp and redirects; a missing id returns 404. Invalid input returns the form before the lookup
  (`BooksController.cs:63-85`).
- Deleting an existing id removes it and redirects. A missing id is a no-op followed by the same redirect
  (`BooksController.cs:97-108`).
- All three POST actions require an anti-forgery token (`BooksController.cs:38-40,63-65,97-99`). The first
  requested exchange intentionally omits it; issue #21 reports a legacy 500, but that status remains unconfirmed
  by this branch's recording.

The scenario starts with the seven source seed books (`ApplicationDbContext.cs:28-41`). It expects the first
created book to have id 8; verify that assumption against `list-after-create` before relying on
`details-after-create`. Later requests modify seeded id 1 and delete seeded id 2. A `form_from` fetch includes
hidden inputs in addition to the stated form. In particular, the create form's checkbox may supply a hidden
`IsActive=false`; `create-optional-fields-missing` does not independently prove a completely absent checkbox
field. The missing edit and delete POSTs acquire their token from the create form because their own missing-id
forms return 404. The submitted id overrides any same-named hidden input.

## Approved divergences

- Ruling `martins-vds/ai-factory-dotnet-adopt#20` preserves arbitrary short ISBN text.
- Ruling `martins-vds/ai-factory-dotnet-adopt#21` specifies JSON write routes, validation, responses and no
  anti-forgery on the target. Its 201/200/204 successes and 400 validation responses differ from legacy form
  redirects and form redisplays; they must not be presented as recorded legacy responses.
- Ruling `martins-vds/ai-factory-dotnet-adopt#6` changes missing DELETE to an empty-body 404.
- Ruling `martins-vds/ai-factory-dotnet-adopt#19` defers live function-key enforcement to a deployment slice.
