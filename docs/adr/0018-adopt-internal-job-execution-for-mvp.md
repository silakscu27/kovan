# ADR-018 — Adopt Internal Job Execution for MVP

| Field | Value |
| --- | --- |
| ID | ADR-018 |
| Status | Accepted (Phase 3.1–3.14 architecture choice) |
| Date | 2026-12-27 (consolidation date) |
| Target | MVP v1.0.0 |
| Owner | Project developer |

## Context

Project vision allows multiple executor types, but the initial release must focus on correct scheduling and reliable execution with trusted code.

## Considered alternatives

- Allow external HTTP jobs in MVP: additional SSRF, authentication and network policy complexity.
- Accept arbitrary scripts or untrusted assemblies: outside boundary.
- Registered internal .NET handlers with logical IDs and extensible executor boundary.

## Decision

Implement registered internal .NET handlers, validated typed payload and explicit application permission. Scheduling engine never contains business-specific code. Worker resolves handler through a registry and supplies context, stable operation ID and cooperative cancellation. Handler effects are owned by business code. Keep later executor extension boundary without implementing external HTTP.

## Consequences

**Benefits**

- Limited, testable execution surface; new handlers without core scheduler changes.
- Demonstrates hybrid product direction without scope creep.

**Trade-offs**

- New handler deployments require trusted code/configuration and compatibility across relevant hosts.
- No general-purpose arbitrary payload execution or external executor in MVP.

## Traceability

FR-EXE-001–010, BR-JOB-002/003, NFR-EXE-003/004, TE-EXE-001/004, US-HTTP-001 (deferred). See the [SRS](../02-software-requirements-specification.md), [RTM](../04-requirements-traceability-matrix.md) and [Software Architecture Document](../05-software-architecture-document.md). These anchors are rationale links, not verified criteria.

## Implementation and verification follow-up

Validate identical registry/payload policy in intake and workers; test forbidden/unknown handler and safe handler extension.

**Implementation status:** Not Started. **Verification status:** Not Verified. Architecture acceptance does not close unresolved implementation-level design or release gates.
