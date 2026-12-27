# Missing-book deletion is a successful no-op in the legacy flow

## Question
When a delete request names a missing book, the legacy action silently skips removal and redirects to the list, while the adopted DELETE endpoint reports 404. Preserve, fix, or something else?

## Evidence
- Source: `endpoint:shared-legacy-app/src/BookCatalog.Web/Controllers/BooksController.cs:POST /Books/Delete/{id}`; `shared-legacy-app/src/BookCatalog.Web/Controllers/BooksController.cs:99-108` at `b5a660551c75405a0a1e5ac7e7cdc06379b429c8`.
- Characterization: Source-only inspection predicts missing `id` → no `Remove`/`SaveChanges` call → redirect to `Index`; the adopted target graph describes DELETE as 204 or 404. Runtime characterization has not yet been performed.
- Why it looks wrong: The legacy flow hides absence as success, whereas the adopted REST endpoint distinguishes it as not-found; the expected contract for this boundary needs a human decision.

## Impact
- Ledger capabilities: `book.delete`
- Blocks: No downstream adoption-verification ticket is issued yet; this draft does not block Analyst ticket `martins-vds/ai-factory-dotnet-adopt#5`.

## Options
1. Preserve exactly (target reproduces the quirk; a test pins it)
2. Fix (target diverges; the divergence is recorded in the ledger with this ticket as approval)
3. Other
