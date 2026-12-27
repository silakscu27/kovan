# Kovan — Software Architecture Document

> Schedule. Execute. Scale.

| Property | Value |
| --- | --- |
| Product | Kovan — Distributed Job Scheduling Platform |
| Document version | 1.0 (review candidate) |
| Date | 2026-12-27 |
| Status | Phase 3.1–3.14 decisions accepted; Phase 3.15 review pending |
| Requirements baseline | v1.0, approved 2026-12-27 |
| Target release | MVP v1.0.0 |
| Owner | Project developer |

This document records the system architecture and the engineering rationale for the approved requirements. It is an architecture baseline candidate, not an implementation report. All diagrams describe intended behavior, not a deployed system.

**Precedence:** The [Project Charter](01-project-charter.md), [SRS](02-software-requirements-specification.md), [Product Backlog](03-product-backlog.md) and [RTM](04-requirements-traceability-matrix.md) remain authoritative for scope, requirement identities, priorities and planned verification. The [ADR catalogue](adr/README.md) records accepted architecture choices. The [Architecture Review](06-architecture-review.md) records checks, unresolved detailed-design work and the approval gate. Proposed refinements in this document do not change the requirements baseline.

## 1. Architecture drivers and system boundary

Kovan is an API-first, multi-application scheduler for a single organization. It manages durable intake, scheduling, dispatch, execution coordination, retry, history, recovery and operational visibility. Client applications submit requests; registered internal .NET handlers own business rules and external side effects. A handler is trusted application code, not a user-uploaded script. The architecture preserves extension boundaries for a later HTTP executor without implementing that executor in the MVP.

| Driver | Architectural response | Primary sources |
| --- | --- | --- |
| Reliability first | Commit before acceptance; persistent outbox; state-based consumption; bounded safe retry | BR-SYS-003, FR-JOB-004, FR-MSG-003–007, FR-REL-001–010 |
| Independent execution scaling | Separate API, background and worker processes; competing consumers; bounded concurrency | BR-SYS-004, FR-WRK-001–003, NFR-WRK-001–003 |
| Maintainability and extensibility | Clean Architecture; pragmatic CQRS; registered handlers; infrastructure ports | BR-SYS-007, NFR-SYS-004, NFR-EXE-003–004 |
| Application isolation | Scoped API-key identity and resource/handler checks | BR-SYS-006, FR-APP-001–004, FR-SEC-001–005 |
| Visibility | Durable history, correlated logs, measured latency, dependency-specific health | BR-SYS-005, FR-OBS-001–005, NFR-OBS-001–003 |
| Reproducibility and cost | Docker Compose, free local tooling, versioned configuration and CI | NFR-OPS-001–004 |

### 1.1 System context (C4-style level 1)

```mermaid
flowchart LR
    C1["Client application A (ERP)"]
    C2["Client application B (CRM)"]
    Admin["Trusted technical administrator"]
    Ops["Trusted operator / collector / probe"]
    K["Kovan — scheduling platform"]
    External["Business systems / controlled demo effects"]
    C1 -->|"Authenticated REST requests"| K
    C2 -->|"Authenticated REST requests"| K
    Admin -->|"Controlled provisioning"| K
    Ops -->|"Health, metrics, operational logs"| K
    K -->|"Business operations via registered handler"| External
```

Clients cannot access each other's resources by default. Administrators and operational collectors use an explicitly trusted boundary, not a general public registration endpoint. Human JWT/RBAC, dashboard, external executor, manual retry, cancellation, pause/resume, priority, DLQ/replay, heartbeat monitoring and distributed tracing remain post-MVP. No multi-tenant SaaS, workflow DAG engine, Kubernetes, multi-region HA or dynamic autoscaling is included.

### 1.2 Delivery assumptions and limits

- PostgreSQL committed data and durable broker storage survive the defined process-level failure tests. No claim of disaster recovery, broker cluster HA, zero downtime, or protection from permanent storage loss.
- Transport is at-least-once under documented durability and eventual recovery assumptions. Message duplication is expected; the platform cannot guarantee exactly-once external side effects.
- Uncertainty is a valid outcome. An expired lease or cancellation signal is not proof that old work stopped. Recover only when safe; otherwise contain and expose unresolved execution.
- API acceptance means records are durable, not that business work has started or succeeded.
- UTC, synchronized clocks, bounded concurrency, eventual restoration of temporary dependencies and adequate persistence capacity are assumed. Validate hardware and workload assumptions before claiming target performance.

## 2. Architecture style and structure

Use a modular application with a shared domain/application core and three independently deployable process types, not autonomous database-per-service microservices. This reduces distributed transaction boundaries and preserves the ability to scale workers separately. All process types share one logical PostgreSQL source of truth; this is an intentional coupling and potential bottleneck.

**Clean Architecture:** Domain is independent of framework, EF Core and messaging. Application contains use-case orchestration, command/query handlers and ports. Infrastructure implements persistence, messaging, clocks, telemetry and host integrations. Executable hosts are composition roots. CQRS separates command intent and projections without a separate read database, event sourcing or a mandatory mediator.

```mermaid
flowchart TD
    API["Kovan API Host"] --> APP["Application"]
    BG["Kovan Background Host"] --> APP
    WK["Kovan Worker Host"] --> APP
    API --> INF["Infrastructure"]
    BG --> INF
    WK --> INF
    INF --> APP
    APP --> DOM["Domain"]
    INF --> DOM
    HAND["Registered handler implementations"] --> APP
    WK --> HAND
```

