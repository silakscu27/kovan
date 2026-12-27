# ADR-017 — Adopt Container-Based Integration Testing

| Field | Value |
| --- | --- |
| ID | ADR-017 |
| Status | Accepted (Phase 3.1–3.14 architecture choice) |
| Date | 2026-12-27 (consolidation date) |
| Target | MVP v1.0.0 |
| Owner | Project developer |

## Context

Critical correctness depends on PostgreSQL isolation, unique constraints, locking, RabbitMQ confirms, redeliveries and durable state. In-memory substitutions cannot demonstrate those properties.

## Considered alternatives

- Only mock/in-memory provider tests: fast but false confidence for database/broker semantics.
- Manually set up long-lived test infrastructure: harder isolation and repeatability.
- Layered suite with unit tests and disposable real dependency containers.

## Decision

Use xUnit v3 family, Testcontainers PostgreSQL/RabbitMQ and ASP.NET Core test hosting; deterministic TimeProvider for policy tests, architecture tests, concurrent claim and controlled fault tests, repeatable end-to-end scenarios, k6 for reference load. CI runs mandatory automated tests; containerized dependencies use pinned supported versions. Unit tests remain fast and focused.

## Consequences

**Benefits**

- Real concurrency/transport semantics; repeatable development and CI evidence.
- Separates business failure from infrastructure and tests crash windows.

**Trade-offs**

- Container runtime/resource cost, startup time and test isolation require discipline.
- Performance claims need controlled environment and reproducible protocol.

## Traceability

NFR-SYS-007/008, NFR-SCH-005, NFR-OPS-001/002, TE-SYS-002–005, TE-OPS-002; GAP-003/005/012. See the [SRS](../02-software-requirements-specification.md), [RTM](../04-requirements-traceability-matrix.md) and [Software Architecture Document](../05-software-architecture-document.md). These anchors are rationale links, not verified criteria.

## Implementation and verification follow-up

Verify clean container startup, tests/rollback, reproducibility and CI. Refine criterion-level scenarios before affected work is Ready.

**Implementation status:** Not Started. **Verification status:** Not Verified. Architecture acceptance does not close unresolved implementation-level design or release gates.
