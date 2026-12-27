# ADR-015 — Defer Redis Adoption

| Field | Value |
| --- | --- |
| ID | ADR-015 |
| Status | Accepted (Phase 3.1–3.14 architecture choice) |
| Date | 2026-12-27 (consolidation date) |
| Target | MVP v1.0.0 |
| Owner | Project developer |

## Context

Current reliability requirements need durable state and atomic coordination. PostgreSQL already provides transactions, locking and constraints.

## Considered alternatives

- Add Redis for locks/cache from day one.
- Use PostgreSQL for durable coordination and reevaluate measured bottlenecks.

## Decision

Do not require Redis for MVP. Use PostgreSQL atomic claim, lease and outbox state; optimize indexes, transactions and polling before introducing auxiliary coordination. Reassess through an ADR/change request if workload evidence shows justified need. Preserve PostgreSQL as source of truth.

## Consequences

**Benefits**

- Fewer dependencies, lower resource and operational overhead.
- Avoids distributed lock/DB dual-coordination uncertainty.

**Trade-offs**

- Additional database coordination load may limit scaling.
- A future Redis adoption needs evidence, explicit failure behavior and migration/consistency analysis.

## Traceability

FR-REL-006/009, NFR-WRK-002, NFR-OPS-004, TE-REL-002/004, TE-SYS-004. See the [SRS](../02-software-requirements-specification.md), [RTM](../04-requirements-traceability-matrix.md) and [Software Architecture Document](../05-software-architecture-document.md). These anchors are rationale links, not verified criteria.

## Implementation and verification follow-up

Benchmark workload, lock/query plans and worker scaling; reopen only if measured need justifies complexity.

**Implementation status:** Not Started. **Verification status:** Not Verified. Architecture acceptance does not close unresolved implementation-level design or release gates.
