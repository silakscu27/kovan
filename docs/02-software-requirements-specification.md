# Kovan — Software Requirements Specification

> Schedule. Execute. Scale.

| Property | Value |
| --- | --- |
| Product | Kovan |
| Document version | 1.0 |
| Date | 2026-12-27 |
| Status | Approved requirements baseline — Phase 2.10 |
| Target release | MVP v1.0.0 |
| Owner | Project developer |

This SRS specifies the intended observable behavior, quality targets, domain invariants and use cases. It separates product requirements from provisional design choices.

**Baseline:** [Project Charter](01-project-charter.md). Companion documents: [Software Requirements Specification](02-software-requirements-specification.md), [Product Backlog](03-product-backlog.md), [Requirements Traceability Matrix](04-requirements-traceability-matrix.md).

Approved by the project developer on 2026-12-27. Requirements Baseline v1.0 records the agreed product behavior and scope; implementation, verification, production readiness, and external stakeholder validation are not established. Proposed verification candidates and unresolved design decisions remain explicitly marked. Resolve the applicable gaps before the affected work is Ready. The document version is independent of the software release version.

## 1. Purpose, scope and system context

Kovan is a centralized API-first distributed job scheduling platform for multiple applications within one organization. It is not a multi-tenant SaaS service. It executes registered internal handlers in the MVP; later releases may add external HTTP execution. Client applications and handlers own business logic and external side effects. The scheduling engine owns scheduling, reliable dispatch, execution lifecycle and observability.

### 1.1 Release boundary

| MVP v1.0.0 | Later releases | Out of scope |
| --- | --- | --- |
| Immediate, delayed, recurring; durable job intake/persistence; state and attempt tracking; registered internal handlers; RabbitMQ distribution; retry, recovery, idempotency and fencing; application API keys and isolation; metrics, logs, health, tests and reproducible local setup | Cancellation, manual retry, pause/resume, priority, DLQ/replay, worker monitoring, configurable scheduling policies, JWT/RBAC, audit, tracing, minimal dashboard, HTTP execution, continuation jobs, advanced time zones and SDK | Arbitrary code execution, billing, multi-tenant SaaS, custom broker, Kubernetes, dynamic autoscaling, DAG orchestration, durable workflow replay, multi-region deployment |

PostgreSQL is the durable source of truth and RabbitMQ is the selected dispatch infrastructure direction. .NET 10, ASP.NET Core, EF Core, Docker, CI, OpenTelemetry and test tooling are candidates from the charter; versions and topology require design-phase confirmation. Redis is not required for the MVP. Kovan builds the scheduling engine rather than wrapping Hangfire or Quartz.NET. Logical separation of API, scheduler, outbox and workers is not a commitment to separate microservices.

```mermaid
flowchart LR
  C[Client applications] --> A[API]
  A --> DB[(PostgreSQL)]
  S[Scheduler] --> DB
  DB --> O[Outbox publisher]
  O --> Q[RabbitMQ]
  Q --> W[Independent workers]
  W --> DB
  A -.-> V[Logs / metrics / health]
  S -.-> V
  O -.-> V
  W -.-> V
```

### 1.2 Constraints and assumptions

- Single developer, free local tooling without mandatory paid cloud services; English identifiers, commits and documents.
- Workers are replaceable and may crash, messages may duplicate, dependencies may be temporarily unavailable, clocks are synchronized.
- Durability assumptions: committed PostgreSQL data and retained broker durable storage survive the defined process-level failure tests. Disaster recovery and multi-region replication are not claimed.
- MVP authentication is scoped client API keys. Human roles (Administrator, Developer, Operator, Viewer) are product vision only; no human JWT/RBAC MVP deliverable. Trusted operational provisioning and metric/health access must be defined before development.
- Stakeholder needs are hypotheses derived from project planning and competitor analysis, not validated interviews.

## 2. Stakeholders and requirements sources

| ID | Stakeholder | Interest |
| --- | --- | --- |
| STK-001 | Backend developers | Reliable job submission, schedules, execution history |
| STK-002 | DevOps / SRE engineers | Capacity, recovery, operational visibility |
| STK-003 | Integration developers | Language-independent API and stable contracts |
| STK-004 | Technical administrators | Application identity, isolation and permissions |
| STK-005 | Project maintainer | Maintainability, testability, documentation |
| STK-006 | Engineering managers | Shared infrastructure, measurable quality, cost constraints |

### 2.1 Business requirements

| ID | Business objective |
| --- | --- |
| BR-SYS-001 | Centralize scheduling and execution infrastructure |
| BR-SYS-002 | Reduce duplicated background-processing infrastructure across applications |
| BR-SYS-003 | Preserve accepted work and recover safely from defined failures |
| BR-SYS-004 | Scale execution capacity independently of the API |
| BR-SYS-005 | Provide operational visibility and diagnostic history |
| BR-SYS-006 | Protect applications, jobs, and credentials |
| BR-SYS-007 | Maintain an extensible, testable, reproducible platform |

### 2.2 Stakeholder requirements

| ID | Stakeholder | Business source | Priority | Need |
| --- | --- | --- | --- | --- |
| SR-JOB-001 | STK-001 | BR-SYS-001 | Must | Create background jobs through a centralized REST API |
| SR-SCH-001 | STK-001 | BR-SYS-001 | Must | Schedule immediate, delayed and recurring jobs |
| SR-REL-001 | STK-001 | BR-SYS-003 | Must | Recover automatically from retryable failures |
| SR-JOB-002 | STK-001 | BR-SYS-005 | Must | Inspect job status and execution history |
| SR-EXE-001 | STK-001 | BR-SYS-007 | Must | Extend execution through registered job handlers |
| SR-JOB-003 | STK-001 | BR-SYS-001 | Should | Cancel jobs or manually retry failures |
| SR-SCH-002 | STK-001 | BR-SYS-001 | Could | Schedule dependent jobs |
| SR-WRK-001 | STK-002 | BR-SYS-004 | Must | Scale by adding independent workers |
| SR-REL-002 | STK-002 | BR-SYS-003 | Must | Recover accepted jobs after worker or broker failure |
| SR-OBS-001 | STK-002 | BR-SYS-005 | Must | Access logs, health checks and metrics |
| SR-WRK-002 | STK-002 | BR-SYS-005 | Should | Monitor worker health |
| SR-REL-003 | STK-002 | BR-SYS-003 | Should | Inspect and replay dead-letter jobs |
| SR-OBS-002 | STK-002 | BR-SYS-005 | Should | Trace distributed operations |
| SR-APP-001 | STK-003 | BR-SYS-002 | Must | Integrate through a language-independent API |
| SR-APP-002 | STK-003 | BR-SYS-002 | Must | Access documented API contracts |
| SR-HTTP-001 | STK-003 | BR-SYS-007 | Could | Execute external HTTP jobs |
| SR-APP-003 | STK-003 | BR-SYS-007 | Could | Integrate through a .NET SDK |
| SR-APP-004 | STK-004 | BR-SYS-006 | Must | Register independent client applications |
| SR-SEC-001 | STK-004 | BR-SYS-006 | Must | Authenticate clients with individual credentials |
| SR-SEC-002 | STK-004 | BR-SYS-006 | Must | Protect job and execution data between applications |
| SR-SEC-003 | STK-004 | BR-SYS-006 | Should | Manage human roles and permissions |
| SR-SEC-004 | STK-004 | BR-SYS-006 | Should | Inspect security audit records |
| SR-SYS-001 | STK-005 | BR-SYS-007 | Must | Maintain boundaries and extension points |
| SR-SYS-002 | STK-005 | BR-SYS-007 | Must | Use automated verification |
| SR-OPS-001 | STK-005 | BR-SYS-007 | Must | Reproduce local development without paid services |
| SR-OPS-002 | STK-005 | BR-SYS-007 | Must | Automate build and tests in CI |
| SR-SYS-003 | STK-005 | BR-SYS-007 | Must | Maintain version-controlled technical documentation |
| SR-SYS-004 | STK-006 | BR-SYS-002 | Must | Use a shared, centralized platform |
| SR-SYS-005 | STK-006 | BR-SYS-003 | Must | Evaluate reliability and scalability with evidence |
| SR-OPS-003 | STK-006 | BR-SYS-007 | Must | Run without mandatory paid infrastructure |


