# ADR-019 — Use Docker Compose for Local Deployment

| Field | Value |
| --- | --- |
| ID | ADR-019 |
| Status | Accepted (Phase 3.1–3.14 architecture choice) |
| Date | 2026-12-27 (consolidation date) |
| Target | MVP v1.0.0 |
| Owner | Project developer |

## Context

A single developer needs a repeatable multiprocess platform and a portfolio repository that can be run without paid cloud services.

## Considered alternatives

- Manual install of each dependency: less reproducible.
- Kubernetes / full cloud platform: premature operational cost.
- Docker Compose for local infrastructure and hosts.

## Decision

Use Docker Compose with API, Background Host, scalable Worker service, PostgreSQL and RabbitMQ persistent volumes. Use controlled migrations, externalized secrets/config, dependency health and graceful shutdown; pin supported image versions. GitHub Actions handles mandatory build/test in CI. Do not advertise production HA or implement automatic scaling.

## Consequences

**Benefits**

- Reproducible local demo with one to three workers, lower setup friction.
- Supports testing, documented topology and independent host lifecycle.

**Trade-offs**

- Local hardware capacity must be validated; Compose is not a production orchestration guarantee.
- Multiple host startup/migration order and persistent data need explicit setup guidance.

## Traceability

NFR-OPS-001–004, NFR-WRK-001/003, TE-OPS-001–004, TE-SYS-001. See the [SRS](../02-software-requirements-specification.md), [RTM](../04-requirements-traceability-matrix.md) and [Software Architecture Document](../05-software-architecture-document.md). These anchors are rationale links, not verified criteria.

## Implementation and verification follow-up

Build images and clean setup with pinned versions; verify volumes/restart/worker scaling and CI. No paid mandatory service.

**Implementation status:** Not Started. **Verification status:** Not Verified. Architecture acceptance does not close unresolved implementation-level design or release gates.
