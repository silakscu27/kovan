# ADR-010 — Implement Atomic Execution Claiming

| Field | Value |
| --- | --- |
| ID | ADR-010 |
| Status | Accepted (Phase 3.1–3.14 architecture choice) |
| Date | 2026-12-27 (consolidation date) |
| Target | MVP v1.0.0 |
| Owner | Project developer |

## Context

Multiple workers may receive the same logical work concurrently or receive stale retry notifications.

## Considered alternatives

- C# lock: only coordinates threads in one process.
- Read status then unconditional update: race between workers.
- Conditional database claim and related attempt insert in one transaction.

## Decision

Check current dispatch generation, eligible Queued state/time, ownership and attempt budget with a conditional atomic PostgreSQL operation. Record unique numbered attempt, lease and ownership version in the same short transaction. Execute handler only after valid claim commit; do not hold a transaction during handler execution. Failed claim is classified against durable state.

## Consequences

**Benefits**

- Only a valid owner is authorized to invoke the handler.
- Preserves attempt history and provides a clear cross-process contention boundary.

**Trade-offs**

- Atomic claim alone cannot prevent a repeat external side effect after a crash.
- SQL condition, affected-row checks and lock order require integration testing.

## Traceability

FR-REL-006/007, BR-EXE-003/006, BR-MSG-004, TE-REL-002/003, NFR-EXE-002. See the [SRS](../02-software-requirements-specification.md), [RTM](../04-requirements-traceability-matrix.md) and [Software Architecture Document](../05-software-architecture-document.md). These anchors are rationale links, not verified criteria.

## Implementation and verification follow-up

Race many workers, test stale generation and partial attempt rollback, verify no handler invoked when claim fails.

**Implementation status:** Not Started. **Verification status:** Not Verified. Architecture acceptance does not close unresolved implementation-level design or release gates.
