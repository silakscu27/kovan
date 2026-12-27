# ADR-001 — Adopt .NET 10 LTS

| Field | Value |
| --- | --- |
| ID | ADR-001 |
| Status | Accepted (Phase 3.1–3.14 architecture choice) |
| Date | 2026-12-27 (consolidation date) |
| Target | MVP v1.0.0 |
| Owner | Project developer |

## Context

Kovan must use .NET and run without mandatory paid infrastructure. The runtime should be supported throughout MVP development, with a compatible data and messaging ecosystem.

## Considered alternatives

- .NET 8 or 9: familiar but less appropriate for a new project near the end of their lifecycle.
- .NET 11 STS: newer runtime, but a less mature ecosystem for this project at this point.
- .NET 10 LTS: selected supported baseline.

## Decision

Target net10.0 and C# 14 across core and hosts. Use ASP.NET Core 10 and aligned EF Core/Npgsql provider 10.x. Freeze a supported SDK patch in global.json and package versions centrally after compatibility validation.

## Consequences

**Benefits**

- Current LTS platform; builds on the developer's prior .NET experience.
- Common framework across API, background and workers; familiar deployment and diagnostics.

**Trade-offs**

- Version alignment must be maintained across dependencies and images.
- The selected LTS series does not remove the need for patch upgrades or license/security review.

## Traceability

TE-SYS-001, NFR-SYS-006, NFR-OPS-002; [ADR-019](0019-use-docker-compose-for-local-deployment.md). See the [SRS](../02-software-requirements-specification.md), [RTM](../04-requirements-traceability-matrix.md) and [Software Architecture Document](../05-software-architecture-document.md). These anchors are rationale links, not verified criteria.

## Implementation and verification follow-up

Check SDK, restore, build and tests on a clean supported machine. Review [.NET support policy](https://dotnet.microsoft.com/en-us/platform/support/policy).

**Implementation status:** Not Started. **Verification status:** Not Verified. Architecture acceptance does not close unresolved implementation-level design or release gates.
