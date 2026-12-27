# ADR-016 — Adopt OpenTelemetry-Based Observability

| Field | Value |
| --- | --- |
| ID | ADR-016 |
| Status | Accepted (Phase 3.1–3.14 architecture choice) |
| Date | 2026-12-27 (consolidation date) |
| Target | MVP v1.0.0 |
| Owner | Project developer |

## Context

API, background and workers run independently; failures and timing need comparable signals while preserving security.

## Considered alternatives

- Unstructured print statements only.
- Full monitoring/tracing stack and dashboard immediately.
- Common structured logs, custom metrics and health with standard instruments.

## Decision

Use ILogger with Serilog structured logs, System.Diagnostics.Metrics with OpenTelemetry 1.x, correlation identifiers and component-specific liveness/readiness. Use approved metric names, bounded labels and trusted access. Console exporter supports development; expose a documented operational metric endpoint/path for MVP (implementation choice pending). Preserve PostgreSQL as exact history. Defer Prometheus server, Grafana and distributed tracing.

## Consequences

**Benefits**

- Measurable requirements, diagnosable cross-host failures and a standard extension path.
- Minimal mandatory observability infrastructure.

**Trade-offs**

- Telemetry is approximate around restarts/commit gaps; not exactly-once accounting.
- Metric exporter, units, gauge aggregation, collection and protected endpoints require detailed design.

## Traceability

FR-OBS-001–005, NFR-OBS-001–003, UC-16/23, US-OBS-003/004, TE-OBS-001. See the [SRS](../02-software-requirements-specification.md), [RTM](../04-requirements-traceability-matrix.md) and [Software Architecture Document](../05-software-architecture-document.md). These anchors are rationale links, not verified criteria.

## Implementation and verification follow-up

Verify correlation, redaction, metric semantics and readiness under DB/broker faults; finalize exporter prior to relevant Ready gate.

**Implementation status:** Not Started. **Verification status:** Not Verified. Architecture acceptance does not close unresolved implementation-level design or release gates.
