# Kovan — Detailed Design Review and Phase 4 Quality Gate

| Property | Value |
| --- | --- |
| Document version | 1.0 |
| Review date | 2026-12-29 |
| Target release | MVP v1.0.0 |
| Status | Design review recorded; recommend proceeding to M01 Foundation |
| Evidence | [Detailed System Design](07-detailed-system-design.md) and approved requirements/architecture baseline |

## 1. Review purpose

Phase 4 translates the approved architecture into domain, data, workflow, API, security, observability and verification designs. The review checks documented consistency and implementation readiness. It does not claim source code, successful build, runtime validation, benchmark results, or independent stakeholder acceptance. The project developer approved the preceding design steps; the final review records a recommendation to proceed, not an invented explicit final gate approval. The developer may approve the recommendation in conversation or via the repository milestone commit without modifying this document solely to change a status word.

The [Project Charter](01-project-charter.md), [SRS](02-software-requirements-specification.md), [Product Backlog](03-product-backlog.md), [RTM](04-requirements-traceability-matrix.md), [Architecture Document](05-software-architecture-document.md), [Architecture Review](06-architecture-review.md) and [ADR catalogue](adr/README.md) remain unchanged. No additional product scope or requirement ID has been approved by this review. If an unresolved implementation choice materially changes approved behavior, create a Change Request rather than silently changing the baseline.

## 2. Phase 4 design checklist

| Phase | Topic | Review disposition | Evidence / remaining validation |
| --- | --- | --- | --- |
| 4.1 | Domain Model Design | Documented | Entities, values, separate aggregates and immutable snapshot (§3) |
| 4.2 | Execution State Machine | Documented | Valid transitions, terminal immutability, uncertainty containment (§3.1) |
| 4.3 | Database Design & ERD | Documented | Eight-table schema, scoped relations and integrity (§4.1); migration SQL pending |
| 4.4 | DB Constraints, Indexes & Transactions | Documented | Unique occurrence/attempt/dispatch, short transactions and lock rules (§4.2–4.3); real tests pending |
| 4.5 | Scheduling Algorithm | Documented | Durable cursor, UTC, due-work, Fire Once Now and Skip (§5); bounded range algorithm proof pending |
| 4.6 | Retry & Recovery | Documented | Bounded persisted retry, timeout, safe containment (§6.2–6.3) |
| 4.7 | Distributed Concurrency | Documented | Atomic claim, attempt, lease renewal, fencing (§6.1); real DB races pending |
| 4.8 | Messaging & Outbox | Documented | Topology, envelope, confirm/route, duplicate-safe ACK (§7); client-library/poison details pending |
| 4.9 | Job Handler & Worker | Documented | Registry/context, concurrency, shutdown, demos (§7.2); safety contracts pending |
| 4.10 | REST API Contract | Documented | Submission/status/history route map, errors, replay (§8); final DTO and exact canonicalization pending |
| 4.11 | Security | Documented | API key hashing, permissions, scope, trusted provisioning (§9); integration and security checks pending |
| 4.12 | Observability & Configuration | Documented | Metrics, health, logging, defaults (§10); exporter/capacity details pending |
| 4.13 | Test Design | Documented | Test layers, critical scenarios, benchmark/release gates (§11); criterion-level test implementation pending |
| 4.14 | Design Review & Documentation | Review recorded | This document and consolidated design; final acceptance by project developer |

All subject areas have been reviewed at design level. This is design-level progress, not 100% implementation or test readiness. Open work below is intentionally retained rather than presenting incomplete SQL, code, package selections or tests as verified.

## 3. Cross-cutting consistency checks

| Quality gate | Design conclusion | Evidence required during implementation |
| --- | --- | --- |
| GATE-DD-001 — durable acceptance | 202 follows committed required records; outbox with eligible transition | API rollback/response-loss and broker outage tests |
| GATE-DD-002 — schedule correctness | Durable UTC cursor, strict misfire edge, recovery first, Skip, original cadence, unique occurrence | Deterministic time plus restart/concurrent scheduler tests |
| GATE-DD-003 — claim and history | Only valid owner claims; unique attempt, immutable terminal facts/snapshot | Real PostgreSQL concurrent claim and integrity tests |
| GATE-DD-004 — retry and uncertainty | Retry bounded/persisted; lease expiry and timeout are not proof of termination; unsafe outcomes contained | Controlled crash, stale writer, non-cooperative handler and retry tests |
| GATE-DD-005 — message reliability | Persistent queue, confirmed and routed publish, safe ACK; duplicates expected | Confirm/return, publisher crash, commit-before-ACK and duplicate tests |
| GATE-DD-006 — security | Active scoped key, operation/handler/resource authorization, sanitized response | Cross-app/nested access, replay, input, secret and TLS checks |
| GATE-DD-007 — independent scaling | Three host types; workers scale separately, bounded slots | Independent worker/DB load and graceful shutdown tests |
| GATE-DD-008 — observability | Correlated events, documented metric meanings and liveness/readiness | Endpoint access, dependency outage and measurement tests |
| GATE-DD-009 — verification | Required suite types and acceptance targets specified | Trace criteria, CI, benchmarks, environment records and evidence |
| GATE-DD-010 — scope control | Dashboard, Redis, external executor and management features remain deferred | Backlog and CR review |