Arrows represent source-code dependencies, not runtime message flow. Domain must not reference outer layers. Infrastructure depends on abstractions; dependency injection supplies implementations. Hosts may reference Infrastructure only to configure adapters and composition. Avoid generic repositories over every table or a custom mediator merely for pattern conformity. A narrow persistence contract for atomic claim and transactions is intentionally more expressive than CRUD.

**Proposed solution layout (names may be finalized during project setup):**

```text
src/
  Kovan.Domain/
  Kovan.Application/
  Kovan.Infrastructure/
  Kovan.Api/
  Kovan.Background/
  Kovan.Worker/
  Kovan.JobHandlers/          # registered examples / business implementations
tests/
  Kovan.UnitTests/
  Kovan.ArchitectureTests/
  Kovan.IntegrationTests/
  Kovan.EndToEndTests/
docs/
  adr/
```

Configuration, dependency registration, hosted-service lifetime management and operational endpoint wiring belong to hosts. Business behavior remains in the core; concrete handler implementations are not dependencies of scheduling logic. Exact project and namespace layout is a Phase 4/foundation decision.

### 2.1 Logical domain boundaries

| Logical module | Responsibility | Outside responsibility |
| --- | --- | --- |
| Job & Scheduling | JobDefinition, type, schedule, next occurrence, misfire and overlap policy | Running business handlers |
| Execution & Reliability | Execution state, attempts, retry classification, ownership, fencing, recovery | Client authentication, business rules |
| Application Access | Application identity, credentials, allowed operations and handler authorization | Scheduler policy |
| Infrastructure adapters | Persistence, outbox publication, broker consumption, diagnostics | Domain state-transition decisions |

These are bounded logical modules, not separate deployed services. Invariants spanning a definition, execution and dispatch intent must be protected in a short PostgreSQL transaction, not enforced solely by an in-memory aggregate. Read-side queries project individual records and paginate; never load thousands of execution/attempt children merely to manage a definition.

## 3. Runtime architecture

### 3.1 Container view (C4-style level 2)

```mermaid
flowchart LR
    Client["Client applications"]
    API["API Host — ASP.NET Core"]
    subgraph BG["Background Host — .NET Generic Host"]
        S["Scheduler"]
        O["Outbox Publisher"]
        R["Recovery Service"]
    end
    DB[("PostgreSQL — source of truth")]
    MQ["RabbitMQ — durable direct exchange and work queue"]
    subgraph Workers["Worker Hosts — independently scalable"]
        W1["Worker 1"]
        W2["Worker 2"]
        W3["Worker 3"]
    end
    Obs["Trusted logs / metrics / health"]
    Client -->|"REST / API key"| API
    API -->|"Durable command / scoped query"| DB
    S -->|"Due work + intent / next cursor"| DB
    R -->|"Expired ownership / safe recovery"| DB
    O -->|"Claim intent / persist publication result"| DB
    O -->|"Persistent publish; confirm + routing"| MQ
    MQ -->|"Delivery / manual ACK"| W1
    MQ -->|"Delivery / manual ACK"| W2
    MQ -->|"Delivery / manual ACK"| W3
    W1 -->|"Claim / renew / settle"| DB
    W2 -->|"Claim / renew / settle"| DB
    W3 -->|"Claim / renew / settle"| DB
    API -.-> Obs
    BG -.-> Obs
    Workers -.-> Obs
```

| Host | Responsibilities | Scaling and failure isolation |
| --- | --- | --- |
| API | Authentication, authorization, validation, durable submission, scoped queries, OpenAPI | Scale independently; does not run handlers or synchronously publish jobs |
| Background | Scheduler, Outbox Publisher, Recovery Service as separate loops | Start with one process; loops have independent cancellation/error handling. Database invariants protect against duplicate processing even if another process is introduced |
| Worker | Broker consumption, claim, handler resolution, execution, lease renewal, result/ACK | At least three instances in validation; scale without redeploying API. Limit concurrency to 4 per worker by default |
| PostgreSQL | Job definitions, schedules, executions, attempts, idempotency, applications, outbox | Shared persistent transactional state. All valid finalization must be checked here |
| RabbitMQ | Deliver small execution notifications to competing workers | Durable queue, persistent messages and confirms; not the scheduler or business state store |

### 3.2 Component view (C4-style level 3)

```mermaid
flowchart LR
    subgraph Api["API Host"]
        Auth["API key authentication + scope"]
        End["Job endpoints"]
        C["Command handlers"]
        Q["Query handlers"]
        Auth --> End
        End --> C
        End --> Q
    end
    subgraph Background["Background Host"]
        Poll["Due-work poller"]
        Policy["Occurrence / misfire / overlap policies"]
        Publisher["Outbox publisher"]
        Recover["Recovery coordinator"]
        Poll --> Policy
    end
    subgraph Worker["Worker Host"]
        Con["Message consumer"]
        Claim["Claim + fencing"]
        Runner["Execution coordinator"]
        Registry["Handler registry"]
        Handler["Registered handler"]
        Con --> Claim --> Runner --> Registry --> Handler
        Runner -->|"settle / renew"| Claim
    end
    DB[("PostgreSQL adapters")]
    Bus["RabbitMQ adapter"]
    C --> DB
    Q --> DB
    Policy --> DB
    Publisher --> DB
    Publisher --> Bus
    Recover --> DB
    Bus --> Con
    Claim --> DB
```

Use a fresh service scope per bounded unit of work; do not share an EF Core DbContext across concurrent invocations. Reuse broker connections with appropriately isolated channels and bounded publishing/consuming; lifecycle and threading details will be validated against the selected client version. Fail background loops with an observable state; do not allow one long handler or dependency outage to silently stop scheduling.

