# ADR-020 — Adopt Uncertain Execution Outcome Handling

| Field | Value |
| --- | --- |
| ID | ADR-020 |
| Status | Accepted (Phase 3.1–3.14 architecture choice) |
| Date | 2026-12-27 (consolidation date) |
| Target | MVP v1.0.0 |
| Owner | Project developer |

## Context

A worker can finish an external side effect but crash before persisting the result, or ignore cooperative cancellation. Lease expiry and fencing cannot establish that the effect did not occur.

## Considered alternatives

- Automatically retry every expired lease: risk of duplicate non-idempotent effects.
- Mark any timeout or abandoned job Failed: may misrepresent outcome.
- Durably contain uncertain work and only recover if safety is established.

## Decision

Represent unresolved outcomes as non-terminal RecoveryRequired at architecture level. Persist sanitized diagnostics and preserve prior attempt; fence stale ownership. No ordinary consumer may start unsafe retry, finalize unknown success/failure or allow unsafe overlap. Safe repetition requires evidence or an applicable idempotency guarantee covering side effects and concurrent behavior. Trusted confirmed outcome may allow safe settlement under a defined policy; MVP may leave unresolved work contained and visible, with no general manual recovery UI. Exact state/ownership/evidence protocol is detailed design.

## Consequences

**Benefits**

- Prevents false terminal reporting and unsafe automatic repetition.
- Honest failure history and protection against unsafe recurring overlap.

**Trade-offs**

- Some executions cannot be automatically completed and may need later reconciliation.
- Release-blocking safety rules must be explicitly designed/tested; cannot claim all failures automatically recover.

## Traceability

FR-REL-001/009/010, BR-EXE-009/010, BR-REL-008, BR-SCH-009, TE-REL-005/006, TE-EXE-004; GAP-004. See the [SRS](../02-software-requirements-specification.md), [RTM](../04-requirements-traceability-matrix.md) and [Software Architecture Document](../05-software-architecture-document.md). These anchors are rationale links, not verified criteria.

## Implementation and verification follow-up

Define transactional containment and permitted exits, current ownership guards and history surface. Test crash-after-effect, stale owner, ignored cancellation, exhausted budget and skipped unsafe overlap.

**Implementation status:** Not Started. **Verification status:** Not Verified. Architecture acceptance does not close unresolved implementation-level design or release gates.
