# ADR-013 — Adopt Application-Scoped Idempotency

| Field | Value |
| --- | --- |
| ID | ADR-013 |
| Status | Accepted (Phase 3.1–3.14 architecture choice) |
| Date | 2026-12-27 (consolidation date) |
| Target | MVP v1.0.0 |
| Owner | Project developer |

## Context

Client submissions can be repeated after timeout or ambiguous response. Independent client applications may choose identical key strings.

## Considered alternatives

- No key: repeated ambiguous request may create duplicate job.
- Global unique key: cross-app collisions and potential disclosure.
- Application- and operation-scoped submission key with atomic fingerprint check.

## Decision

Within retention (default 24 h), optional Idempotency-Key is scoped by authenticated application and operation. Equivalent normalized behavior-affecting request returns original accepted submission reference; conflicting fingerprint yields 409 without new records. Persist key/reference atomically with submission, enforce uniqueness and reauthorize replay. Distinguish this intake identity from stable handler operation ID (ExecutionId) and message identity.

## Consequences

**Benefits**

- Independent client isolation and duplicate-safe ambiguous retries.
- Supports transactionally enforced concurrency rather than cache-only checks.

**Trade-offs**

- Canonicalization, key validation, expiry/reuse and cleanup require careful design.
- Does not deduplicate arbitrary external effects or guarantee forever uniqueness.

## Traceability

FR-JOB-011, BR-JOB-006/007, UC-21, US-JOB-004, TC-JOB-001–003; GAP-009. See the [SRS](../02-software-requirements-specification.md), [RTM](../04-requirements-traceability-matrix.md) and [Software Architecture Document](../05-software-architecture-document.md). These anchors are rationale links, not verified criteria.

## Implementation and verification follow-up

Define exact fidelity, retention race and response contract. Verify equivalent, conflicting, cross-app, concurrent and restart replay.

**Implementation status:** Not Started. **Verification status:** Not Verified. Architecture acceptance does not close unresolved implementation-level design or release gates.