## 4. Domain and execution model

| Entity / value | Architectural responsibility |
| --- | --- |
| ClientApplication | Stable identity, active status and allowed operations/handlers |
| API credential | Scoped, non-recoverable credential verifier; not a recoverable secret |
| JobDefinition | Owner, logical handler identifier, validated payload, schedule and execution configuration |
| JobExecution | One logical occurrence, immutable configuration snapshot, current state, dispatch identity, ownership and timing |
| ExecutionAttempt | One-based attempt within execution, outcome/timestamps and sanitized diagnostics |
| OutboxMessage | Durable dispatch intent/envelope, publication progress and retry bookkeeping |
| SubmissionIdempotencyRecord | Application + operation + key, request fingerprint, accepted reference, expiry metadata |
| RetryPolicy | Value object: max attempts, initial delay, multiplier, cap, jitter |
| Schedule policy / timeout | Value-based domain policies with validated values |

```mermaid
erDiagram
    CLIENT_APPLICATION ||--o{ API_CREDENTIAL : owns
    CLIENT_APPLICATION ||--o{ JOB_DEFINITION : owns
    CLIENT_APPLICATION ||--o{ SUBMISSION_IDEMPOTENCY_RECORD : scopes
    JOB_DEFINITION ||--o{ JOB_EXECUTION : materializes
    JOB_EXECUTION ||--o{ EXECUTION_ATTEMPT : records
    JOB_EXECUTION ||--o{ OUTBOX_MESSAGE : dispatches
```

This is a conceptual relationship model, not an ERD with final SQL types, foreign keys or migration design. Definition has zero or many executions; execution has zero or many attempts. A recurring definition may have no materialized occurrences. Retry adds an attempt to the same execution, not a new definition or logical occurrence. The payload and relevant policy values are snapshotted on execution materialization. History and terminal facts cannot be overwritten.

**Aggregate boundary:** keep JobDefinition and JobExecution independently loadable. Execution lifecycle commands coordinate current attempt, ownership and state; query history using explicit pagination. Domain guards protect transitions, while database constraints and conditional updates protect cross-process races.

### 4.1 Conceptual state machine with recovery containment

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
    Running --> RecoveryRequired
    RetryScheduled --> Queued
    RecoveryRequired --> RetryScheduled: only with established retry safety and attempts remaining
    RecoveryRequired --> Succeeded: only with authoritative confirmed outcome
    RecoveryRequired --> Failed: only with authoritative safe finalization
    Succeeded --> [*]
    Failed --> [*]
    Skipped --> [*]
