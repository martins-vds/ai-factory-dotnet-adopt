# Draft: adopt book reads

**Approval required; do not publish tickets.** This slice adopts the existing list and details
functions, not a new implementation. The slice anchors `GET /Books` and `GET /Books/Details/{id}`
to `GET /api/books` and `GET /api/books/{id}`. It owns `book.list-active` and `book.read`.
The adopted implementation remains unverified until the tickets and acceptance finish.

## Tickets

1. **ABR-301 — Characterize book reads** (no blockers): characterize at the best available tier
   and author the independent customer spec. Cover active-only ordering, inactive details, missing
   records, and the approved JSON and SQL collation rulings; cite the legacy observations and
   distinguish approved API divergences. Include real-host function-key evidence where applicable.
   Use the scoped characterization test and recording directories for tier-B seam work; if a
   necessary shared profile or harness file is outside the ticket, hand off for scope approval.
2. **ABR-302 — Verify adopted book reads** (blocked by ABR-301): **mode: adopt**. Run the spec,
   existing tests and gates against the existing whole files; fix only failures in scoped files,
   never rebuild the feature. Run data reconciliation for the Book data path once the operator
   resolves the snapshot/mapping question below. Record the results and ledger evidence.
3. **ABR-303 — Independently verify adopted reads** (blocked by ABR-302): rerun the gates and
   review the evidence and spec independently; strengthen scoped tests if needed.
4. **ABR-304 — Accept adopted reads** (blocked by ABR-303): run slice acceptance including graph
   ownership, full mutation, reconciliation, independent capability coverage and human sign-off;
   record the outcome. Do not equate a green PR with acceptance.

## Boundaries and decisions

- Read JSON: martins-vds/ai-factory-dotnet-target#23; ordering:
  martins-vds/ai-factory-dotnet-target#24 (including its collation correction). Function-key
  ruling: martins-vds/ai-factory-dotnet-target#51; check its applicability, not merely metadata.
- Shared model, context, HTTP tests and SQL test helper are scoped to both read and write slices;
  ABW-302 waits for ABR-303 to prevent concurrent changes. No acceptance dependency is implied.
- Source CRAP peaks at 12, below the profile threshold 30; no hot-spot design ticket. Scope is
  two related endpoints and their whole files for the 0.45 working budget.
- **Operator question:** adoption requires reconciliation for a data-reading capability, but the
  profile names only a snapshot owner, not snapshot commands, a mapping, loader or export, and the
  prior read ruling excludes data migration. What approved snapshot, mapping and reconciliation
  procedure applies here? Do not invent a pipeline or treat the spec reset fixture as a snapshot.
  Until resolved, reconciliation and acceptance remain blocked.
- Other inventoried files not claimed by a ticket remain unmeasured; the operator must assign them
  or rule them out before adoption as a whole can be done.

`builds` in the machine-readable plan records ownership of the **existing** anchors for the
harness; it does not authorize building or replacing the adopted endpoints.
