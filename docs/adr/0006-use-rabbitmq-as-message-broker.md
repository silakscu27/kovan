# ADR-006 — Use RabbitMQ as Message Broker

| Field | Value |
| --- | --- |
| ID | ADR-006 |
| Status | Accepted (Phase 3.1–3.14 architecture choice) |
| Date | 2026-12-27 (consolidation date) |
| Target | MVP v1.0.0 |
| Owner | Project developer |

## Context

Kovan needs reliable distribution to competing workers without creating its own broker. PostgreSQL remains authoritative for eligibility and state.

## Considered alternatives

- Database polling directly by workers: simpler infrastructure but does not teach broker semantics.
- Implement a custom broker: outside project objective.
- RabbitMQ with persistent work notifications and explicit confirms/ACK.

## Decision

Use supported RabbitMQ 4.4 and RabbitMQ.Client 7.3.1 candidate pin. Durable direct exchange/work queue, persistent messages, manual ACK and confirmed successful routing. Messages reference execution and dispatch identity rather than containing sensitive payload. Exact exchange/routing names, queue type, prefetch and poison-message disposition remain detailed design.

## Consequences

**Benefits**

- Independent worker distribution; backpressure and redelivery mechanisms.
- Reuses proven infrastructure while core scheduling stays custom.

**Trade-offs**

- Broker availability, persistent storage, connection/channel lifecycle and topology become operational dependencies.
- Community support has its own lifecycle; update supported series when required.

## Traceability

FR-MSG-001–007, NFR-MSG-001–003, TE-MSG-001–003, US-WRK-001. See the [SRS](../02-software-requirements-specification.md), [RTM](../04-requirements-traceability-matrix.md) and [Software Architecture Document](../05-software-architecture-document.md). These anchors are rationale links, not verified criteria.

## Implementation and verification follow-up

Validate durable restart, unroutable event, confirm uncertainty and redelivery with real broker. See [release information](https://www.rabbitmq.com/release-information).

**Implementation status:** Not Started. **Verification status:** Not Verified. Architecture acceptance does not close unresolved implementation-level design or release gates.