```

RecoveryRequired is the accepted non-terminal containment representation at architecture level. Its entry/exit transactions and authorized evidence or resolver mechanism remain detailed design. The MVP does not promise a manual recovery UI or arbitrary operator override. An implementation may leave uncertainty durably contained until a supported safe resolution exists. No ordinary consumer can claim RecoveryRequired or reopen terminal states. Lease expiry, cancellation and exhausted budget alone do not justify terminal failure of an uncertain effect. A trusted confirmed result must not be confused with a stale worker write.

Created is a conceptual lifecycle entry, which may be transient within the acceptance transaction; the API must not expose an incomplete commit as accepted. Queued means durable dispatch intent, not proof of broker delivery. Skipped represents recorded recurring occurrence suppression, with scheduled time and reason. Attempt count/number advances on atomic claim; if a crash occurs immediately after the claim, the allocated attempt may show interrupted/unknown invocation rather than falsely claiming the handler actually ran. Exact operational accounting and transition guards are a Phase 4 requirement.

## 5. Data, transactions and distributed coordination

PostgreSQL is authoritative. Use EF Core for normal entity mapping and queries; use targeted Npgsql/SQL for conditional claim, cursor locking, and operations that need explicit concurrency control. Keep the isolation and affected-row checks explicit. Candidate implementations use short transactions, row locks, conditional updates and appropriate unique indexes, rather than C# lock across processes, Redis or broker state as the ownership authority.

| Transaction boundary | Atomic changes |
| --- | --- |
| Immediate acceptance | Valid authenticated definition + execution + idempotency record if supplied + outbox |
| Delayed acceptance | Definition + scheduled execution + optional idempotency record |
| Recurring acceptance | Definition + next UTC cursor + optional idempotency record; no speculative execution |
| Due-work evaluation | Eligible execution/occurrence state + next cursor if recurring + outbox when dispatch eligible; skipped metadata when suppressed |
| Worker claim | Current eligibility and dispatch identity check + ownership/version + lease + unique numbered attempt |
| Worker settlement | Current ownership/version check + outcome + attempt result + retry due or terminal/containment state |
| Recovery | Recheck abandoned ownership and safety; fence prior owner; persist safe retry or unresolved outcome |
| Publication result | Persist confirmed-and-routed outbox success, conditional on publication claim; uncertain results remain retryable |

No DB transaction remains open while waiting for a job handler, broker confirm or external service. Use local transactions plus durable hand-off rather than distributed transactions spanning PostgreSQL/RabbitMQ.

**Conceptual integrity keys (physical design pending):**

- Application ownership on every protected resource, directly or through enforced relations.
- Unique occurrence identity scoped to definition; recovery event identity must additionally cover coalesced missed occurrences and repeated recovery evaluation.
- Unique attempt number per execution, nonnegative/valid state/version, consistent UTC timestamps.
- Unique dispatch intent per eligible generation; stable message ID for repeated publication of the same intent.
- Unique retained submission key scoped to application and operation. Fingerprint normalization, expiry/reuse race and cleanup are designed before implementation.
- Index candidates: due scheduled/retry time, active recurring guard, lease expiry, pending outbox due, application-scoped listing and attempt/history order. Validate actual plans before optimizing.

### 5.1 Ownership and fencing

A delivery includes its ExecutionId and current dispatch identity. Claim succeeds only if the execution is Queued, eligible now, the message matches its active dispatch generation, no valid owner exists and the attempt budget permits a valid attempt. Apply one atomic conditional mutation, with attempt creation in the same transaction. A read-then-unconditional update is forbidden.

Ownership is scoped to the execution. Lease default 30 seconds; renew every 10 seconds using current owner and monotonically increasing ownership version. Use an authoritative UTC time source for lease comparisons (database time is a candidate); do not depend on local clocks alone for cross-process decisions. Renewal, settlement and recovery must verify the current owner/version and the applicable lease/state predicates. A recovery transition invalidates the previous owner. A stale attempt cannot mark success even if it finishes later.

A lease and fencing prevent stale platform mutations, not duplicate external effects. The handler receives stable execution operation identity; external idempotency/reconciliation and a safe concurrency contract are required where side effects cannot be proven absent. Maintain bounded, cooperative processing; a cancellation-resistant handler may continue consuming resources until it terminates or the process is isolated.

## 6. Scheduling architecture

The Scheduler is a persistent due-work scanner running as a hosted background service. It never invokes a handler. A timer only wakes the loop; PostgreSQL stores future timestamps and retry eligibility. Use UTC and supported standard five-field cron expressions, parsed/calculated by Cronos. Kovan implements eligibility, occurrence identity, misfire/overlap, persistence and dispatch; Cronos does not implement scheduling.

Candidate operational values (to validate in design): one-second polling cadence and batches of up to 100 with bounded transactions. Use cancelable wait, deterministic clock abstraction (TimeProvider) and backoff on unavailable dependencies. Avoid one timer thread per job and unbounded catch-up. Multiple competing scan iterations cannot duplicate a materialization. A single captured evaluation time and durable cursor ordering make recovery deterministic.

| Type | Acceptance | Due processing |
| --- | --- | --- |
| Immediate | Queued + dispatch intent atomically | Publisher dispatches without waiting for next due scan |
| Delayed | Scheduled execution with future UTC timestamp | When now >= due, transition to Queued with an outbox intent; overdue accepted delayed work is recovered |
| Recurring | Definition and next UTC cursor | Materialize a unique logical occurrence, snapshot, evaluate policy, advance cursor and store dispatch or skipped record atomically |
| Retry | Same execution, RetryScheduled, stored time | When due and safe, create a new dispatch generation without changing logical execution ID |

### 6.1 Misfire and overlap (approved requirements)

- Missed if evaluationTime minus dueTime is strictly greater than 60 seconds by default. Exactly at threshold is not misfire.
- Fire Once Now: coalesce missed recurrence set into at most one recovery candidate per recovery evaluation; process it before normal due occurrences. Normal due occurrences are processed in chronological order.
- Skip if a prior execution of the same definition is Queued, Running, RetryScheduled or unresolved and prevents safe overlap. Record skip with due time and reason; do not create an attempt for a skipped occurrence.
- Preserve original cron cadence. Persist cursor, recovery identity and occurrence changes together. Detect duplicate occurrence and recovery materialization through durable uniqueness and coordination.
- Example: at 12:30 restart on five-minute cadence, 12:05 through 12:25 are missed and coalesced; 12:30 is normal. Evaluate recovery first, then apply Skip to 12:30 if the recovery is active. Next normal occurrence is 12:35. If an earlier execution remains active, both candidates can be skipped.

Exact recovery key derivation, coalesced metadata, cursor algorithm, lock order, lookahead and batch boundaries are blocking detailed scheduling design decisions (GAP-010).

## 7. Messaging and job execution

RabbitMQ topology direction: durable direct exchange and durable work queue with competing independent consumers, persistent small messages, manual consumer ACK, and publisher confirmations plus successful routing. MVP does not implement priority queues, retry delay queues or business DLQ/replay. Exact exchange/queue/routing names, queue type and sizing are design/configuration decisions. Delivery does not carry raw job payloads or API credentials: worker retrieves the authorized execution snapshot from PostgreSQL. Proposed message contract: schema version, MessageId, ExecutionId, DispatchId (or equivalent generation), CorrelationId; add timestamps only if needed.

Outbox Publisher claims bounded pending intents in short transactions, publishes outside the transaction, and marks completion only after broker acceptance and successful routing (unroutable publications must not be marked successful). Publication uncertainty, failed results or process exit leave an eligible durable intent. Retry publishing uses same MessageId for the same intent; new business retry dispatch gets a new identity. A lost confirmation or confirmation-before-DB-crash can produce duplicate delivery; consumers must be safe. Publish leases/ownership, mandatory-return/confirmation coordination, backoff and safe cleanup require detailed design.

### 7.1 Immediate submission and successful execution

```mermaid
sequenceDiagram
    participant C as Client
    participant A as API
    participant D as PostgreSQL
    participant O as Outbox Publisher
    participant B as RabbitMQ
    participant W as Worker
    participant H as Handler
    C->>A: POST /api/v1/jobs
    A->>A: Authenticate, authorize, validate
    A->>D: Transaction: definition + execution + outbox + optional key
    D-->>A: Commit
    A-->>C: 202 Accepted + job reference
    O->>D: Claim pending intent
    O->>B: Persistent publish (stable MessageId)
    B-->>O: Confirm and successful routing
    O->>D: Mark published
    B->>W: Deliver
    W->>D: Atomic claim + ownership + attempt
    D-->>W: Valid claim
    W->>H: Execute outside DB transaction
    H-->>W: Success
    W->>D: Commit outcome with current ownership version
    D-->>W: Commit
    W->>B: ACK
