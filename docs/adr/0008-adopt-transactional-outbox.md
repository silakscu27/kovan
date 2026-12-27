# ADR-008 — Adopt Transactional Outbox Pattern

| Field | Value |
| --- | --- |
| ID | ADR-008 |
| Status | Accepted (Phase 3.1–3.14 architecture choice) |
| Date | 2026-12-27 (consolidation date) |
| Target | MVP v1.0.0 |
| Owner | Project developer |

## Context

Persisting a job and publishing its notification are operations on separate systems. A crash between them can strand accepted work.

## Considered alternatives

- Publish before database commit: worker may see uncommitted or nonexistent work.
- Commit then synchronous broker publish: crash gap and API coupling to broker.
- Distributed two-phase commit: unnecessary complexity.
- Transactional outbox and independent publisher.

## Decision

Atomically persist eligible dispatch intent with corresponding execution transition (and other required acceptance records when applicable). Publisher claims pending intents, publishes outside the DB transaction, and records complete only after broker acceptance and successful routing. Retain/retry uncertain publication using the same message identity for the same intent. Never acknowledge API success before durable acceptance.

## Consequences

**Benefits**

- Eliminates commit-to-publish loss window under defined persistence assumptions.
- API can accept during broker outage while storage capacity is sufficient.

**Trade-offs**

- Eventual dispatch and duplicate publication are expected.
- Requires bounded publication claims, backoff, retention/cleanup and failure reconciliation.

## Traceability

FR-JOB-004, FR-MSG-003/004/006, BR-MSG-001/002/005, NFR-JOB-005, TE-REL-001, TE-MSG-002. See the [SRS](../02-software-requirements-specification.md), [RTM](../04-requirements-traceability-matrix.md) and [Software Architecture Document](../05-software-architecture-document.md). These anchors are rationale links, not verified criteria.

## Implementation and verification follow-up

Fault-inject before/after commit, broker outage, returned/unroutable message and confirm-before-mark crash.

**Implementation status:** Not Started. **Verification status:** Not Verified. Architecture acceptance does not close unresolved implementation-level design or release gates.