The design is suitable for starting foundation work. No critical safety rule is intentionally removed. Areas with unresolved implementation details remain blocked until their applicable readiness gate is satisfied.

## 4. Open decision and risk register

`ADG` references preserve the Phase 3 gap record. The following status is a design-level reconciliation; the previous files are not edited. A documented direction does not close verification or eliminate these risks.

| Prior gap | Design disposition | Remaining implementation/refinement gate |
| --- | --- | --- |
| ADG-001 / GAP-004 | State table, attempt allocation, lease predicates and RecoveryRequired containment documented | Define per-handler evidence and safe settlement mechanism; prove stale writes, timeout and unsafe recovery cannot cause invalid state before TE-EXE-002/004 and TE-REL-004–006. No arbitrary operator override. |
| ADG-002 | Eight-table mapping, constraints/indexes, atomic operations and lock order direction documented | Final type/length/null/check choices, migration ownership, lock order and actual SQL before persistence/scheduling/claim code. |
| ADG-003 / GAP-010 | Strict threshold, coalesced range key, recovery-first/Skip ordering and cursor strategy documented | Bounded efficient whole-range coalescing, canonical UTC key and atomic cursor/skip tests before TE-SCH-001/002. |
| ADG-004 / GAP-009 | Scoped key, fingerprint, original reference, 24h retention and race direction documented | Complete canonical JSON/value/default semantics, key limits, expiry arbitration and cleanup, retained delayed replay ordering before US-JOB-004. |
| ADG-005 / GAP-011 | Route map, sample DTOs, status and paging/sort documented | Final DTO validation, filters/error schema/headers, endpoint implementation and OpenAPI before affected stories. |
| ADG-006 / GAP-011 | Trusted CLI, high-entropy API key + verifier, isolation, protected operational boundary documented | Final key grammar/CLI, privilege/secrets/TLS and access wiring before any exposed protected features. |
| ADG-007 | RabbitMQ topology, versioned envelope, outbox states/claims and safe disposition documented | Verify client confirm/return ordering, connection/channel ownership, poison policy, publish lease/backoff/cleanup and prefetch before distributed messaging. |
| ADG-008 / GAP-004 | Handler boundary, cancellation/actual termination distinction, fenced lifecycle documented | Per-handler safety policy, grace/heartbeat-loss/shutdown implementation and fault tests before reliable execution. |
| ADG-009 | Metric list/units, trusted endpoint, role health and defaults documented | Select compatible stable metrics export path, aggregate Background readiness, outbox gauge deduplication, capacity/admission threshold before M07 and acceptance readiness. |
| ADG-010 | Stack and local topology carried forward | Foundation: verify supported package/image versions, pins, licenses, resources, controlled migration/start/shutdown and restore/build. |
| ADG-011 / GAP-001/003/014 | Critical scenarios and known trace anchors documented | Refine remaining Must backlog items and criterion-level RTM, including lease/skip/pagination traceability before affected items pass DoR. |
| ADG-012 / GAP-005/012 | Benchmark measures, targets and workload protocol preserved | Confirm generator/rates/environment, run benchmarks and reconciliation, record repeatable results at M08. |
| ADG-013 / GAP-007/015 | Feature ID convention optional; later features deferred | No MVP blocker unless prioritized by approved change. |

Existing RTM gaps already resolved at requirement level remain resolved at that level only. No performance, security, availability or recovery proof exists yet. Risks to monitor: shared PostgreSQL bottleneck, broker outage backlog/storage growth, unbounded recurrence catch-up, ambiguous external side effects, duplicate publication, lock/contention under load, local hardware constraints and package compatibility. Keep each work item's scope and test plan proportionate to MVP; avoid speculative distributed infrastructure.

## 5. Requirements traceability and verification status

The approved baseline has 64 Must functional + 45 Must non-functional requirements (109 total). Structural requirement-to-backlog linkage from the approved RTM is 109/109 (100%). Implementation and verified coverage remain 0/109 (0%) for this planning stage. Criterion-level verification design remains incomplete; do not infer 100% verification design coverage from the 16 consolidated design scenarios. Actual verification evidence is required before updating RTM status. Preserve rule/FR/NFR/use case/story IDs and planned verification links. The new review and design are supplementary, not a modified requirements baseline.

## 6. Recommended next phase — Foundation and incremental implementation

Proceed to M01 (v0.1.0): verify local .NET and Docker environment; establish solution layout/project references, version pins, test projects, configuration, local PostgreSQL/RabbitMQ Compose services, controlled migration workflow, first build/tests and CI. Carry security constraints from the start; do not expose unsecured intermediate builds. Use milestones M02–M08 from the existing backlog. Before implementing an affected feature, close the relevant open design and test-refinement tasks. Keep the first code slices small and demonstrable.

### Review decision

**Recommendation: proceed to foundation.** The documented design is adequate to start the first implementation milestone, subject to feature-level Definition of Ready and actual verification. The final MVP release is not approved and will remain blocked until the mandatory reliability, security, concurrency, recovery, setup and performance quality gates are verified. Approval of this recommendation authorizes beginning implementation, not release or a scope change.

### Repository delivery

Add only this document and `docs/07-detailed-system-design.md` to the existing repository. The Phase 4 package intentionally excludes already-committed files 01–06 and ADRs. No replacement of previous documents is required. Suggested Conventional Commit:

```text
docs(design): add detailed system design and design review
```
