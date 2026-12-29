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
5. **ABW-306 — Tighten adopted writes ProblemDetails spec** (blocked by ABW-301): add cases for
   wrongly typed `title`, `author`, `isbn` and `isActive` on create and update, the
   `Book validation failed.` ProblemDetails title, and `application/problem+json` on each Create
   and EditDelete refusal route. Assert the responses ruled by #21 and #39; see #71 and issue #77.
6. **AFA-401 — Final bidirectional API migration audit** (blocked by ABR-304, ABW-304 and
   ABW-306): the whole-migration final audit below, not another writes-slice gate-7 audit. It is
   recorded here to reuse the existing ticket plan, not to expand this slice's capabilities.

## Draft ticket: AFA-401 — Final bidirectional API migration audit

**Role:** `afs-auditor`, ticket `AFA-401`

### Parent

martins-vds/ai-factory-dotnet-adopt#9

### What to build

Independently verify the whole API-only migration in both directions and write the final A–G
report. This is final verification, not the ABR-304 or ABW-304 slice gate-7 audit.

### Acceptance criteria

- [ ] Confirm the source graph is fresh for the pinned source SHA; check the source graph gate.
  Audit a fresh gated target graph for the exact audited commit, following the Auditor procedure.
- [ ] Sweep top-down from every source screen, route and workflow and bottom-up from every non-UI
  capability. Re-prove the five Book API capabilities against code, graphs and verified evidence;
  investigate suspected graph gaps in code. Account for approved divergences and exclusions,
  rather than silently treating UI delivery as complete.
- [ ] Apply the API-only destination in #67 and #68: legacy UI delivery, deployment and live
  function-key enforcement, and production data/cutover are excluded. Do not expand the destination.
- [ ] Use the durable Actions acceptance procedure to verify service-backed evidence for the
  audited execution inputs, including the final ABW-306 spec. A prior slice acceptance alone is
  not evidence for changed inputs. If a matching complete run is unavailable, hand off; do not
  substitute mocks, partial results or a green workflow conclusion for verified artifacts.
  Run only services-free checks locally; the Auditor runs no tests in its own session.
- [ ] Account for the operator's #71 spec-mutation follow-up and its result; report missing or
  unresolved evidence honestly. Do not run service-backed mutation in the Auditor session.
- [ ] Classify and file each actual gap with its fix's `AFS-SCOPE` paths and dependencies. Write
  `.migration/evidence/final/report.md` with exactly sections A–G from final-verification.md,
  citing inspected or verified evidence and the audited commit.
- [ ] Commit the final Auditor return with `scope: final`, report, checked count, gaps, graph
  inconsistencies and an evidence-supported verdict. Do not edit code, tests, specs or ledger.

### Blocked by

- ABR-304 — read slice acceptance.
- ABW-304 — write slice acceptance.
- ABW-306 — #77 must finish and its spec changes must be merged; #80 is only a blocked handoff.

The orchestrator must arrange any matching fresh service-backed acceptance evidence and the #71
spec-mutation report after ABW-306; these are prerequisites to a supported final verdict, not
local Auditor tests. Missing evidence is a blocker, not an assumed pass.

### Scope

AFS-SCOPE: .migration/evidence/final/report.md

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
