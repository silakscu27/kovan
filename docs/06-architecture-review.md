# Kovan — Architecture Review and Phase 3 Quality Gate

| Property | Value |
| --- | --- |
| Document version | 1.0 (review candidate) |
| Date | 2026-12-27 |
| Target release | MVP v1.0.0 |
| Status | Prepared for project developer approval |
| Related baseline | Requirements Baseline v1.0 |
| Review scope | Architecture decisions from Phase 3.1–3.14 and their consolidation |

## 1. Purpose and evidence

This review evaluates the architecture's documented consistency with the approved [Project Charter](01-project-charter.md), [SRS](02-software-requirements-specification.md), [Product Backlog](03-product-backlog.md) and [RTM](04-requirements-traceability-matrix.md). Its evidence is the [Software Architecture Document](05-software-architecture-document.md) and [20 accepted ADRs](adr/README.md), not source code, runtime tests, security penetration testing, capacity measurements, external stakeholder validation or a deployed environment.

The developer has accepted the architecture choices through Phase 3.14. Acceptance of this review is a distinct Phase 3.15 gate. Do not manufacture an approval decision or passing evidence. Implemented and verified coverage remain 0/109 Must FR/NFR (0%). The RTM's structural requirement-to-backlog linkage remains 109/109 (100%); complete criterion-level verification design is not established.

## 2. Architecture quality gate checklist

The following entries are review items for approval, not executed test cases.

| ID | Check | Documented review result | Evidence / remaining gate |
| --- | --- | --- | --- |
| GATE-ARCH-001 | Vision, actors, system boundaries and MVP scope match SRS | Aligned | Charter/SRS; Architecture §1; deferred features remain deferred |
| GATE-ARCH-002 | Dependency direction, separation and host responsibilities defined | Aligned | Architecture §2–3; ADR-002/003/004; enforce with architecture tests |
| GATE-ARCH-003 | Durable job, schedule, execution, attempt and submission scope defined | Aligned at architecture level | §4–5; physical schema and invariants pending |
| GATE-ARCH-004 | Immediate, delayed, recurring, misfire and overlap behavior preserved | Aligned at architecture level | §6, ADR-007; detailed cursor/recovery identity pending |
| GATE-ARCH-005 | Reliable dispatch and duplicate-safe execution direction defined | Aligned at architecture level | §5/7; ADR-005/006/008/009/010; confirm/routing protocol and atomic SQL pending |
| GATE-ARCH-006 | Ownership, retry, timeout and uncertainty containment addressed | Aligned at architecture level | §4/5/7/8; ADR-011/012/020; exact state/ownership and evidence protocol pending |
| GATE-ARCH-007 | Credential and application isolation strategy defined | Aligned at architecture level | §9–10; ADR-013/014; provisioning, access and token mechanics pending |
| GATE-ARCH-008 | Logs, metric meanings and health direction documented | Aligned at architecture level | §11, ADR-016; exporter, operational access and units pending |
| GATE-ARCH-009 | Technology, local deployment and verification strategy chosen | Aligned at architecture level | §12–13; ADR-001/017/019; package compatibility, local capacity and actual tests pending |
| GATE-ARCH-010 | Significant architecture decisions recorded with rationale and traceability | Documented | 20 ADR records, ADR index and template |
| GATE-ARCH-011 | Outstanding technical gaps retained and assigned to a resolution gate | Documented | Section 4 below; no silent scope changes |
| GATE-ARCH-012 | Project developer reviews and approves architecture baseline for detailed design | Pending | Explicit developer approval required; release readiness remains separate |

The architecture-level review supports entering detailed design if approved. Open detailed-design items do not mean Phase 3 planning has failed; they do remain blockers for affected implementation or release. The document uses “Aligned at architecture level” deliberately rather than “Verified”.

## 3. Review by quality attribute

| Attribute | Design rationale | Required proof later |
| --- | --- | --- |
| Reliability / durability | Commit before acceptance, outbox, confirmed/routed publish, safe ACK, database state | Controlled rollback, broker/publisher/worker faults and 10,000-ID reconciliation |
| Recoverability / fault tolerance | Persist retries, lease plus fencing, safe recovery or containment | Critical crash/expiry/timeouts; recovery targets under defined trigger |
| Scalability | Independent worker hosts, bounded concurrency and short transactions | One vs three worker throughput; database/resource limits |
| Security | Scoped high-entropy API keys, deny-by-default authorization and sanitized output | Nested cross-app access, handler permissions, replay, redaction and secret scan |
| Maintainability | Modular core, feature handlers, explicit infrastructure ports | Dependency graph tests, new registered handler extension |
| Observability | Stable instrument names, correlated logs, component health, trusted operational access | Metrics/latency instrumentation and dependency fault checks |
| Reproducibility | Compose, pinning, migrations, CI and documented setup | Clean machine build/run, test and CI evidence |

Primary trade-offs: shared PostgreSQL is simpler but a potential capacity/single-dependency limit; asynchronous outbox improves durability but introduces eventual dispatch and duplicate delivery; conservative recovery protects external effects but can leave work unresolved; a small scope reduces complexity but defers dashboard, advanced monitoring and management features.

