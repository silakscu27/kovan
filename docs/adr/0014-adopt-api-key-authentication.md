# ADR-014 — Adopt API Key Authentication

| Field | Value |
| --- | --- |
| ID | ADR-014 |
| Status | Accepted (Phase 3.1–3.14 architecture choice) |
| Date | 2026-12-27 (consolidation date) |
| Target | MVP v1.0.0 |
| Owner | Project developer |

## Context

MVP clients are registered software applications within one organization. Requests must be authenticated, scoped, and isolated without implementing a human identity platform.

## Considered alternatives

- No authentication or trusted body ApplicationId: unacceptable isolation risk.
- Full human JWT/RBAC/OIDC management: deferred scope.
- Scoped high-entropy application API keys and trusted provisioning.

## Decision

Use authenticated application identity (proposed X-API-Key header), non-recoverable verifiers, deny by default, scoped query and operation/handler authorization. Do not trust request body as ownership. Enforce TLS for non-local API, no secret logging, 401 invalid identity, 403 forbidden operation, 404 foreign/missing resource. Provision through explicitly trusted means; CLI/bootstrap interface and verification/key lifecycle details remain open.

## Consequences

**Benefits**

- Language-independent integration without human management overhead.
- Resource isolation and explicit handler authorization.

**Trade-offs**

- Keys are bearer secrets; secure issuance, storage, access and operational emergency handling matter.
- Credential rotation/revocation management and human roles remain later; no unsupported admin route.

## Traceability

FR-APP-001–004, FR-SEC-001–005, BR-SEC-001–006, NFR-SEC-001–006, US-APP-001, US-SEC-001/002; GAP-011. See the [SRS](../02-software-requirements-specification.md), [RTM](../04-requirements-traceability-matrix.md) and [Software Architecture Document](../05-software-architecture-document.md). These anchors are rationale links, not verified criteria.

## Implementation and verification follow-up

Design credential format, verifier and trusted provisioning; test nested resource access, idempotent replay, handler permissions and redaction.

**Implementation status:** Not Started. **Verification status:** Not Verified. Architecture acceptance does not close unresolved implementation-level design or release gates.
