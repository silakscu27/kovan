# ADR-005 — Use PostgreSQL as Source of Truth

| Field | Value |
| --- | --- |
| ID | ADR-005 |
| Status | Accepted (Phase 3.1–3.14 architecture choice) |
| Date | 2026-12-27 (consolidation date) |
| Target | MVP v1.0.0 |
| Owner | Project developer |

## Context

Accepted jobs, schedule cursors, attempts, ownership, retries and dispatch intent must survive process restarts. Cross-process coordination requires durable transactions and constraints.

## Considered alternatives

- In-memory schedule and process locks: not durable or cross-process.
- Broker as authoritative job database: insufficient for transactional history/scoped queries.
- Relational durable state with EF Core and targeted SQL.

## Decision

Use PostgreSQL 18 with EF Core/Npgsql 10.x. Commit required records before acceptance; implement scheduling, claim, ownership and outbox state in short transactions with explicit conditions and uniqueness. Use targeted PostgreSQL SQL when necessary. Do not hold transactions while invoking handlers or waiting for broker I/O.

## Consequences

**Benefits**

- Durable truth for reconciliation; one atomic local transaction for related mutations.
- Practical relational concurrency and history management.

**Trade-offs**

- Shared database is an operational bottleneck/failure dependency.
- Index, locking/isolation choices and migrations require careful design and tests.

## Traceability

FR-JOB-004, FR-SCH-009, FR-MSG-003, FR-REL-005/006, BR-JOB-004, NFR-REL-001, TE-SYS-001, TE-REL-001/002. See the [SRS](../02-software-requirements-specification.md), [RTM](../04-requirements-traceability-matrix.md) and [Software Architecture Document](../05-software-architecture-document.md). These anchors are rationale links, not verified criteria.

## Implementation and verification follow-up

Design physical ERD, constraints, lock order, query plans and migration ownership. Verify restart, rollback and concurrency tests.

**Implementation status:** Not Started. **Verification status:** Not Verified. Architecture acceptance does not close unresolved implementation-level design or release gates.