### 2.3 Stakeholder conflicts

| Conflict | Resolution direction |
| --- | --- |
| High concurrency vs resource limits | Bound concurrency and measure scaling. |
| API speed vs durability | Commit before acceptance. |
| Automatic retry vs duplicate side effects | Classify, bound and store retries; use stable operation identity. |
| Easy integration vs protection | API keys, explicit handler and resource authorization. |
| Diagnostic detail vs privacy | Structured sanitized logs and responses. |
| Feature richness vs delivery time | Enforce MoSCoW MVP scope. |
| Scheduling flexibility vs complexity | UTC, supported cron and fixed default policies in MVP. |

## 3. Requirements convention

IDs remain stable: FR/NFR/SR/BR/US/TE + module + sequence. Business objectives use BR-SYS; domain business rules use BR-{domain}; distinguish record types. M/S/C map to Must/Should/Could; all Must items target v1.0.0, others later. Text in the functional catalogue follows “The system shall ...”; quality targets follow “The system shall meet ...”. Each record's rationale is its stakeholder source, with linked backlog and planned verification in the RTM. Proposed IDs are not part of the approved catalogue.

## 4. Functional requirements

Catalogue: **92 requirements** (Must: 64, Should: 19, Could: 9).

### 4.1 JOB

| ID | Priority | Source | The system shall… |
| --- | --- | --- | --- |
| FR-JOB-001 | Must | SR-JOB-001 | accept authorized job submissions via REST. |
| FR-JOB-002 | Must | SR-JOB-001 | assign a unique job identifier to each new definition. |
| FR-JOB-003 | Must | SR-JOB-001 | validate the submission before accepting it. |
| FR-JOB-004 | Must | SR-JOB-001 | persist the job definition before returning successful acceptance. |
| FR-JOB-005 | Must | SR-JOB-002 | retrieve authorized job details by identifier. |
| FR-JOB-006 | Must | SR-JOB-002 | retrieve execution status. |
| FR-JOB-007 | Must | SR-JOB-002 | retrieve paginated execution history. |
| FR-JOB-008 | Must | SR-JOB-002 | retrieve sanitized execution attempt details. |
| FR-JOB-009 | Should | SR-JOB-001 | update a job definition without altering historical execution snapshots. |
| FR-JOB-010 | Should | SR-JOB-003 | cancel an eligible execution according to cancellation rules. |
| FR-JOB-011 | Must | SR-JOB-001 | enforce application- and operation-scoped submission idempotency for requests containing a valid Idempotency-Key within the configured retention period. |

### 4.2 SCH

| ID | Priority | Source | The system shall… |
| --- | --- | --- | --- |
| FR-SCH-001 | Must | SR-SCH-001 | make an immediate job eligible upon durable acceptance. |
| FR-SCH-002 | Must | SR-SCH-001 | schedule a delayed job at a specified future UTC time. |
| FR-SCH-003 | Must | SR-SCH-001 | schedule recurring jobs using supported cron expressions. |
| FR-SCH-004 | Must | SR-SCH-001 | reject invalid or unsupported cron expressions before persistence. |
| FR-SCH-005 | Must | SR-SCH-001 | prevent execution before its scheduled time. |
| FR-SCH-006 | Must | SR-SCH-001 | detect due jobs and materialize eligible execution work. |
| FR-SCH-007 | Must | SR-SCH-001 | calculate and persist the next recurring occurrence. |
| FR-SCH-008 | Must | SR-REL-002 | prevent duplicate executions for the same recurring occurrence. |
| FR-SCH-009 | Must | SR-REL-002 | restore persistent schedules after restart. |
| FR-SCH-010 | Must | SR-SCH-001 | handle missed recurring occurrences using the MVP misfire policy. |
| FR-SCH-011 | Must | SR-SCH-001 | handle overlapping recurring executions using the MVP overlap policy. |
| FR-SCH-012 | Should | SR-SCH-001 | pause a recurring job. |
| FR-SCH-013 | Should | SR-SCH-001 | resume a recurring job. |
| FR-SCH-014 | Should | SR-SCH-001 | allow configuration of supported scheduling policies. |
| FR-SCH-015 | Could | SR-SCH-002 | schedule continuation jobs after successful prerequisites. |
| FR-SCH-016 | Could | SR-SCH-001 | support advanced time-zone scheduling. |

### 4.3 EXE

| ID | Priority | Source | The system shall… |
| --- | --- | --- | --- |
| FR-EXE-001 | Must | SR-EXE-001 | register internal handlers with unique logical identifiers. |
| FR-EXE-002 | Must | SR-EXE-001 | resolve a registered handler from its identifier. |
| FR-EXE-003 | Must | SR-EXE-001 | validate payloads against the selected handler contract. |
| FR-EXE-004 | Must | SR-JOB-002 | create an execution record for each materialized occurrence. |
| FR-EXE-005 | Must | SR-JOB-002 | create a distinct attempt record for each actual execution attempt. |
| FR-EXE-006 | Must | SR-EXE-001 | execute registered internal .NET handlers. |
| FR-EXE-007 | Must | SR-JOB-002 | manage execution states using permitted transitions. |
| FR-EXE-008 | Must | SR-JOB-002 | record execution outcomes, timestamps and sanitized diagnostics. |
| FR-EXE-009 | Must | SR-REL-002 | signal cooperative cancellation when the configured timeout is reached. |
| FR-EXE-010 | Must | SR-EXE-001 | reject unknown handler identifiers. |

### 4.4 MSG

| ID | Priority | Source | The system shall… |
| --- | --- | --- | --- |
| FR-MSG-001 | Must | SR-WRK-001 | dispatch eligible job executions to workers. |
| FR-MSG-002 | Must | SR-WRK-001 | distribute work among independent worker instances. |
| FR-MSG-003 | Must | SR-REL-002 | persist dispatch intent atomically with the corresponding execution transition. |
| FR-MSG-004 | Must | SR-REL-002 | confirm broker acceptance and successful routing before marking publication complete. |
| FR-MSG-005 | Must | SR-REL-002 | acknowledge consumed messages only following a durable outcome or safe disposition. |
| FR-MSG-006 | Must | SR-REL-002 | recover pending dispatches after publisher or broker failure. |
| FR-MSG-007 | Must | SR-REL-002 | use durable queues and persistent messages for job dispatch. |
| FR-MSG-008 | Should | SR-WRK-001 | support job priority. |

### 4.5 REL