```

Consumer delivery may occur before publication result is written; valid durable dispatch intent remains authoritative. The API response is not contingent on broker availability.

### 7.2 Consumer disposition

| Observed durable state | Action |
| --- | --- |
| Current eligible dispatch and successful claim | Invoke registered handler, persist result safely, then ACK |
| Terminal execution (Succeeded, Failed, Skipped) | ACK duplicate without claim or attempt |
| Active same execution with valid durable owner and recovery path | Do not invoke. ACK only if durable state/recovery makes disposition safe |
| Stale dispatch generation | Do not invoke. Safely ACK only with durable current disposition/recovery path |
| RetryScheduled or RecoveryRequired | Do not invoke old delivery; ACK only after confirming durable retry/containment path |
| DB unavailable / outcome write failed | Do not ACK a valid unsettled message; use bounded redelivery/reconnect handling and durable recovery |
| Invalid envelope or non-existing reference | Quarantine/reject only after classifying safely; preserve diagnostics and reconcile any accepted work; exact poison-message policy is a design gap |

The platform guarantees legal claim transitions, not one delivery. Broker requeue loops must be bounded to avoid hot spinning; recovery remains PostgreSQL-driven. Consumers limit in-flight messages and prefetch to align with bounded processing slots and avoid reserving unbounded work. On shutdown stop new claims, request cancellation as appropriate, settle safe outcomes, and leave unsettled messages/leases recoverable.

### 7.3 Handler boundary and cooperative timeout

Proposed interfaces (signatures are not final): a registered typed handler exposes a logical identifier, payload contract and async execution method receiving a context (ExecutionId, AttemptId, stable operation identity, cancellation token). Registry maps explicitly configured identifiers to trusted handler implementations. Client applications must be permitted to use the selected handler. No reflection from arbitrary names, arbitrary code or secrets inside message payload.

The execution coordinator owns claim, context, timeout, renewal, classification and settlement. Handler owns business operations and idempotent effects. Add a new registered handler without modifying core scheduler logic. Handler code may access infrastructure through its own authorized dependencies; no handler is allowed to mutate scheduler state arbitrarily.

Timeout default 60 seconds, configurable 1–3,600 seconds; cooperative grace default 10 seconds. TimeProvider enables deterministic tests. Signal cancellation and observe termination; do not start a concurrent unsafe retry after grace expires. If safe outcome cannot be established, durably contain. No thread-abort or claim that CancellationToken forcibly kills code.

## 8. Reliability and failure recovery

### 8.1 Retry

MaxAttempts includes initial attempt (default 3, configurable up to 10). Only classified retryable and safe failures trigger automatic retry when budget remains. Base delay for retry index r starting at 1 = min(300 seconds, 5 seconds × 2^(r−1)); apply bounded ±20% jitter and clamp to maximum. Persist computed retry time once. Permanent failures are not retried; exhausted attempts are Failed only when safe to finalize. Do not use delayed in-memory tasks or broker delay queues as retry authority.

```mermaid
flowchart TD
    F["Attempt failed or interrupted"] --> Safe{"Outcome and repetition safe?"}
    Safe -->|"No / unknown"| U["RecoveryRequired — durable containment"]
    Safe -->|"Yes"| R{"Retryable and attempts remain?"}
    R -->|"Yes"| P["Persist RetryScheduled and NextRetryAt"]
    R -->|"No"| T["Persist safe terminal outcome"]
    P --> S["Scheduler detects due retry"]
    S --> O["New dispatch intent"]
    U --> E["Expose sanitized unresolved history; no unsafe claim or overlap"]
```

### 8.2 Crashes and uncertainty

```mermaid
sequenceDiagram
    participant A as Worker A
    participant D as PostgreSQL
    participant X as External business system
    participant R as Recovery Service
    participant B as Worker B
    A->>D: Claim version 7
    A->>X: Business operation
    X-->>A: Outcome may be unknown to platform
    Note over A: Crash or loss of ownership
    R->>D: Detect expired ownership; fence stale writer
    alt Retry established safe
        R->>D: Commit safe retry eligibility
        Note over R,B: Scheduler and outbox dispatch when due
        B->>D: Claim newer version + new attempt
    else Unsafe or unresolved
        R->>D: Commit RecoveryRequired + diagnostics
        Note over D,B: No new unsafe attempt, no unsafe overlap
    end
    A->>D: Late stale settlement (version 7)
    D-->>A: Reject stale update
