# ADR-007 — Implement a Custom Scheduling Engine

| Field | Value |
| --- | --- |
| ID | ADR-007 |
| Status | Accepted (Phase 3.1–3.14 architecture choice) |
| Date | 2026-12-27 (consolidation date) |
| Target | MVP v1.0.0 |
| Owner | Project developer |

## Context

Kovan is an educational scheduling platform, not an integration wrapper around existing job schedulers. It must implement immediate, delayed and recurring eligibility with approved policies.

## Considered alternatives

- Use Hangfire or Quartz.NET as core engine: efficient in many production cases but hides intended learning.
- Reimplement cron parsing as well: unnecessary risk and effort.
- Implement persistent Kovan scheduler using Cronos for calculation.

## Decision

Use Cronos 0.13.0 candidate pin for supported five-field UTC cron calculation, not dispatch. Own persistent eligibility, cursors, occurrence identity, Fire Once Now (strict lateness threshold), Skip against active or unresolved work, retry due times, atomic outbox creation and schedule recovery. Use a bounded scanner; provisional cadence one second, batch 100 pending validation.

## Consequences

**Benefits**

- Learns core scheduling invariants and distributed coordination.
- Reusable cron implementation avoids unnecessary parsing complexity.

**Trade-offs**

- More engineering/testing than using a mature job scheduler.
- Cursor identity, misfire coalescing, overlap race and latency are correctness/performance risks.

## Traceability

FR-SCH-001–011, BR-SCH-001–011, NFR-SCH-001–005, TE-SCH-001/002; GAP-010. See the [SRS](../02-software-requirements-specification.md), [RTM](../04-requirements-traceability-matrix.md) and [Software Architecture Document](../05-software-architecture-document.md). These anchors are rationale links, not verified criteria.

## Implementation and verification follow-up

Verify boundary at exactly 60 seconds, recovery-first ordering, preserved cadence, skipped records and duplicate scans. Define atomic cursor and recovery key.

**Implementation status:** Not Started. **Verification status:** Not Verified. Architecture acceptance does not close unresolved implementation-level design or release gates.