| ID | Priority | Source | The system shall… |
| --- | --- | --- | --- |
| FR-REL-001 | Must | SR-REL-001 | classify failures as retryable, permanent or uncertain. |
| FR-REL-002 | Must | SR-REL-001 | automatically retry eligible retryable failures. |
| FR-REL-003 | Must | SR-REL-001 | enforce configured maximum attempts including the initial attempt. |
| FR-REL-004 | Must | SR-REL-001 | apply bounded exponential backoff to automatic retries. |
| FR-REL-005 | Must | SR-REL-002 | persist retry eligibility time across restarts. |
| FR-REL-006 | Must | SR-REL-002 | atomically claim eligible execution work before invoking the handler. |
| FR-REL-007 | Must | SR-REL-002 | handle duplicate message delivery without creating unauthorized attempts. |
| FR-REL-008 | Must | SR-REL-002 | provide stable execution identity for idempotent processing. |
| FR-REL-009 | Must | SR-REL-002 | recover interrupted executions under safe ownership and retry rules. |
| FR-REL-010 | Must | SR-REL-001 | record terminal failure when non-retryable or attempts exhausted and termination is safe. |
| FR-REL-011 | Should | SR-JOB-003 | allow authorized manual retry of failed work while preserving history. |
| FR-REL-012 | Should | SR-REL-003 | retain dead-lettered work. |
| FR-REL-013 | Should | SR-REL-003 | allow authorized inspection of dead-lettered work. |
| FR-REL-014 | Should | SR-REL-003 | allow authorized replay under safe execution semantics. |

### 4.6 WRK

| ID | Priority | Source | The system shall… |
| --- | --- | --- | --- |
| FR-WRK-001 | Must | SR-WRK-001 | start multiple independent worker instances. |
| FR-WRK-002 | Must | SR-WRK-001 | enforce configurable per-worker concurrency. |
| FR-WRK-003 | Must | SR-REL-002 | stop taking new work during graceful shutdown and safely settle or recover existing work. |
| FR-WRK-004 | Should | SR-WRK-002 | register worker instances for monitoring. |
| FR-WRK-005 | Should | SR-WRK-002 | record worker heartbeat. |
| FR-WRK-006 | Should | SR-WRK-002 | expose worker availability. |

### 4.7 APP

| ID | Priority | Source | The system shall… |
| --- | --- | --- | --- |
| FR-APP-001 | Must | SR-APP-004 | register client applications through a trusted provisioning mechanism. |
| FR-APP-002 | Must | SR-APP-004 | assign a unique application identifier. |
| FR-APP-003 | Must | SR-SEC-002 | associate each job with its owning client application. |
| FR-APP-004 | Must | SR-SEC-001 | provision credentials scoped to the registered application through trusted means. |
| FR-APP-005 | Should | SR-APP-004 | deactivate applications through an authorized management operation. |
| FR-APP-006 | Should | SR-SEC-001 | rotate and revoke application credentials. |

### 4.8 SEC

| ID | Priority | Source | The system shall… |
| --- | --- | --- | --- |
| FR-SEC-001 | Must | SR-SEC-001 | authenticate active client applications using valid application credentials. |
| FR-SEC-002 | Must | SR-SEC-001 | reject missing, invalid or inactive credentials. |
| FR-SEC-003 | Must | SR-SEC-002 | enforce application isolation across job, execution and attempt resources. |
| FR-SEC-004 | Must | SR-SEC-002 | authorize access to requested resources and operations. |
| FR-SEC-005 | Must | SR-SEC-002 | authorize access to registered handler types. |
| FR-SEC-006 | Should | SR-SEC-003 | authenticate human users. |
| FR-SEC-007 | Should | SR-SEC-003 | enforce human role-based authorization. |
| FR-SEC-008 | Should | SR-SEC-004 | record security audit events. |

### 4.9 OBS

| ID | Priority | Source | The system shall… |
| --- | --- | --- | --- |
| FR-OBS-001 | Must | SR-OBS-001 | emit structured operational logs. |
| FR-OBS-002 | Must | SR-OBS-001 | correlate logs with execution and attempt identifiers. |
| FR-OBS-003 | Must | SR-OBS-001 | expose liveness and readiness signals. |
| FR-OBS-004 | Must | SR-OBS-001 | expose basic operational metrics. |
| FR-OBS-005 | Must | SR-OBS-001 | measure execution duration. |
| FR-OBS-006 | Should | SR-OBS-002 | provide distributed tracing. |
| FR-OBS-007 | Could | SR-JOB-002 | provide a minimal management dashboard. |
| FR-OBS-008 | Could | SR-JOB-002 | provide real-time status updates. |

### 4.10 HTTP

| ID | Priority | Source | The system shall… |
| --- | --- | --- | --- |
| FR-HTTP-001 | Could | SR-HTTP-001 | configure external HTTP job targets. |
| FR-HTTP-002 | Could | SR-HTTP-001 | execute permitted HTTP requests. |
| FR-HTTP-003 | Could | SR-HTTP-001 | classify HTTP response outcomes. |
| FR-HTTP-004 | Could | SR-HTTP-001 | enforce HTTP execution timeouts. |
| FR-HTTP-005 | Could | SR-HTTP-001 | restrict unsafe HTTP destinations and mitigate SSRF. |

### 4.11 Detailed MVP acceptance boundaries

| Behavior | Rationale | Acceptance criteria |
| --- | --- | --- |
| Durable intake (FR-JOB-001–004, FR-MSG-003) | An acknowledged job must survive process failure | Valid authorized request returns 202 only after commit; invalid request creates no job; failed transaction rolls back all required records; broker failure does not prevent acceptance while storage/capacity suffice. |
| Delayed jobs (FR-SCH-002,005,009) | Time-dependent tasks without blocking API | Reject a new non-future due time; no eligibility before due time; restart preserves due time and processes overdue accepted work. |
| Recurrence (FR-SCH-003,004,007,008) | Repeated operations with durable occurrence identity | Valid supported expression produces next UTC occurrence; invalid expression creates no definition; concurrent schedulers cannot create duplicate logical occurrences. |
| Misfire and overlap (FR-SCH-010,011) | Avoid backlog explosions and overlapping work | Classify an undispatched occurrence as missed only when lateness exceeds 60 seconds; coalesce missed occurrences under Fire Once Now; evaluate recovery before normal due occurrences; apply Skip to both where earlier active or unresolved unsafe work prevents overlap; record skips and preserve original cron cadence. |
| Handler execution (FR-EXE-001–010) | Encapsulate domain logic and preserve evidence | Reject unknown/invalid/unauthorized handler submissions; create execution and actual attempts; enforce legal state transitions; timeout sends cancellation without falsely asserting termination. |
| Reliable publication (FR-MSG-003–007) | Prevent loss across DB/broker failure window | Atomic durable dispatch intent; failure to route or confirm leaves intent pending; retry publication after interruption; ACK only after durable outcome or safe disposition; duplicate delivery is expected. |
| Ownership and retry (FR-REL-001–010) | Handle faults without unsafe concurrent or repeated side effects | Single valid claim; stale update rejected; transient safe retries are bounded; permanent failure not retried; exhausted work finalizes as Failed when safe; uncertain outcome is durably contained and visible in authorized execution history; no unsafe retry or overlap; handler receives stable execution identity. |
| Isolation (FR-APP-003, FR-SEC-001–005) | Multi-application safety | Derive scope from credentials; own access permitted; foreign identifiers disclose no details; invalid key rejected; forbidden handler rejected. |
| Read history (FR-JOB-005–008) | Diagnose execution | Owned status/history and sanitized attempts accessible; pagination limited; empty history for an owned existing resource; read-only. |
| Submission idempotency (FR-JOB-011; BR-JOB-006, BR-JOB-007) | Safe retries after ambiguous HTTP responses | Equivalent scoped request returns original submission reference; different fingerprint returns 409; different application independent; concurrent same-key submissions create at most one job within retention; stored key and reference survive service restart. |

#### FR-JOB-011 — Idempotent Job Submission

Priority: Must Have; target: MVP v1.0.0. Approved on 2026-12-27; adds an explicit requirement ID for already-approved behavior, not additional feature scope.

**Rationale:** Prevent duplicate job creation when the client retries an ambiguous or interrupted submission while preserving independent application identity and authorization.