```

RecoveryService scans expired ownership, rechecks conditions transactionally, invalidates prior owner, assesses persisted facts and handler safety policy, then persists safe retry or containment. A lease expiry alone is never equivalent to definitive failure or handler termination. If external reconciliation establishes outcome, only a trusted, evidence-based settlement path may record the confirmed result; MVP can keep unresolved work contained. Do not promise an unsafe immediate reassignment or external exactly-once.

### 8.3 Failure matrix

| Failure window | Intended behavior | Planned evidence |
| --- | --- | --- |
| API dies before commit | No successful durable acceptance; no partial records | Rollback fault test |
| API dies after commit before response | Accepted work persists; equivalent scoped retry returns original submission reference | Concurrent/restart idempotency |
| Broker down while DB healthy | API accepts within persistence capacity; outbox waits | Broker outage / recovery test |
| Publisher dies after broker acceptance before DB mark | Republish same intent; no extra unauthorized attempt | Confirm-before-mark fault |
| Worker dies before claim | Delivery recoverable; no valid attempt recorded | Process fault test |
| Worker dies after claim before known result | Recover if safe; otherwise RecoveryRequired; preserve attempt | Lease expiry and uncertainty tests |
| Worker dies after durable outcome before ACK | Redelivery inspects state, no new handler invocation, safe ACK | Commit-before-ACK test |
| Worker resumes after ownership lost | Fencing rejects stale writes | Competing claim/late result |
| Handler ignores timeout token | No unsafe overlapping retry; observable unresolved state | Cancellation-resistant handler |
| Scheduler dies during cursor/intent update | Transactional rollback or commit, no duplicate occurrence, recover schedule | Restart and concurrent scanner |
| PostgreSQL unavailable | Do not claim or settle without durable checks; API not ready; retry with bounded backoff | Dependency outage and resumption |

Recovery success means resumption or safe containment according to the scenario; it does not mean that every unknown external effect must eventually succeed.

## 9. Security architecture

Use high-entropy application API keys, proposed header X-API-Key, identity derived exclusively from trusted authentication context, non-recoverable verification values and constant-time comparison of verifier values. Never store or log recoverable plaintext credentials. The key format, public lookup identifier, cryptographic verifier/key management strategy and one-time provisioning workflow are detailed security-design items; evaluate high-entropy token hashing or keyed hashing with properly protected key material and rotation semantics. Do not use this token approach for human passwords.

Authorization checks both the operation and resource/application scope, including nested attempts and handler permissions. Deny by default. Every query and mutation carries trusted application scope; never accept ApplicationId from request body as authority. Authorization also applies to idempotent replay. Return 401 for missing/invalid/inactive credential, 403 for known forbidden operation or handler and 404 for foreign/missing object to avoid leaking existence. Do not expose secrets, sensitive payloads or stack traces.

**Trusted access direction:** operational provisioning is separate from client-facing endpoints. A locally controlled one-off provisioning command/CLI is a recommended candidate, not yet a confirmed interface. Protect metrics and detailed health within a trusted operational boundary; non-local API uses TLS; database and broker are not publicly exposed. Use separate least-privilege runtime credentials and a controlled migration identity where feasible. Local secrets via environment/secret files excluded from Git; production-grade secret management is not claimed. Security validation includes nested object access, handler authorization, replay isolation, redaction and secret scan.

## 10. API architecture

Versioned, language-independent REST API. Command handlers validate and commit; query handlers project authorized data without mutating state. Use ASP.NET Core with OpenAPI, typed DTOs and FluentValidation. Domain invariants remain enforced even if an operation originates outside HTTP. Exact endpoint style (controller/route group), DTOs, filters, stable ordering, and Problem Details format are Phase 4 contract decisions.

| Method / proposed path | Outcome |
| --- | --- |
| POST /api/v1/jobs | 202 with submission reference following durable commit |
| GET /api/v1/jobs/{id} | 200 scoped job/status, including valid recurring definition with no occurrence |
| GET /api/v1/jobs/{id}/executions | 200 bounded scoped history |
| GET /api/v1/executions/{id}/attempts | 200 bounded scoped attempts |
| GET /metrics | Basic operational metrics for trusted access |
| GET /health/live | Process liveness |
| GET /health/ready | Role-specific readiness, 200 or 503 |

Optional Idempotency-Key is scoped to authenticated application AND operation (not globally unique). Equivalent normalized request within retention (default 24 hours) returns original submission reference; changed payload or behavior-affecting field returns 409, no new job. Atomic uniqueness and commit prevent concurrent duplicate creation. The exact canonicalization, key limits and expiry/reuse policy remain GAP-009. Payload limit default 64 KiB; default history page 1, size 20, max 100; malformed/invalid data 400, persistence unavailable 503. No HTTP response claims business completion on acceptance.

## 11. Observability and health architecture

All hosts use a shared logging/metric convention. ILogger is the abstraction; Serilog structured JSON records include timestamp UTC, service, event, severity, sanitized diagnostics, correlation and relevant execution/attempt/worker identifiers. CorrelationId follows related operations across persisted intent and delivery; it is not an authorization credential or a substitute for ExecutionId/MessageId. Log key events for acceptance, scheduling, claim, result, retry, duplicate, lease expiry, containment, publication and relevant dependency transitions. No raw API key, connection string, raw sensitive payload or unsafe exception dump.

Use System.Diagnostics.Metrics and OpenTelemetry-compatible instrumentation. The development console exporter is useful locally, but not sufficient alone to satisfy UC-16: MVP must expose a trusted, documented metric access path (the exact exporter/endpoint adapter is a detailed design item). Prometheus server, Grafana and distributed tracing visualization remain later scope.

| Instrument | Type | Defined measurement direction |
| --- | --- | --- |
| kovan.jobs.accepted | Counter | Newly committed submissions; no increment for equivalent replay |
| kovan.executions.started | Counter | First valid logical execution start, not automatic retries |
| kovan.executions.succeeded / failed | Counters | Durable terminal outcomes; not each attempt failure or unresolved outcome |
| kovan.execution.attempts | Counter | Valid atomic claim with allocated attempt; not evidence of external effect |
| kovan.retries.scheduled | Counter | Durable retry scheduling |
| kovan.messages.duplicates | Counter | Detected duplicate/stale delivery classifications as documented |
| kovan.execution.duration | Histogram | First valid claim through terminal settlement; includes retry waits, no sample for skipped never-started work |
| kovan.scheduling.latency | Histogram | Due UTC time through durable eligibility/dispatch intent (not handler start) |
| kovan.dispatch.latency | Histogram | Durable intent through observed successful confirm+routing |
| kovan.queue.latency | Histogram | Durable queued/intent time through valid worker claim; includes dispatch latency, not pure broker residence |
| kovan.executions.active | UpDownCounter | Locally active attempt processing slots; aggregate carefully across hosts |
| kovan.outbox.pending | Gauge | Current durable pending outbox work; avoid duplicate summation across replicas |

Candidate duration measurement unit: milliseconds (or consistently convert to seconds in exporter). Final instrument units/labels, gauge aggregation and benchmark protocol must be explicitly specified. Metrics are approximate observations and may be lost/duplicated around commits or process restarts; durable database history is the reconciliation authority. Bounded labels only (e.g. registered handler type where bounded, outcome class); never application/job/execution/attempt IDs as metric labels. Do not add metrics to scope merely because an extra dashboard would be convenient.

| Component | Liveness | Readiness / dependency status |
| --- | --- | --- |
| API Host | Process responsive | DB and ability to durably accept; broker loss degrades dispatch but not necessarily API readiness |
| Scheduler | Process/loop health | DB required; broker not a direct prerequisite |
| Outbox Publisher | Process/loop health | DB + broker needed to publish; degraded when unavailable |
| Recovery Service | Process/loop health | DB required; durable containment/retry possible while broker down |
| Worker | Process responsive | DB + broker and not draining; capacity/state signals distinguished from process life |

Liveness does not fail solely due to dependency downtime; do not flap healthy processes during broker/DB outage. Background Host exposes component-specific readiness and degradation (aggregate semantics and endpoint wiring to be finalized); no secrets or excessive details in untrusted probes. API admission can become not ready if backlog/capacity is unsafe. Worker health/metrics access need not imply a public application API.

## 12. Deployment, configuration and technology

Local Docker Compose topology: API, one Background Host, scalable Worker service, PostgreSQL persistent volume and RabbitMQ durable volume. Development broker management is local/trusted; no public DB/broker ports in non-local deployment. Start infrastructure with health checks and application readiness, not merely container start order. Run migrations through one controlled lifecycle step, not simultaneous racing migrations in every host. Define shutdown windows, connection limits, local resource limits and recovery assumptions in the setup guide. Scaling target is manual 1/2/3 workers; not automatic cluster orchestration.

| Area | Selected series / tool |
| --- | --- |
| Language/runtime/API | C# 14, .NET 10 LTS, ASP.NET Core 10 |
| Persistence | PostgreSQL 18; EF Core, Npgsql EF provider and Npgsql 10.x |
| Messaging | RabbitMQ 4.4; RabbitMQ.Client 7.3.1 candidate pin |
| Scheduling | Cronos 0.13.0 candidate pin; BackgroundService; TimeProvider |
| Validation/contracts | FluentValidation 12.x; Microsoft.AspNetCore.OpenApi 10.x; System.Text.Json |
| Observability | ILogger, Serilog, System.Diagnostics.Metrics, OpenTelemetry 1.x, Health Checks |
| Testing | xUnit v3 package family, Testcontainers PostgreSQL/RabbitMQ, ASP.NET Core test host, FakeTimeProvider, k6 |
| Infrastructure / CI | Docker, Docker Compose, GitHub Actions (build/test), Git/GitKraken |
| Development documentation | Markdown, Mermaid, Postman, DBeaver / SQL tooling |

The package/series decisions are approved, while complete package graph, latest supported patch versions, image tags/digests, license and build compatibility are not yet verified together. Recheck maintenance/security before pinning. Use global.json (SDK), Directory.Packages.props (central versions), Directory.Build.props (shared build), package lock files and locked restore in CI where applicable, and pinned supported image tags/digests. Avoid floating latest. RabbitMQ 4.4 community support must be monitored separately from .NET LTS. No mandatory paid service.

### 12.1 Provisional operational defaults (from SRS unless noted)

| Setting | Default |
| --- | --- |
| UTC / five-field cron | Required |
| Poll cadence / batch | 1 second / 100 (architecture candidate, benchmark before freezing) |
| Misfire / overlap | Fire Once Now, 60-second threshold / Skip |
| Attempts / retry | 3 (1..10) / 5 s × 2, cap 300 s, bounded ±20% jitter |
| Timeout / grace | 60 s (1..3,600) / 10 s |
| Lease / renewal | 30 s / 10 s |
| Concurrency per worker | 4 |
| Submission key retention | 24 h |
| Payload / history | 64 KiB / default page 1 size 20, max size 100 |

## 13. Verification architecture and quality targets

Record plans/evidence in RTM; implementation and verified coverage stay 0% until actual evidence exists. Use unit tests for domain transitions, retry, cron and time; architecture dependency tests for layer boundaries; real PostgreSQL and RabbitMQ containers for transaction, locks, unique constraints, routing, confirm and ACK semantics; fault-injection integration for recovery; security integration for scoped resource and handler access; end-to-end repeatable scenarios; k6/load and independent worker scaling measurements.

| Target (SRS reference) | Required validation |
| --- | --- |
| Submission p95 <= 200 ms; p99 <= 500 ms; status p95 <= 150 ms; >= 50 accepted/sec | Defined reference API workload |
| >= 100 lightweight completions/sec; 3-worker BW02 throughput >= 2× 1-worker | Controlled throughput and scaling |
| Scheduling lateness p95 <= 2 s, p99 <= 5 s | Durable due-to-intent time |
| All 10,000 accepted lightweight jobs accounted for; zero accepted loss in defined faults | Reconcile IDs against durable history |
| Eligible safe recovery <= 60 s; broker reconnect / publisher restart resumption <= 60 s | Measure from SRS-defined trigger to resumption, not backlog drain |
| API/scheduler restart resumption <= 30 s | Controlled restart |
| No extra side effects in controlled idempotent demo, no illegal transitions, no cross-app access | Concurrency, recovery and security tests |
| Core domain line coverage >= 80%; all mandatory tests pass | CI/coverage evidence |

Reference environment: 4 logical CPU cores, 8 GB usable RAM, SSD, same limits/concurrency, record dependency versions, warm up 30 seconds, sustained tests at least 5 minutes and at least 3 repetitions; finite 10,000-job reconciliation separately or repeated batches. Actual local capacity and sampling protocol remain GAP-012. Use nearest-rank percentiles, throughput and error classification, CPU/RAM, speedup and scaling efficiency. Business validation failures are not automatically platform failures. These are targets, not SLA promises or measured results.

## 14. Architectural traceability and risk review

| Concern / requirement slice | ADRs | Backlog anchors |
| --- | --- | --- |
| Runtime, independent process scaling, boundaries | 001–004 | TE-SYS-001, US-WRK-001 |
| Durable jobs, scheduling, retry | 005, 007, 012, 015 | US-SCH-001–003, TE-SCH-001/002, US-REL-001 |
| Broker dispatch and safe consumption | 006, 008–010 | TE-MSG-001–003, TE-REL-001–003 |
| Ownership / uncertain outcome | 011, 020 | TE-REL-004–006, TE-EXE-004, TE-WRK-001 |
| Isolation / submission identity | 013, 014 | US-JOB-004, US-APP-001, US-SEC-001/002 |
| Metrics and operational safety | 016 | US-OBS-001–004, TE-OBS-001 |
| Verification and setup | 017, 019 | TE-SYS-002–005, TE-OPS-001–004 |
| Handler extensibility | 018 | TE-EXE-001, NFR-EXE-003/004 |

This mapping is architectural rationale coverage, not new requirements or confirmation of criterion-level coverage.

| Architectural risk | Mitigation / outstanding concern |
| --- | --- |
| Shared database bottleneck | Bound claims/polling, indexes, concurrency limits and measurements; no speculative Redis |
| Duplicate or lost work | Commit before response; outbox, durable state, confirms + routing, manual safe ACK; fault tests |
| Unsafe side effects | Stable operation identity, fencing, safety classification, durable containment |
| Recurring races and backlog | Unique occurrence/recovery identity, transactionally advance cursor and apply Skip; define lock order |
| Dependency outage | Component health, bounded backoff, capacity-aware admission, persistent retry/outbox |
| Data leakage | Trusted scope, nested queries, key hygiene, sanitized diagnostics, integration tests |
| Scope creep / unmaintainability | Approved MVP boundaries, ADRs, change requests, phased delivery |

## 15. Open design work and hand-off

The architecture direction is accepted through Phase 3.14. The review candidate requires Phase 3.15 approval. The following design items are not closed simply by documenting architecture: final domain state/attempt guards and evidence authority for RecoveryRequired (GAP-004); occurrence/recovery identity and cursor transactions (GAP-010); request fingerprint/expiry/replay (GAP-009); trusted provisioning, operational access, API contracts (GAP-011); exact SQL schema/constraints/indexes/transaction isolation/lock order; broker topology/consumer dispositions and publish confirms; concrete telemetry exporter/endpoint and units; package/image pins and local infrastructure validation; criterion-level RTM refinement and benchmark protocol. See the [Architecture Review](06-architecture-review.md).

Phase 4 will turn these into low-level design: domain model and transition specifications, database model/ERD, scheduling algorithms, reliable dispatch/worker contracts, API/OpenAPI design, security/observability details and integration/verification scenarios. Work must meet applicable Definition of Ready before implementation. Scope changes require a recorded CR and coordinated update to the SRS, RTM, backlog and relevant ADRs. No release readiness is inferred.

## 16. Reference documentation

- [.NET support policy](https://dotnet.microsoft.com/en-us/platform/support/policy)
- [PostgreSQL versioning policy](https://www.postgresql.org/support/versioning/)
- [RabbitMQ release information](https://www.rabbitmq.com/release-information), [.NET client guide](https://www.rabbitmq.com/client-libraries/dotnet-api-guide)
- [Npgsql EF Core 10 release notes](https://www.npgsql.org/efcore/release-notes/10.0.html)
- [Cronos](https://www.nuget.org/packages/Cronos/), [RabbitMQ.Client](https://www.nuget.org/packages/RabbitMQ.Client/)
- [.NET metrics](https://learn.microsoft.com/dotnet/core/diagnostics/metrics-instrumentation), [ASP.NET Core health checks](https://learn.microsoft.com/aspnet/core/host-and-deploy/health-checks)
- [Central Package Management](https://learn.microsoft.com/nuget/consume-packages/central-package-management)
- [Testcontainers for .NET](https://dotnet.testcontainers.org/)

References support later implementation checks; the approved SRS governs Kovan-specific behavior.
