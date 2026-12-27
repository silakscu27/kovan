# ADR-004 — Adopt Pragmatic CQRS

| Field | Value |
| --- | --- |
| ID | ADR-004 |
| Status | Accepted (Phase 3.1–3.14 architecture choice) |
| Date | 2026-12-27 (consolidation date) |
| Target | MVP v1.0.0 |
| Owner | Project developer |

## Context

Command operations need invariant/transaction checks; history and status queries need scoped projections and pagination.

## Considered alternatives

- A single generic CRUD service for reads and writes.
- Full CQRS with separate read store, event sourcing and an event projection pipeline.
- In-process command/query handlers with shared database.

## Decision

Use separate command and query use-case handlers organized by feature. Commands validate business rules and transaction boundaries; queries are read-only and scoped. Direct dependency injection is sufficient for MVP; no mandatory mediator, event sourcing or independent read database.

## Consequences

**Benefits**

- Behavior-specific code, focused tests, efficient history queries.
- Avoids mandatory extra infrastructure and mediation layers.

**Trade-offs**

- Handler wiring and conventions must be maintained.
- Read/write paths share capacity; independent data scaling would need separate analysis.

## Traceability

FR-JOB-001–008, BR-JOB-008, NFR-SYS-004, US-JOB-001/003, US-OBS-001/002, TE-SYS-001. See the [SRS](../02-software-requirements-specification.md), [RTM](../04-requirements-traceability-matrix.md) and [Software Architecture Document](../05-software-architecture-document.md). These anchors are rationale links, not verified criteria.

## Implementation and verification follow-up

Confirm application boundaries and query pagination; choose API endpoint style and DTOs in detailed design.

**Implementation status:** Not Started. **Verification status:** Not Verified. Architecture acceptance does not close unresolved implementation-level design or release gates.