**Acceptance criteria** (within the configured retention window, after authentication and authorization):

- AC-01: Repeating an equivalent request with the same application- and operation-scoped key returns the original submission reference without creating another job.
- AC-02: Reusing that scoped key with a different normalized request fingerprint returns HTTP 409 Conflict and creates no additional job.
- AC-03: Different applications may use the same key independently.
- AC-04: Concurrent equivalent requests with the same scoped key create at most one job; conflicting concurrent requests do not override that job.
- AC-05: The persisted idempotency record and original submission reference survive process restart within the retention period.

**Traceability:** SR-JOB-001, BR-JOB-006, BR-JOB-007, UC-21, US-JOB-004; TC-JOB-001, TC-JOB-002, TC-JOB-003 and proposed TC-PROP-JOB-007. Implementation Not Started; Verification Not Verified.

## 5. Domain model and behavioral rules

| Entity | Responsibility |
| --- | --- |
| Client Application | Identity, ownership, scoped credentials and handler permissions |
| Job Definition | Scheduling configuration, handler identity, payload and owner |
| Job Execution | One logical occurrence and immutable execution configuration snapshot, current status and ownership |
| Execution Attempt | One actual handler invocation, one-based sequence, outcome and diagnostics |
| Outbox Message | Durable dispatch intent for an eligible transition |
| Submission idempotency record | Scoped key, request fingerprint, original submission reference and retention metadata |

A definition has zero or many executions (recurring definitions may not yet have an occurrence). An execution has zero or many attempts (scheduled, queued or skipped work may have none). One recurring definition running five days with two failed attempts on day five followed by success gives 1 definition, 5 executions and 7 attempts. Automatic retries never create a new logical execution.

### 5.1 Conceptual execution states

```mermaid
stateDiagram-v2
  [*] --> Created
  Created --> Scheduled
  Created --> Queued
  Scheduled --> Queued
  Scheduled --> Skipped
  Queued --> Running
  Queued --> Skipped
  Running --> Succeeded
  Running --> Failed
  Running --> RetryScheduled
  RetryScheduled --> Queued
  Succeeded --> [*]
  Failed --> [*]
  Skipped --> [*]
```

Queued denotes durable intent/eligibility; it does not imply the message is already published. Terminal states cannot be reopened automatically. Worker claim and attempt creation must be atomic with legal state/ownership updates. Safe Recovery & Containment is the approved behavioral requirement. Durably record an unresolved outcome, expose it through authorized history, and do not allow an unsafe new attempt or overlapping execution while uncertainty persists. The state diagram above intentionally omits recovery-specific transitions and containment representation; define them in Phase 3–4 before implementing recovery. Lease expiry alone does not prove execution has terminated. Manual retry after MVP should create a new linked execution (proposal; lineage and eligibility to be defined).

### 5.2 Business rules catalogue

**56 rules**; all Must. Rule IDs are separate from BR-SYS business objectives. Violation behavior: reject invalid transitions and requests without mutation; for failures, persist diagnostics and use safe retry or terminal disposition only. More specific responses are defined below. RTM connects each rule to its work and planned verification.

| Rule ID | Rule statement | Primary work item |
| --- | --- | --- |
| BR-JOB-001 | A job definition belongs to exactly one application; descendants inherit this scope. | US-SEC-002 |
| BR-JOB-002 | Only a registered and authorized handler may be submitted. | TE-EXE-001 |
| BR-JOB-003 | Invalid payloads shall not be accepted or create job records. | US-JOB-002 |
| BR-JOB-004 | Acceptance requires an atomic durable commit of required records and any eligible dispatch intent. | TE-REL-001 |
| BR-JOB-005 | Execution configuration is snapshotted and historical snapshots are immutable. | TE-EXE-003 |
| BR-JOB-006 | An equivalent request with the same application and operation scoped key within retention returns the original submission reference, not a new job. | US-JOB-004 |
| BR-JOB-007 | The same scoped key with a different normalized request fingerprint is rejected with HTTP 409; different applications are independent. | US-JOB-004 |
| BR-JOB-008 | Preserve historical execution and attempt records; do not overwrite completed history. | TE-EXE-003 |
| BR-SCH-001 | Immediate work becomes eligible only after durable acceptance. | US-SCH-001 |
| BR-SCH-002 | Delayed work is not eligible before its due time. | US-SCH-002 |
| BR-SCH-003 | Only supported valid cron expressions with a calculable future occurrence are accepted. | US-SCH-003 |
| BR-SCH-004 | MVP schedule calculation uses UTC. | US-SCH-003 |
| BR-SCH-005 | At most one execution is materialized for a logical recurring occurrence. | TE-SCH-001 |
| BR-SCH-006 | Detect an undispatched recurring occurrence as missed when current UTC time minus its due time exceeds the configured misfire threshold (60 seconds by default); an occurrence exactly at the threshold is not a misfire. | TE-SCH-002 |
| BR-SCH-007 | Fire Once Now coalesces missed occurrences into at most one recovery occurrence per recovery evaluation, evaluated before normal due occurrences and subject to overlap policy; concurrent/repeated recovery cannot duplicate the same recovery event. | TE-SCH-002 |
| BR-SCH-008 | Continue the original cron cadence after recovery. | TE-SCH-002 |
| BR-SCH-009 | Skip a recovery or normal recurring occurrence when a prior execution of the same job definition is active (Queued, Running, RetryScheduled) or an unresolved prior execution prevents safe overlap. | TE-SCH-002 |
| BR-SCH-010 | Record a skipped occurrence with its scheduled time and reason. | TE-SCH-002 |
| BR-SCH-011 | Overdue accepted delayed work becomes eligible after restart. | TE-SCH-001 |
| BR-EXE-001 | Each execution belongs to exactly one job definition. | TE-EXE-003 |
| BR-EXE-002 | Each attempt belongs to exactly one execution. | TE-EXE-003 |
| BR-EXE-003 | Attempt numbering is one-based and unique within its execution. | TE-EXE-003 |
| BR-EXE-004 | Permit only specified state transitions. | TE-EXE-002 |
| BR-EXE-005 | Terminal Succeeded, Failed and Skipped executions cannot automatically become active again. | TE-EXE-002 |
| BR-EXE-006 | A worker must acquire an atomic valid claim before invoking a handler. | TE-REL-002 |
| BR-EXE-007 | Only the current owner and ownership version may update an owned execution. | TE-REL-004 |
| BR-EXE-008 | Signal cancellation at the configured timeout. | TE-EXE-004 |
| BR-EXE-009 | Timeout or lease expiry alone does not prove that execution terminated; do not start an unsafe retry. | TE-EXE-004 |
| BR-EXE-010 | Preserve attempt outcome or unresolved-outcome diagnostics. | TE-REL-006 |
| BR-EXE-011 | Persist consistent UTC timestamps; an end time cannot precede its start time. | TE-EXE-003 |
| BR-REL-001 | MaxAttempts includes the initial attempt and is an upper bound. | US-REL-001 |
| BR-REL-002 | Retry only classified retryable failures for which retry is safe. | US-REL-001 |
| BR-REL-003 | Never automatically retry permanent failures. | TE-REL-006 |
| BR-REL-004 | Use persisted bounded exponential retry delay. | US-REL-001 |
| BR-REL-005 | Automatic retries keep the execution identity and create a new attempt. | US-REL-001 |
| BR-REL-006 | Use a stable operation identity across duplicate deliveries and retries of an execution. | TE-REL-003 |
| BR-REL-007 | Crash recovery relies on durable state and safe ownership transitions. | TE-REL-005 |
| BR-REL-008 | Recover only when retry is established as safe. If the outcome or termination of a previous attempt remains uncertain, durably contain the execution, preserve diagnostics and expose unresolved status in authorized history; do not assume success/failure, start unsafe attempts or permit unsafe overlap. | TE-REL-005 |
| BR-REL-009 | When attempts are exhausted, record terminal Failed if safe to finalize. | TE-REL-006 |
| BR-MSG-001 | Persist eligible dispatch intent atomically with the associated execution transition. | TE-REL-001 |
| BR-MSG-002 | Mark publication complete only after broker acceptance and successful routing. | TE-MSG-002 |
| BR-MSG-003 | Acknowledge only after durable outcome or safe disposition. | TE-MSG-003 |
| BR-MSG-004 | A duplicate cannot create an unauthorized claim, attempt or handler invocation. | TE-REL-003 |
| BR-MSG-005 | Retain and retry pending publication after interruption. | TE-MSG-002 |
| BR-WRK-001 | Enforce each worker's configured concurrency limit. | US-WRK-001 |
| BR-WRK-002 | Only the current owner may renew its execution lease. | TE-REL-004 |
| BR-WRK-003 | The expiration of a lease does not establish handler termination. | TE-REL-005 |
| BR-WRK-004 | Reject stale worker writes using the ownership version. | TE-REL-004 |
| BR-WRK-005 | Graceful shutdown stops new claims and settles or safely recovers in-flight work. | TE-WRK-001 |
| BR-SEC-001 | Protected operations require valid active credentials. | US-SEC-001 |
| BR-SEC-002 | Derive application identity from trusted authentication context, never the request body. | US-SEC-002 |
| BR-SEC-003 | No application may access another application's protected resources by default. | US-SEC-002 |
| BR-SEC-004 | Deny actions unless authorized. | US-SEC-002 |
| BR-SEC-005 | Deny execution of handlers not permitted for the application. | US-SEC-002 |
| BR-SEC-006 | Do not disclose credentials, sensitive payloads or internal exception details. | TE-OBS-001 |
| BR-APP-001 | Inactive applications cannot submit new jobs or read protected job data. | US-SEC-001 |


