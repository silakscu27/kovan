# ADR-012 — Use Database-Persisted Retry Scheduling

| Field | Value |
| --- | --- |
| ID | ADR-012 |
| Status | Accepted (Phase 3.1–3.14 architecture choice) |
| Date | 2026-12-27 (consolidation date) |
| Target | MVP v1.0.0 |
| Owner | Project developer |

## Context

A retry must survive process restarts and not accidentally create another logical execution or repeat permanent/uncertain side effects.

## Considered alternatives

- Task.Delay per failure: volatile and occupies worker context.
- Broker delay queues: another schedule authority and topology complexity.
- Durable RetryScheduled state and next eligibility timestamp.

## Decision

Classify retryable, permanent and uncertain outcomes. Retry only if safe and budget remains; max attempts includes initial (default 3). Persist next retry UTC time using bounded exponential backoff (default 5 s, multiplier 2, cap 300 s, ±20% jitter clamped). Scheduler later creates a new dispatch intent/generation for the same ExecutionId; new attempt allocated by claim. Never retry an unresolved unsafe outcome automatically.

## Consequences

**Benefits**

- Consistent restart behavior, bounded load and attempt history.
- One durable time authority for delayed jobs and retries.

**Trade-offs**

- Scheduler and DB scan capacity affect retry lateness.
- A correct failure classification and deterministic jitter/time tests are necessary.

## Traceability

FR-REL-001–005/010, BR-REL-001–009, TE-REL-006, US-REL-001, TE-SCH-001. See the [SRS](../02-software-requirements-specification.md), [RTM](../04-requirements-traceability-matrix.md) and [Software Architecture Document](../05-software-architecture-document.md). These anchors are rationale links, not verified criteria.

## Implementation and verification follow-up

Test retry timing, exhausted/permanent/uncertain results, restart and no duplicate attempt generation.

**Implementation status:** Not Started. **Verification status:** Not Verified. Architecture acceptance does not close unresolved implementation-level design or release gates.
