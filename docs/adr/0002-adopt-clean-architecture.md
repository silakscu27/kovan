# ADR-002 — Adopt Clean Architecture

| Field | Value |
| --- | --- |
| ID | ADR-002 |
| Status | Accepted (Phase 3.1–3.14 architecture choice) |
| Date | 2026-12-27 (consolidation date) |
| Target | MVP v1.0.0 |
| Owner | Project developer |

## Context

Kovan's scheduling, state, retry and ownership rules must remain independently testable and independent of PostgreSQL/RabbitMQ framework code.

## Considered alternatives

- Single project with infrastructure and domain tightly coupled.
- Strict layered architecture with heavy generic repositories and adapter layers.
- Pragmatic Clean Architecture with explicit ports and composition roots.

## Decision

Use Domain, Application and Infrastructure boundaries, with executable hosts as composition roots. Domain has no framework or concrete infrastructure dependency. Application coordinates use cases and ports; infrastructure implements adapters. Separate registered handler implementations from scheduling core. Avoid abstractions without demonstrable value.

## Consequences

**Benefits**

- Pure domain tests, replaceable adapters and explicit dependency direction.
- New handler/executor extensions need not change scheduler policy.

**Trade-offs**

- More project and interface organization than a simple CRUD app.
- Cross-cutting persistence invariants still require carefully designed transaction boundaries.

## Traceability

NFR-SYS-004, NFR-EXE-003, NFR-EXE-004, TE-SYS-001, TE-EXE-001. See the [SRS](../02-software-requirements-specification.md), [RTM](../04-requirements-traceability-matrix.md) and [Software Architecture Document](../05-software-architecture-document.md). These anchors are rationale links, not verified criteria.

## Implementation and verification follow-up

Add architecture dependency tests and validate that a demo handler can be added without modifying scheduling logic.

**Implementation status:** Not Started. **Verification status:** Not Verified. Architecture acceptance does not close unresolved implementation-level design or release gates.