### 5.3 Provisional default configuration

| Setting | Value |
| --- | --- |
| Scheduling time / cron | UTC; supported five-field cron |
| Misfire | Fire Once Now; threshold 60 seconds |
| Overlap | Skip when prior execution of the same definition is Queued, Running, RetryScheduled, or unresolved and unsafe to overlap |
| Max attempts | 3 including initial; configurable up to 10 |
| Retry initial delay / multiplier / cap | 5 seconds / 2 / 300 seconds |
| Retry jitter | Bounded ±20%; final delay capped at maximum |
| Handler timeout / cooperative grace | 60 seconds (1–3,600 configurable) / 10 seconds |
| Worker concurrency | 4 per worker |
| Execution lease / renewal | 30 seconds / 10 seconds |
| Submission key retention | 24 hours |
| Payload limit | 64 KiB |
| History pagination | Default page 1, size 20; maximum size 100 |
| Execution mode | Internal registered handlers |
| Authorization | Deny by default |

Configuration is subject to review and validation. Retry delay for retry index r (one-based): base = min(cap, initial × multiplier^(r−1)); apply bounded jitter and clamp to cap. Without jitter, maximum four attempts and 5-second initial delay imply three retries at 5, 10, and 20 seconds. Persist calculated retry time, do not recalculate after restart. Failure classification distinguishes transient retryable, permanent non-retryable, and uncertain. Timeout requests cancellation; it does not forcibly terminate a handler. Fencing rejects stale platform writes, not external side effects. Retry only when safety is established, not merely because a lease has expired or cancellation was requested. For example, reconciliation may establish that the side effect did not occur and the earlier attempt can no longer act, or a valid external idempotency guarantee may make repetition safe; also account for concurrent execution and all side effects. If safety cannot be established, durably contain the unresolved execution, keep authorized diagnostic history, and prevent unsafe overlap until resolved. The MVP does not promise an interactive manual recovery interface or exactly-once external effects.

**Approved recovery-first scheduling behavior:** At a recovery evaluation, use one UTC evaluation time, classify undispatched occurrences with lateness strictly greater than 60 seconds (default threshold) as missed, and treat occurrences due but not beyond the threshold as normal due occurrences. Fire Once Now coalesces the missed set into one recovery candidate before evaluating normal due occurrences. Apply Skip independently to each candidate against prior active or unsafe unresolved work of the same job definition; persist skipped occurrences with scheduled time and reason. Process normal due occurrences in scheduled order. Preserve the original cron cadence; the recovery time does not become a new recurring origin. Persist the recovery/cursor changes consistently and prevent duplicate recovery materialization. The exact identity, atomic storage model and coalesced-occurrence metadata are design decisions.

Example: for a five-minute schedule, the scheduler restarts at 12:30 UTC with undispatched occurrences at 12:05, 12:10, 12:15, 12:20, 12:25 and 12:30 UTC. The first five are coalesced into one recovery candidate; the 12:30 occurrence is normal due work. Evaluate recovery first. If it is active when 12:30 is evaluated, skip the normal occurrence; if a previous execution is already active, skip both as applicable. The next normal due time remains 12:35 UTC. An overdue delayed job is recovered rather than skipped by recurring policy.

### 5.4 Idempotency scopes and durable delivery

Submission deduplication: optional Idempotency-Key scoped to application and operation. Compare a normalized fingerprint of all behavior-affecting request fields, not merely raw JSON bytes. Return the original submission resource reference (not the handler result). Authorization must still apply to replay; atomic persistence and uniqueness prevent races. Exact normalization, expiry/reuse and response headers remain design decisions.

Consumer deduplication: messages may arrive more than once; consult current durable state, claim only eligible work, and ACK terminal duplicates without a new handler attempt. Duplicate active/stale deliveries must be safely disposed only if durable ownership or recovery guarantees continued processing. A handler should use stable operation identity across retries and cooperate with cancellation. Controlled demos use local transactional/idempotent effects. No guarantee of exactly-once external effects.

## 6. Non-functional requirements

Quality targets are provisional, not measured. All targets refer to the defined workload, healthy dependencies unless explicitly fault-injected, and stated measurement points. Requirement verification remains planned only.

Catalogue: **47 requirements** (Must: 45, Should: 2).