## 4. Detailed design gap register

All items below are unresolved at implementation level unless stated otherwise. The project developer owns resolution. Existing RTM gap IDs are preserved; ADG identifiers are architecture-level follow-up records, not new product requirements.

| ID | Item | Related baseline | Resolution gate |
| --- | --- | --- | --- |
| ADG-001 | Domain transition table, claim/attempt timing, authorized uncertainty evidence and RecoveryRequired entry/exit, fencing predicates | GAP-004; BR-EXE-004/007/009/010, BR-REL-008 | Before TE-EXE-002/004, TE-REL-004–006 |
| ADG-002 | Database ERD, schema, constraints, indexes, concurrency/isolation, migration ownership and lock order | FR-JOB-004, BR-SCH-005, FR-REL-006, BR-WRK-004 | Before relevant persistence/claim/scheduling development |
| ADG-003 | Recurring logical occurrence and coalesced misfire recovery identity, cursor advancement, Skip atomicity and exact batching | GAP-010; BR-SCH-005–010 | Before TE-SCH-001/002 |
| ADG-004 | Submission key canonicalization, all behavior-affecting fields, retention/expiry/reuse, concurrent replay and limits | GAP-009; FR-JOB-011, BR-JOB-006/007 | Before US-JOB-004 |
| ADG-005 | API DTOs, error contract, endpoint style, response references, pagination, ordering and filters | GAP-011; UC-02–04/10/11/21/22 | Before affected API stories |
| ADG-006 | Trusted provisioning interface, credential format/verifier/key handling, operational trust boundary and role-specific access | GAP-011; FR-APP-001/004, NFR-SEC-001–006 | Before protected operations or operational endpoints |
| ADG-007 | Durable RabbitMQ topology, message schema, dispatch generation, outbox publication ownership/lease, confirm/return detection, poison/transient delivery disposition and prefetch | FR-MSG-001–007, TE-MSG-001–003, TE-REL-001/003 | Before distributed messaging |
| ADG-008 | Timeout/termination and external side-effect safety policy, stable context, shutdown and lease-renewal mechanics | GAP-004; FR-EXE-009, FR-WRK-003 | Before reliable execution/recovery |
| ADG-009 | Actual metrics exporter/endpoint and access, exact units and aggregation, component readiness/wiring, backlog admission limit | UC-16/23, NFR-OBS-001–003, NFR-JOB-005 | Before metrics/health/acceptance work |
| ADG-010 | Patch and image pins, restore/build/licensing/security compatibility, local resources and migration/start/shutdown workflow | NFR-OPS-001–004, TE-SYS-001, TE-OPS-001 | Foundation setup |
| ADG-011 | Criterion-level RTM scenarios, backlog refinement, lease/skip/pagination identification review | GAP-001/003/014 | Before applicable work meets DoR |
| ADG-012 | Reference workload generator, hardware, sustained rate, latency units/measurement and actual load/recovery evidence | GAP-005/012, NFR performance/recovery | Design protocol before testing; evidence at M08 |
| ADG-013 | Feature ID convention if needed; later manual retry/cancel/DLQ/external execution | GAP-007/015 | If/when prioritized, not mandatory MVP feature |

GAP-002 remains resolved at requirement level (documentation and release evidence still pending); GAP-006/008/013 remain reconciled in SRS/RTM. No change to the source requirements documents is made by this review. Explicit follow-ups must be propagated to records as refinements are approved; a change request is required for material requirement changes.

## 5. Next phase — Detailed System Design (proposed work sequence)

| Work area | Intended output |
| --- | --- |
| Domain design | Aggregate contracts, value objects, invariants, explicit transition/attempt table |
| Database design | ERD, entities/relations/types, constraints, indexes and transaction/locking specification |
| Scheduling design | Due-work, cron cursor, misfire/overlap, retry, concurrent materialization algorithms |
| Messaging and worker design | Envelope, topology, outbox, claim/fence, ACK/disposition and shutdown protocols |
| API and security design | OpenAPI contracts, validation, idempotency, auth/provisioning/operational access |
| Observability and configuration design | Instrument definitions, metric access/health, defaults and documented limits |
| Verification design | Criterion-to-test traceability, concurrency/fault scenarios and benchmark protocol |
| Design review | Resolve relevant blockers; approve detailed design for foundation and incremental implementation |

This is a proposed Phase 4 work order, not a new requirement baseline or a commitment to a fixed number of subphases. Keep each step practical and small.

## 6. Phase 3.15 approval record

| Field | Value |
| --- | --- |
| Decision | Pending developer approval |
| Approval date | Pending |
| Scope | Architecture baseline and 20 ADRs, not feature implementation or v1.0.0 release |
| Conditions | Preserve approved MVP scope; resolve open design gaps before affected work; require actual verification evidence at release |
| Next step | Phase 4 — Detailed System Design |

After explicit approval, record the approval decision/date here and update the architecture document header from review candidate to approved architecture baseline. Do not mark the SRS or RTM implemented/verified. If approval introduces a new material requirement, record a CR and update the relevant baseline items first.
