# ADR-011 — Adopt Lease-Based Ownership and Fencing

| Field | Value |
| --- | --- |
| ID | ADR-011 |
| Status | Accepted (Phase 3.1–3.14 architecture choice) |
| Date | 2026-12-27 (consolidation date) |
| Target | MVP v1.0.0 |
| Owner | Project developer |

## Context

Workers may disappear or pause; another worker may safely recover execution while an old process later resumes. Ownership expiry must not be mistaken for termination.

## Considered alternatives

- Permanent worker ownership: abandoned work stranded.
- Lease without fencing: old worker may overwrite new result.
- Durable lease plus monotonic ownership version and safety gate.

## Decision

Use execution-scoped leases (default 30 s) renewed by current owner (10 s default). Conditional renew/settle/recovery require current version and applicable state/lease predicates. On recovery fence old ownership; allow new claim only if safe under retry policy. Define a consistent time authority and monotonic version. No external-effect guarantee from database fencing alone.

## Consequences

**Benefits**

- Rejects stale platform mutations and enables eligible abandoned-work recovery.
- Preserves correctness across independent processes.

**Trade-offs**

- Requires heartbeat/renewal lifecycle and conditional SQL; resource pauses can trigger false abandonment.
- Fencing cannot stop external requests or cancellation-resistant code.

## Traceability

BR-EXE-007/009, BR-WRK-002–004, FR-REL-009, TE-REL-004/005, NFR-REL-003; [ADR-020](0020-adopt-uncertain-execution-outcome-handling.md). See the [SRS](../02-software-requirements-specification.md), [RTM](../04-requirements-traceability-matrix.md) and [Software Architecture Document](../05-software-architecture-document.md). These anchors are rationale links, not verified criteria.

## Implementation and verification follow-up

Verify expiry/renewal/settlement races and stale owner result; define time source, recovery and token transitions.

**Implementation status:** Not Started. **Verification status:** Not Verified. Architecture acceptance does not close unresolved implementation-level design or release gates.