| ID | Priority | Source | Criterion | Verification method |
| --- | --- | --- | --- | --- |
| NFR-JOB-001 | Must | SR-JOB-001 | Job submission API p95 latency <= 200 ms. | Load test |
| NFR-JOB-002 | Must | SR-JOB-001 | Job submission API p99 latency <= 500 ms. | Load test |
| NFR-JOB-003 | Must | SR-JOB-002 | Status query p95 latency <= 150 ms. | Load test |
| NFR-JOB-004 | Must | SR-JOB-001 | Sustain at least 50 accepted submissions/sec. | Load test |
| NFR-EXE-001 | Must | SR-WRK-001 | Complete at least 100 lightweight jobs/sec in the reference workload. | Benchmark |
| NFR-SCH-001 | Must | SR-SCH-001 | Scheduling lateness p95 <= 2 s. | Benchmark |
| NFR-SCH-002 | Must | SR-SCH-001 | Scheduling lateness p99 <= 5 s. | Benchmark |
| NFR-SYS-001 | Must | SR-SYS-005 | Unexpected API error rate <= 0.1% under healthy reference load. | Load test |
| NFR-WRK-001 | Must | SR-WRK-001 | Support at least three independent concurrent workers. | Integration |
| NFR-WRK-002 | Must | SR-WRK-001 | Three-worker throughput at least twice one-worker throughput for BW02. | Benchmark |
| NFR-WRK-003 | Must | SR-WRK-001 | Scale workers independently without redeploying the API. | Integration |
| NFR-SYS-002 | Must | SR-SYS-005 | Account for all 10,000 accepted lightweight jobs without loss. | Load and reconciliation |
| NFR-REL-001 | Must | SR-REL-002 | Zero accepted jobs lost in defined process and broker crash scenarios. | Fault injection |
| NFR-REL-002 | Must | SR-REL-002 | No extra side effects in the controlled idempotent demo. | Concurrency / recovery |
| NFR-EXE-002 | Must | SR-REL-002 | No invalid execution state transition in concurrency or recovery tests. | Concurrency |
| NFR-SCH-003 | Must | SR-REL-002 | Preserve accepted schedules through controlled restart. | Recovery |
| NFR-MSG-001 | Must | SR-REL-002 | Provide at-least-once dispatch under documented durability and recovery assumptions. | Integration / recovery |
| NFR-WRK-004 | Must | SR-REL-002 | Healthy workers continue processing eligible work after a single worker crash. | Recovery |
| NFR-JOB-005 | Must | SR-REL-002 | Accept jobs durably during broker outage while persistence and capacity are sufficient. | Recovery |
| NFR-SYS-003 | Should | SR-OBS-001 | Measure service availability separately from job success rate. | Monitoring |
| NFR-REL-003 | Must | SR-REL-002 | Recover eligible safely recoverable abandoned executions within 60 s of recovery eligibility. | Recovery |
| NFR-SCH-004 | Must | SR-REL-002 | Resume scheduler operations within 30 s of controlled restart initiation. | Recovery |
| NFR-JOB-006 | Must | SR-REL-002 | Restore API readiness within 30 s of controlled restart initiation. | Recovery |
| NFR-MSG-002 | Must | SR-REL-002 | Resume dispatch within 60 s after broker connectivity is restored. | Recovery |
| NFR-MSG-003 | Must | SR-REL-002 | Resume outbox publishing within 60 s of controlled publisher restart initiation. | Recovery |
| NFR-SEC-001 | Must | SR-SEC-002 | All cross-application access tests shall reject unauthorized access without leaking data. | Security integration |
| NFR-SEC-002 | Must | SR-SEC-001 | Never store application API keys in recoverable plaintext. | Security inspection |
| NFR-SEC-003 | Must | SR-SEC-001 | No active secret appears in committed files or test fixtures. | Secret scan |
| NFR-SEC-004 | Must | SR-SEC-002 | Redact credentials and sensitive data from logs and error outputs. | Security integration |
| NFR-SEC-005 | Must | SR-SEC-001 | Require TLS for non-local API access. | Deployment verification |
| NFR-SEC-006 | Must | SR-SEC-002 | Enforce documented input and payload limits. | Boundary test |
| NFR-OBS-001 | Must | SR-OBS-001 | Correlate execution and attempt logs by stable identifiers. | Integration |
| NFR-OBS-002 | Must | SR-OBS-001 | Expose documented counters, histograms and gauges without high-cardinality labels. | Integration |
| NFR-OBS-003 | Must | SR-OBS-001 | Distinguish process liveness, database readiness and broker degradation. | Fault injection |
| NFR-OBS-004 | Should | SR-OBS-002 | Correlate distributed spans across enabled components. | Integration |
| NFR-SYS-004 | Must | SR-SYS-001 | Keep core scheduling and domain logic independent of concrete infrastructure. | Architecture review |
| NFR-SYS-005 | Must | SR-SYS-003 | Record significant architecture decisions in version-controlled ADRs. | Review |
| NFR-SYS-006 | Must | SR-SYS-001 | Build without blocking diagnostics. | Build |
| NFR-SYS-007 | Must | SR-SYS-002 | Reach at least 80% line coverage in core domain code. | Coverage report |
| NFR-SYS-008 | Must | SR-SYS-002 | Pass all mandatory automated tests before validated release. | CI report |
| NFR-SCH-005 | Must | SR-SYS-002 | Verify scheduling rules against deterministic controllable time. | Unit test |
| NFR-OPS-001 | Must | SR-OPS-002 | Automate build and required tests in CI. | CI run |
| NFR-EXE-003 | Must | SR-EXE-001 | Add a registered internal handler without modifying core scheduling logic. | Architecture / integration |
| NFR-EXE-004 | Must | SR-EXE-001 | Provide extension boundaries for later executor types without redesigning the scheduler. | Architecture review |
| NFR-OPS-002 | Must | SR-OPS-001 | Reproduce local setup on a clean supported machine. | Setup test |
| NFR-OPS-003 | Must | SR-OPS-001 | Externalize environment-specific configuration. | Configuration review |
| NFR-OPS-004 | Must | SR-OPS-003 | Run all mandatory MVP functions without paid cloud dependencies. | Setup test |


### 6.1 Reference benchmark environment and workload

Reference target: 4 logical CPU cores, 8 GB usable RAM, SSD, local containers, one API and scheduler and one/two/three workers; same configuration and per-worker concurrency for comparisons. Record OS, runtime, database/broker versions, limits, data sizes and dependency health. Warm up 30 s; sustained runs at least 5 minutes and at least three repetitions. For BW01, use a finite 10,000-job reconciliation run separately from sustained throughput repetitions, or repeat batches to satisfy duration. The precise workload generator, arrival rates, duration thresholds and reference hardware availability are to be confirmed before benchmarking.

| Workload | Description |
| --- | --- |
| BW01 | 10,000 lightweight deterministic jobs; reconcile IDs and measure throughput |
| BW02 | 1,000 simulated asynchronous I/O jobs (~1 s each); compare one and three workers |
| BW03 | 1,000 fixed CPU workload jobs; measure saturation and overhead |
| BW04 | 1,000 jobs with controlled transient/permanent failure |
| BW05 | 1,000 delayed/recurring scheduling occurrences |
| BW06 | 1,000 accepted jobs with explicitly injected process/broker failures |

Report percentile method (nearest rank), throughput (completed or accepted per measurement interval, identified separately), scheduling lateness (durable eligibility/dispatch intent time minus due time; distinguish queue-to-start delay), failure classifications, CPU/RAM, backlog, speedup = T3/T1 and efficiency = speedup/3. Recovery targets measure time from stated trigger to resumption, not full backlog drainage. RPO target zero lost accepted jobs applies only to stated failure model; no disk disaster claim. Business validation failures affect job success rate but are not necessarily platform unreliability. Targets are SLO-style goals, not contractual SLAs.

### 6.2 Security and operational signals

Require scoped active API keys, high entropy and non-recoverable storage, TLS for non-local traffic, input limits, sanitized errors, authorization on nested resource access and least privilege. Credential provisioning and operational access boundary must be designed before release. Do not log raw keys, sensitive payloads or secret exception details. Default 404 for foreign/missing object to avoid enumeration; 403 for authenticated forbidden operation/handler. Human access and audit management later.

| Instrument | Type |
| --- | --- |
| kovan.jobs.accepted | Counter |
| kovan.executions.started / succeeded / failed | Counters |
| kovan.execution.attempts | Counter |
| kovan.retries.scheduled | Counter |
| kovan.messages.duplicates | Counter |
| kovan.execution.duration | Histogram |
| kovan.scheduling.latency | Histogram |
| kovan.dispatch.latency | Histogram |
| kovan.queue.latency | Histogram |
| kovan.executions.active | UpDownCounter |
| kovan.outbox.pending | Gauge |

Use bounded metric dimensions; application, job, execution or attempt identifiers belong in authorized correlated logs, not high-cardinality metric labels. API readiness requires durable acceptance dependencies; broker outage degrades dispatch, not necessarily the API. Liveness measures process viability. Expose dependency detail only within a trusted operational boundary.

