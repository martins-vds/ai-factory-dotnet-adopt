# Legacy write without an anti-forgery token returns a server error

## Question
Should the legacy server error for a tokenless write be preserved, fixed, or handled another way?

## Evidence
- Source: `shared-legacy-app/src/BookCatalog.Web/Controllers/BooksController.cs:38-40,63-65,97-99` requires an
  anti-forgery token on all three write actions at pinned commit `b5a660551c75405a0a1e5ac7e7cdc06379b429c8`.
- Characterization: `martins-vds/ai-factory-dotnet-adopt#21` reports a legacy 500 page for a missing token.
  The `create-without-antiforgery` exchange in `.migration/characterization/requests/adopt-book-writes.yaml`
  requests confirmation; its recording is not yet available.
- Why it looks wrong: a rejected unauthenticated form submission is reported as an internal server error.

## Impact
- Ledger capabilities: book.create, book.update, book.delete
- Blocks: martins-vds/ai-factory-dotnet-adopt#32

## Options
1. Preserve the legacy error.
2. Fix the response, recording the approved divergence.
3. Other.
