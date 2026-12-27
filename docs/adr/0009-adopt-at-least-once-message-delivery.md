# ADR-009 — Adopt At-Least-Once Message Delivery

| Field | Value |
| --- | --- |
| ID | ADR-009 |
| Status | Accepted (Phase 3.1–3.14 architecture choice) |
| Date | 2026-12-27 (consolidation date) |
| Target | MVP v1.0.0 |
| Owner | Project developer |

## Context

Crash windows between durable work and broker acknowledgment cannot be eliminated by a normal message queue. Kovan must tolerate duplicate delivery.

## Considered alternatives

- At-most-once via early ACK: possible silent work loss.
- Claim exactly-once delivery/effects: unsupported across external systems.
- At-least-once with durable state-based disposition.

## Decision

Use at-least-once transport under stated durability and recovery assumptions. Manual ACK after durable outcome or demonstrated safe disposition. Terminal, stale and active duplicates must not create an unauthorized attempt; only ACK stale/active messages when the durable path is safe. Keep uncommitted/unknown settlement recoverable. Handlers use stable execution operation identity across retries.

## Consequences

**Benefits**

- Loss avoidance with restart/redelivery; duplicate handling becomes explicit.
- Honest delivery semantics and controlled idempotency demos.

**Trade-offs**

- Duplicate messages and uncertain external outcomes remain possible.
- Must design transient DB failure/backoff and poison-message handling; not every message can be blindly ACKed.

## Traceability

FR-MSG-005/007, FR-REL-007/008, BR-MSG-003/004, NFR-MSG-001, TE-MSG-003, TE-REL-003. See the [SRS](../02-software-requirements-specification.md), [RTM](../04-requirements-traceability-matrix.md) and [Software Architecture Document](../05-software-architecture-document.md). These anchors are rationale links, not verified criteria.

## Implementation and verification follow-up

Prove commit-before-ACK, repeated delivery and active/stale message cases. No guarantee of exactly-once external effects.

**Implementation status:** Not Started. **Verification status:** Not Verified. Architecture acceptance does not close unresolved implementation-level design or release gates.