## 7. Use cases and internal scenarios

External actors include client applications, trusted technical administrators, operators/collectors and probes. The scheduler and workers are internal components, not external actors. Human UI roles and management API capabilities are deferred. The catalogue has 23 use cases; the detailed MVP subset below contains the 10 entries classified Must in the catalogue (earlier planning summary stated 11; count reconciled rather than adding a new use case).

| ID | Priority | Primary actor | Use case | Backlog |
| --- | --- | --- | --- | --- |
| UC-01 | Must | Technical administrator (trusted provisioning) | Register client application | US-APP-001 |
| UC-02 | Must | Client application | Create immediate job | US-SCH-001 |
| UC-03 | Must | Client application | Create delayed job | US-SCH-002 |
| UC-04 | Must | Client application | Create recurring job | US-SCH-003 |
| UC-05 | Could | Client application | Create continuation job | US-SCH-006 |
| UC-06 | Should | Developer | Update job definition | US-JOB-005 |
| UC-07 | Should | Developer / Operator | Cancel execution | US-JOB-006 |
| UC-08 | Should | Developer | Pause recurring job | US-SCH-004 |
| UC-09 | Should | Developer | Resume recurring job | US-SCH-004 |
| UC-10 | Must | Client application | View job status | US-JOB-003 |
| UC-11 | Must | Client application | View execution history | US-OBS-001 |
| UC-12 | Should | Developer / Operator | Retry failed execution | US-REL-002 |
| UC-13 | Should | Operator | View dead-letter jobs | US-REL-003 |
| UC-14 | Should | Operator | Replay dead-letter job | US-REL-003 |
| UC-15 | Should | DevOps | Monitor worker health | US-WRK-002 |
| UC-16 | Must | DevOps / trusted collector | View system metrics | US-OBS-003 |
| UC-17 | Could | Client application | Create HTTP job | US-HTTP-001 |
| UC-18 | Should | Administrator | Manage API keys | US-APP-002 |
| UC-19 | Should | Administrator | Manage human users and roles | US-SEC-003 |
| UC-20 | Should | Administrator / Operator | View audit logs | US-OBS-005 |
| UC-21 | Must | Client application | Submit jobs idempotently | US-JOB-004 |
| UC-22 | Must | Client application | View attempt details | US-OBS-002 |
| UC-23 | Must | DevOps / health probe | Check system health | US-OBS-004 |

### UC-01 — Register client application

- **Primary actor:** Technical administrator (trusted provisioning)
- **Trigger:** A technical administrator initiates trusted provisioning.
- **Preconditions:** Trusted operational identity, registry persistence available.
- **Main success flow:**
  1. Validate app registration data
  2. allocate unique application ID
  3. provision scoped credential securely
  4. persist registration
  5. return non-secret reference and credential once as appropriate.
- **Alternative flows:** Reject or safely resolve duplicate registration under provisioning policy.
- **Exception flows:** Invalid data or untrusted caller; persistence failure.
- **Success postconditions:** Application ID and credential scope securely recorded.
- **Failure postconditions:** No partial registration or credential disclosure.
- **Traceability:** US-APP-001 (see RTM for linked requirements and verification).

### UC-02 — Create immediate job

- **Primary actor:** Client application
- **Trigger:** Client submits immediate job.
- **Preconditions:** Valid application credentials and job creation permission.
- **Main success flow:**
  1. Authenticate
  2. authorize handler
  3. validate input and optional key
  4. persist definition, eligible execution and intent atomically
  5. respond 202 with ID.
- **Alternative flows:** Broker offline: still accept after durable commit and publish later; equivalent key resolves original reference.
- **Exception flows:** 400 validation; 401 credentials; 403 permission; 409 key conflict; 503 persistence unavailable.
- **Success postconditions:** Work durable and eligible, not necessarily dispatched or completed.
- **Failure postconditions:** No new records on validation/conflict; failed transaction creates no partial job.
- **Traceability:** US-SCH-001 (see RTM for linked requirements and verification).

### UC-03 — Create delayed job

- **Primary actor:** Client application
- **Trigger:** Client submits delayed job with future UTC due time.
- **Preconditions:** Authenticated client, allowed handler, valid request.
- **Main success flow:**
  1. Validate future UTC timestamp and payload
  2. scope ownership
  3. persist definition and scheduled execution atomically
  4. return 202
  5. scheduler dispatches only when due.
- **Alternative flows:** Overdue accepted execution becomes eligible following scheduler restart.
- **Exception flows:** 400 invalid or past time; 401/403; 409 conflict; 503 persistence unavailable.
- **Success postconditions:** Unique job ID, durable scheduled time, no early eligibility.
- **Failure postconditions:** No partial job or premature dispatch.
- **Traceability:** US-SCH-002 (see RTM for linked requirements and verification).

### UC-04 — Create recurring job

- **Primary actor:** Client application
- **Trigger:** Client submits recurring job.
- **Preconditions:** Authenticated client, permitted handler, valid configuration.
- **Main success flow:**
  1. Validate supported cron and future occurrence
  2. calculate next due in UTC
  3. persist definition and schedule cursor
  4. return 202
  5. materialize occurrences when due.
- **Alternative flows:** Misfire and overlap follow default rules, recording skipped occurrence where applicable.
- **Exception flows:** 400 invalid cron; 401/403; 409 conflict; 503 persistence failure.
- **Success postconditions:** Definition and cursor durable; no speculative future executions.
- **Failure postconditions:** No invalid schedule or partial definition.
- **Traceability:** US-SCH-003 (see RTM for linked requirements and verification).

### UC-10 — View job status

- **Primary actor:** Client application
- **Trigger:** Client requests job status.
- **Preconditions:** Valid credentials, read permission.
- **Main success flow:**
  1. Authenticate
  2. derive app scope
  3. fetch owned definition and authorized status summary
  4. sanitize result
  5. return 200.
- **Alternative flows:** Return valid schedule with no execution yet for recurring job.
- **Exception flows:** 401 invalid key; 404 missing/foreign object; 403 operation forbidden.
- **Success postconditions:** Only authorized status information returned.
- **Failure postconditions:** No state mutation or disclosure.
- **Traceability:** US-JOB-003 (see RTM for linked requirements and verification).

### UC-11 — View execution history

- **Primary actor:** Client application
- **Trigger:** Client requests execution history.
- **Preconditions:** Authenticated actor with read permission.
- **Main success flow:**
  1. Authenticate
  2. derive scope
  3. validate owned job
  4. validate filters and pagination
  5. apply stable ordering and page boundaries
  6. return 200 and bounded result.
- **Alternative flows:** No matching rows for an owned job: 200 empty; absent page parameters: defaults.
- **Exception flows:** 400 invalid pagination; 401 invalid credentials; 404 foreign or missing job; 403 forbidden operation.
- **Success postconditions:** Only scoped history returned with correct pagination.
- **Failure postconditions:** No data disclosure or history modification.
- **Traceability:** US-OBS-001 (see RTM for linked requirements and verification).

### UC-16 — View system metrics

- **Primary actor:** DevOps / trusted collector
- **Trigger:** Trusted operator or collector requests metrics.
- **Preconditions:** Operational trust boundary, metrics collection enabled.
- **Main success flow:**
  1. Authorize operational access
  2. collect counters, histograms and gauges
  3. expose configured metric format
  4. avoid sensitive labels
  5. return read-only metrics.
- **Alternative flows:** Zero traffic yields valid initialized or absent-series metrics per exporter contract.
- **Exception flows:** Untrusted access denied; unavailable collector reported without claiming metric availability.
- **Success postconditions:** Signals available for interpreting workload and reliability.
- **Failure postconditions:** No protected payload or secret exposure.
- **Traceability:** US-OBS-003 (see RTM for linked requirements and verification).

