# ADR-003 — Use Independently Deployable Hosts

| Field | Value |
| --- | --- |
| ID | ADR-003 |
| Status | Accepted (Phase 3.1–3.14 architecture choice) |
| Date | 2026-12-27 (consolidation date) |
| Target | MVP v1.0.0 |
| Owner | Project developer |

## Context

API request handling, timed coordination and job execution have different scaling and failure profiles. This is a single-developer project.

## Considered alternatives

- One process hosting all services: simple deployment but coupled scaling/failure.
- One microservice/database for every component: high operational/distributed consistency cost.
- Three process types using shared modular core and a single durable database.

## Decision

Deploy API, Background Host (scheduler, outbox publisher, recovery loops), and independent Worker Hosts. Shared PostgreSQL is intentional. Worker accesses execution state directly via infrastructure ports; neither Scheduler nor Worker calls the API to run or settle handlers. Start with one Background Host; database coordination remains race-safe.

## Consequences

**Benefits**

- Independent worker scaling and processing despite an API outage.
- Separation fits a small team without service-per-feature overhead.

**Trade-offs**

- Shared storage can bottleneck and host failures do not automatically imply HA.
- Background loops must isolate errors and expose component health even in one process.

## Traceability

BR-SYS-004, FR-WRK-001–003, NFR-WRK-001–004, US-WRK-001, TE-WRK-001. See the [SRS](../02-software-requirements-specification.md), [RTM](../04-requirements-traceability-matrix.md) and [Software Architecture Document](../05-software-architecture-document.md). These anchors are rationale links, not verified criteria.

## Implementation and verification follow-up

Prove API-down processing, at least three workers, independent scaling and single worker crash handling.

**Implementation status:** Not Started. **Verification status:** Not Verified. Architecture acceptance does not close unresolved implementation-level design or release gates.
