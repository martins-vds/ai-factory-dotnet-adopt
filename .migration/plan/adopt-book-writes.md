# Draft: adopt book writes

**Approval required; do not publish tickets.** This slice adopts the existing create, edit and
delete functions. Its source anchors are the three POST actions; its target anchors are POST,
PUT and DELETE `/api/books`. It owns `book.create`, `book.update` and `book.delete`. Legacy GET
Create/Edit/Delete forms are deferred by martins-vds/ai-factory-dotnet-target#89 and are not
planned here.

## Tickets

1. **ABW-301 — Characterize book writes** (no blockers): characterize source behavior at the
   best available tier and author the independent customer spec. Cover validation, editable
   fields, timestamps, persistence, missing ids and authorized API divergences. Use the scoped
   characterization test and recording directories for tier-B seam work; hand off if a needed
   shared profile or harness file is outside the ticket.
2. **ABW-302 — Verify adopted book writes** (blocked by ABW-301 and ABR-303): **mode: adopt**.
   Run the spec, existing tests and gates against the existing whole files; fix only failures in
   scoped files, never rebuild the feature. Check the ported schema against the inventoried
   `Book` table; report unsupported schema changes as findings. Record ledger evidence and the
   approved delete divergence.
3. **ABW-303 — Independently verify adopted writes** (blocked by ABW-302): rerun gates and
   independently review the evidence and spec; strengthen scoped tests if needed.
4. **ABW-304 — Accept adopted writes** (blocked by ABW-303): run slice acceptance including graph
   ownership, full mutation, independent capability coverage and human sign-off.
5. **ABW-306 — Tighten adopted writes ProblemDetails spec** (blocked by ABW-301; unblock ABW-302):
   add customer spec cases for the wrongly typed `title`, `author`, `isbn` and `isActive` fields on
   create and update, the `Book validation failed.` ProblemDetails title, and
   `application/problem+json` on create and edit/delete refusals. This closes
   martins-vds/ai-factory-dotnet-adopt#71.

## Boundaries and decisions

- The human ruled **Fix** on martins-vds/ai-factory-dotnet-adopt#6: DELETE of a missing book is
  404 with an empty body, not the legacy redirect. Characterize legacy separately and verify
  the approved API outcome; the adopted code is reported to already implement it.
- The write JSON contract is martins-vds/ai-factory-dotnet-target#89; ISBN is #75 and function
  keys are #51. These are starting decisions, not proof the adopted implementation conforms.
- ABW-302 waits for ABR-303 only because they share whole-file scope (model, context, HTTP tests
  and SQL test helper). The two Characterizers can run independently. Source CRAP peaks at 12,
  below 30; no hot-spot design ticket. Three related writes share one mutation service and are
  grouped to avoid splitting whole files; reassess size against the 0.45 working budget at approval.
- **Data ruling (#11):** no snapshot, mapping, loader or data migration is authorized for this
  slice. The Migrator checks the ported schema against the inventoried `Book` table and reports
  unsupported schema changes as findings.

`builds` in the machine-readable plan records ownership of the **existing** anchors for the
harness; it does not authorize building or replacing the adopted endpoints.