### UC-21 — Submit jobs idempotently

- **Primary actor:** Client application
- **Trigger:** Client submits a request with Idempotency-Key.
- **Preconditions:** Authenticated application, allowed operation and handler, valid request.
- **Main success flow:**
  1. Normalize behavior-affecting fields
  2. derive scoped key and fingerprint
  3. atomically check/reserve key with job creation
  4. commit required records
  5. return original accepted reference.
- **Alternative flows:** Equivalent replay within retention: original reference even if first response lost; same key other app: independent.
- **Exception flows:** 409 different fingerprint; 400 malformed key/request; 503 persistence unavailable; 401/403 authorization.
- **Success postconditions:** At most one new job per equivalent scoped key during retention.
- **Failure postconditions:** Non-equivalent request creates no duplicate or override.
- **Traceability:** US-JOB-004 (see RTM for linked requirements and verification).

### UC-22 — View attempt details

- **Primary actor:** Client application
- **Trigger:** Client requests execution attempt details.
- **Preconditions:** Valid credentials and read permission.
- **Main success flow:**
  1. Authenticate
  2. enforce execution ownership
  3. validate requested page if listing
  4. retrieve attempt history
  5. sanitize diagnostics
  6. return 200.
- **Alternative flows:** Owned execution with no attempts yields empty list.
- **Exception flows:** 401 invalid key; 404 foreign or missing execution; 403 forbidden operation; 400 invalid parameters.
- **Success postconditions:** Attempt records and safe diagnostics available.
- **Failure postconditions:** Read-only; no unauthorized detail disclosed.
- **Traceability:** US-OBS-002 (see RTM for linked requirements and verification).

### UC-23 — Check system health

- **Primary actor:** DevOps / health probe
- **Trigger:** Probe requests liveness/readiness.
- **Preconditions:** Probe allowed under operational access policy.
- **Main success flow:**
  1. Evaluate process liveness
  2. assess database readiness
  3. report broker dependency degradation separately
  4. publish health status
  5. return appropriate status (e.g. ready 200, not ready 503).
- **Alternative flows:** Broker unavailable while durable acceptance remains possible: API ready, dispatch degraded.
- **Exception flows:** Database unavailable: not ready; unauthorized detailed endpoint denied.
- **Success postconditions:** Signals reflect component-specific ability to serve.
- **Failure postconditions:** No secret or overly detailed dependency errors disclosed.
- **Traceability:** US-OBS-004 (see RTM for linked requirements and verification).

### 7.1 Internal system scenario catalogue

| ID | Scenario | Primary work item |
| --- | --- | --- |
| IS-01 | Detect due executions | TE-SCH-001 |
| IS-02 | Materialize recurring occurrences | TE-SCH-001 |
| IS-03 | Publish pending outbox messages | TE-MSG-002 |
| IS-04 | Claim and execute job | TE-REL-002 |
| IS-05 | Schedule automatic retry | US-REL-001 |
| IS-06 | Recover abandoned execution | TE-REL-005 |
| IS-07 | Handle duplicate delivery | TE-REL-003 |
| IS-08 | Recover missed schedule | TE-SCH-002 |
| IS-09 | Enforce cooperative timeout | TE-EXE-004 |
| IS-10 | Handle graceful shutdown | TE-WRK-001 |


- IS-01/02: Transactionally detect due work, materialize unique occurrences or eligible transitions and dispatch intent; advance recurring cursor safely.
- IS-03: Read pending outbox entries, publish persistent message, confirm acceptance/routing, record completion; tolerate crash-induced republish.
- IS-04: Receive message, validate state/eligibility, atomically claim and record attempt; resolve registered handler, execute and persist outcome before ACK.
- IS-05: Classify failed attempt; if safe and attempts remain, persist next retry and state; otherwise terminal failure or containment.
- IS-06: Identify expired ownership, fence stale updates; recover only safe eligible executions. Durably contain an uncertain outcome with visible sanitized history and deny unsafe retry and overlap until resolved.
- IS-07: Inspect current durable state on redelivery; terminal duplicate is ACKed without handler invocation.
- IS-08: Classify missed occurrences using the strict lateness threshold, coalesce them with Fire Once Now, evaluate the recovery candidate before normal due occurrences, apply Skip to each candidate, persist skipped outcomes and retain original schedule continuity.
- IS-09: Signal cooperative cancellation and grace handling, distinguish timeout from confirmed termination.
- IS-10: Stop new claims on shutdown; safely settle active work or leave durable recovery path.

## 8. Proposed external interface

This is an operation map, not yet an OpenAPI contract.

| Operation | Proposed endpoint | Main success |
| --- | --- | --- |
| Create immediate, delayed, recurring; optional idempotency key | POST /api/v1/jobs | 202 Accepted after durable commit; job reference |
| Get job/status | GET /api/v1/jobs/{id} | 200 OK |
| Get execution history | GET /api/v1/jobs/{id}/executions | 200 OK paginated |
| List attempts | GET /api/v1/executions/{id}/attempts | 200 OK paginated |
| Inspect operational signals | GET /metrics | 200 when permitted |
| Probe liveness | GET /health/live | 200 when live |
| Probe readiness | GET /health/ready | 200 ready / 503 not ready |

Trusted application provisioning is required but its interface (CLI, bootstrap or protected admin operation) remains open. 400 invalid input, 401 absent/invalid credential, 403 forbidden operation/handler, 404 missing/foreign object, 409 idempotency conflict, 503 unavailable persistence. 202 is acceptance, not completion. Response DTOs, schema, error format, sorting tie-breaker, filtering and pagination contract, key header format, and status endpoint representation will be defined during API design. A recurring job may have no executions yet.

## 9. Verification and release criteria

The RTM links business/stakeholder objectives, functional and non-functional requirements, business rules, use cases, backlog and planned verification. A requirement is Verified only when applicable evidence passes; planned tests do not count. Tests include domain unit, real database/broker integration, concurrency, recovery, security, build, CI, clean setup, load and documentation review. Return to the charter's AC-01–AC-18 and DoD before release. All mandatory acceptance and regression tests plus security/recovery gates must pass. Unmet provisional targets require investigation and explicit change control, not silent acceptance.

## 10. Open decisions and change control

See RTM gap register. Uncertainty containment and recovery-first scheduling are approved behaviors; their concrete state representation, recovery identity, ownership transitions, storage design and test protocols remain open. Other decisions include idempotency fingerprint/retention mechanics, provisioning and operational trust, API contracts, process boundaries, storage constraints, dependencies and benchmark protocol. Architecture decisions go into ADRs; open decisions block the relevant work from Ready. No requirement is claimed implemented or verified in this SRS.

## 11. Approval

Phase 2.1–2.8 decisions and the Phase 2.10 eight-item requirements baseline quality gate were approved by the project developer. The developer additionally approved Safe Recovery & Containment and recovery-first misfire/overlap behavior on 2026-12-27. The existing submission idempotency behavior is now explicitly identified as FR-JOB-011; the 23-use-case catalogue contains 10 Must, 11 Should and 2 Could. The approved MVP scope is unchanged.

Requirements Baseline v1.0 is approved for architecture and design. Detailed criterion-level verification, stakeholder validation and relevant open technical decisions remain outstanding; they must not be mistaken for release readiness.

Document changes after baseline: 1.1 for a minor approved revision, 2.0 for a major approved revision. Correct editorial errors through normal documentation commits; changes to behavior, scope or quality targets require impact analysis and a recorded decision. Preserve stable IDs and synchronize the associated charter, backlog and RTM as applicable.
