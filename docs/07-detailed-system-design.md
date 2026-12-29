# Kovan — Detailed System Design

> Schedule. Execute. Scale.

| Property | Value |
| --- | --- |
| Product | Kovan — Distributed Job Scheduling Platform |
| Document version | 1.0 |
| Date | 2026-12-29 |
| Status | Consolidated Phase 4 design; implementation pending |
| Target release | MVP v1.0.0 |
| Owner | Project developer |

## 1. Purpose and scope

This document consolidates Phase 4.1–4.13 decisions into a technical blueprint for incremental implementation. The [Project Charter](01-project-charter.md), [SRS](02-software-requirements-specification.md), [Product Backlog](03-product-backlog.md), [RTM](04-requirements-traceability-matrix.md), [Architecture Document](05-software-architecture-document.md) and [ADRs](adr/README.md) remain the approved sources of scope, requirement identities, priorities and architectural rationale. The [design review](08-detailed-design-review.md) identifies remaining engineering tasks and verification gates. This is not an implementation or test report. Where an implementation detail has not been explicitly finalized, it is marked as proposed or open; resolve it before the affected item meets Definition of Ready.

Kovan is an API-first, multi-application platform within one organization. The MVP supports immediate, delayed and recurring submissions, registered internal .NET handlers, reliable dispatch, bounded retries, safe recovery/containment, execution history, application-scoped API keys, metrics and health checks. PostgreSQL is authoritative. RabbitMQ transports dispatch notifications with at-least-once delivery semantics under the defined durability and recovery assumptions. There is no general exactly-once external side-effect guarantee.

**Out of scope:** external HTTP executor, user-uploaded code, human JWT/RBAC, dashboard, manual retry and cancellation endpoints, schedule management, priority, business DLQ/replay, worker monitoring registry, Redis, workflow DAGs, distributed tracing, Prometheus server/Grafana, Kubernetes, multi-region HA and SaaS tenancy. No guarantees for permanent disk loss, hard process termination of an arbitrary in-process handler or availability during a complete shared persistence outage.

## 2. Processes and code boundaries

```mermaid
flowchart LR
    C[Client applications] -->|Authenticated REST| A[API Host]
    A -->|Transactional commands / scoped reads| D[(PostgreSQL)]
    subgraph BG[Background Host]
      S[Scheduler]
      O[Outbox Publisher]
      R[Recovery Service]
    end
    S <--> D
    O <--> D
    R <--> D
    O -->|Persistent dispatch| Q[(RabbitMQ)]
    Q --> W1[Worker 1]
    Q --> W2[Worker 2]
    Q --> W3[Worker 3]
    W1 <--> D
    W2 <--> D
    W3 <--> D
    W1 --> H1[Registered handlers]
    W2 --> H2[Registered handlers]
    W3 --> H3[Registered handlers]
```

| Component | Responsibility |
| --- | --- |
| API | Authenticate, authorize, validate, accept durably and serve scoped projections. Never run handlers or wait for publication. |
| Scheduler | Scan durable due work, evaluate recurrence/misfire/overlap, persist dispatch intent. Never invoke handlers. |
| Outbox Publisher | Reliably publish persisted dispatches and record confirmed/routed results. |
| Recovery Service | Detect expired ownership, fence stale writers, establish retry safety or contain uncertainty. |
| Worker | Consume, claim, allocate attempt, renew lease, invoke handler, settle durably and acknowledge safely. |
| Handler | Business operation and its side-effect safety contract. |

Clean Architecture: Domain has no infrastructure dependencies; Application contains use cases, ports and command/query separation; Infrastructure implements database, broker and telemetry adapters; executable hosts compose dependencies. Keep JobHandlers outside the scheduler core. Proposed solution layout retains `Kovan.Domain`, `Kovan.Application`, `Kovan.Infrastructure`, `Kovan.Api`, `Kovan.Background`, `Kovan.Worker`, `Kovan.JobHandlers` under `src/`; finalize buildable project names during foundation. Architecture checks may share the unit-test project. Use narrow use-case stores rather than a generic CRUD abstraction over locking/claim operations. Use a separate service scope/DbContext per concurrent unit of work.

## 3. Domain model

| Entity or value | Core fields / purpose |
| --- | --- |
| ClientApplication | ID, name, active flag, submit/read permissions; owns job definitions and credentials. |
| ApiCredential | ID, application ID, public key identifier, non-recoverable verifier, active flag, creation time. |
| ApplicationHandler | Application + logical handler key; explicit allowlist. |
| JobDefinition | ID, application ID, name, handler key, validated payload, schedule, execution defaults, UTC creation time and recurring cursor. |
| JobExecution | ID, definition ID, occurrence identity, immutable ExecutionSnapshot, scheduled/queued/start/end times, status, dispatch ID, attempt count and ownership metadata. |
| ExecutionAttempt | ID, execution ID, one-based number, owner/version, claim/start/end metadata, outcome and sanitized failure classification. |
| OutboxMessage | ID/message identity, execution and dispatch IDs, versioned envelope, publication state, next publication time, publication ownership and diagnostics. |
| SubmissionIdempotencyRecord | Scope, key, normalized-request fingerprint, original accepted reference, creation and expiry. |
| RetryPolicy | Value object: MaxAttempts, InitialDelay, BackoffMultiplier, MaximumDelay, jitter. Equality by values. |
| ExecutionSnapshot | Immutable logical handler key, payload and effective retry/timeout values taken from the definition at materialization. |
| Schedule | Immediate, Delayed (future UTC instant), Recurring (supported UTC cron expression). |

JobDefinition, JobExecution and ExecutionAttempt are separate durable record boundaries. A definition has zero or more logical executions; an execution has zero or more attempts. Retry creates another attempt within the same execution, whereas recurrence materializes another execution. Never eagerly load all historical executions into a definition aggregate. Maintain the immutable snapshot even if definition configuration can be changed in a future release. IDs are UUIDs. Use UTC throughout.

### 3.1 State machine

```mermaid
stateDiagram-v2
    [*] --> Created
    Created --> Scheduled
    Created --> Queued
    Created --> Skipped: suppressed occurrence
    Scheduled --> Queued: due + outbox
    Scheduled --> Skipped: recurring suppression when applicable
    Queued --> Running: atomic claim + attempt
    Queued --> Skipped: only before invocation under applicable rule
    Running --> Succeeded: valid settlement
    Running --> Failed: safe terminal failure
    Running --> RetryScheduled: safe retry
    Running --> RecoveryRequired: ambiguous outcome
    RetryScheduled --> Queued: due + new dispatch
    RecoveryRequired --> RetryScheduled: trusted proof of retry safety
    RecoveryRequired --> Succeeded: authoritative confirmed outcome
    RecoveryRequired --> Failed: authoritative safe finalization
    Succeeded --> [*]
    Failed --> [*]
    Skipped --> [*]
```

`Created` is conceptual; do not expose uncommitted acceptance. Persisted states are Scheduled, Queued, Running, RetryScheduled, RecoveryRequired, Succeeded, Failed, Skipped. `Queued` denotes durable dispatch intent, not proof of delivery. Under the MVP scheduler, recurring suppression is decided at materialization (before outbox/claim); never use Skipped to erase an already active attempt. The architecture's conceptual pre-invocation transitions are not a general skip/cancel endpoint. `RecoveryRequired` is non-terminal containment, not an ordinary claimable state.

| Transition | Required guard / atomic effect |
| --- | --- |
| Accept immediate -> Queued | Valid authorized request; definition, execution, dispatch intent and optional submission key committed together. |
| Accept delayed -> Scheduled | Requested time is in the future for a new submission; store due time. |
| Due Scheduled -> Queued | Due time reached; transition and new dispatch intent committed together. |
| Materialize recurring -> Queued / Skipped | Lock definition, evaluate unique occurrence and overlap; snapshot, record outcome/intent and advance cursor atomically. |
| Queued -> Running | Matching dispatch, due, claimable state, valid budget; assign owner/version, lease, next attempt in one transaction. |
| Running -> Succeeded / Failed | Current owner/version and valid ownership, definitive safe result; close attempt and clear lease. |
| Running -> RetryScheduled | Current owner/version or authorized recovery transition, classified safe retry, budget remaining; store calculated retry due time and close/record attempt. |
| Running -> RecoveryRequired | Authority to settle or recover; uncertainty persists; fence abandoned ownership, record unresolved attempt and prohibit unsafe retry/overlap. |
| RetryScheduled -> Queued | Persisted retry time reached; new dispatch identity, same execution. |
| RecoveryRequired -> RetryScheduled / terminal | Trusted evidence-based resolution only. No ordinary message consumer or stale owner may resolve. MVP may retain containment until supported resolution exists. |

Succeeded, Failed and Skipped are immutable terminal states. Attempts use Claimed, Succeeded, Failed or Uncertain outcome representation; a claim allocates an attempt before invocation. Do not imply that a handler ran when a worker crashed in the claim-before-invocation window. Record timing and diagnostics accurately. A skipped occurrence has no attempt or dispatch. Enforce state rules both in the domain and conditional database updates.

## 4. PostgreSQL design

### 4.1 Logical/physical mapping

The following is a schema specification, not executed DDL. Use `uuid` primary keys, `timestamptz` for UTC instants, `jsonb` for payloads and message envelopes, bounded text for identifiers/status, `bytea` for verifier/fingerprint, boolean flags and appropriate integer/interval columns; finalize bounded SQL types and EF mapping in migration design. Snapshot policy values should be typed rather than relying on a mutable definition or unvalidated JSON policy. Use restrictive FK deletion; preserve history and avoid cascade deletion of executions/attempts. Storage administration and long-term retention are separate decisions.

```mermaid
erDiagram
    CLIENT_APPLICATIONS ||--o{ API_CREDENTIALS : owns
    CLIENT_APPLICATIONS ||--o{ CLIENT_APPLICATION_HANDLERS : permits
    CLIENT_APPLICATIONS ||--o{ JOB_DEFINITIONS : owns
    CLIENT_APPLICATIONS ||--o{ SUBMISSION_IDEMPOTENCY_RECORDS : scopes
    JOB_DEFINITIONS ||--o{ SUBMISSION_IDEMPOTENCY_RECORDS : references
    JOB_DEFINITIONS ||--o{ JOB_EXECUTIONS : materializes
    JOB_EXECUTIONS ||--o{ EXECUTION_ATTEMPTS : records
    JOB_EXECUTIONS ||--o{ OUTBOX_MESSAGES : dispatches
```

| Table | Important columns (logical names) | Integrity |
| --- | --- | --- |
| client_applications | id, name, description, is_active, can_submit_jobs, can_read_jobs, created_at_utc | PK id; required fields |
| api_credentials | id, client_application_id, key_identifier, key_hash, is_active, created_at_utc | FK app; unique key_identifier; verifier fixed length |
| client_application_handlers | client_application_id, handler_key | Composite PK; app FK; key must be registered |
| job_definitions | id, client_application_id, name, handler_key, payload, schedule_type, run_at_utc, cron_expression, next_occurrence_at_utc, retry policy columns, timeout_seconds, created_at_utc | App FK; unique (client_application_id,id) for scoped reference; schedule-specific fields; valid bounds |
| job_executions | id, job_definition_id, occurrence_key, snapshot fields, status, scheduled_at_utc, queued_at_utc, started_at_utc, completed_at_utc, next_retry_at_utc, attempt_count, dispatch_id, owner_id, ownership_version, lease_expires_at_utc, misfire_from_utc, misfire_to_utc, skip_reason, sanitized outcome | Definition FK; unique (job_definition_id,occurrence_key); state/time consistency; active-overlap guard |
| execution_attempts | id, execution_id, attempt_number, worker_id, ownership_version, claimed_at_utc, started_at_utc, ended_at_utc, status, error_code, sanitized_error | Execution FK; unique (execution_id,attempt_number); positive attempt number; valid chronology |
| outbox_messages | id, execution_id, dispatch_id, envelope, status, created_at_utc, next_publish_at_utc, publish_attempt_count, publication_owner, publication_version, publication_lease_expires_at_utc, published_at_utc, sanitized_error | Execution FK; unique dispatch_id; valid status/lease/timestamp consistency |
| submission_idempotency_records | id, client_application_id, operation, idempotency_key, request_fingerprint, job_definition_id, accepted_at_utc, expires_at_utc | Unique (client_application_id,operation,idempotency_key); composite app/job FK; expiry after acceptance |

Store only applicable schedule fields. Immediate and delayed use one logical occurrence key within their definition; recurring and recovery keys are distinct. Ensure attempt count stays within snapshotted MaxAttempts, ownership version never decreases, and completion timestamps cannot precede start. A partial unique index on `job_executions(job_definition_id)` for Queued, Running, RetryScheduled and RecoveryRequired prevents concurrent active executions of one definition in MVP. Scheduled work is not an active claimed occurrence. Do not treat a missing/expired lease as a permission to reopen terminal or unresolved states. Enforce valid SQL checks without trying to encode cross-table business logic as row-local checks.

### 4.2 Index strategy

- Definitions: (client_application_id,id); partial due recurring cursor (`next_occurrence_at_utc`, id).
- Executions: unique (job_definition_id,occurrence_key); partial active uniqueness above; history (job_definition_id, scheduled_at_utc DESC, id DESC); partial due Scheduled and RetryScheduled indexes; partial expired-ownership scan (lease_expires_at_utc,id) for Running.
- Attempts: unique (execution_id,attempt_number); use it for deterministic attempt retrieval.
- Outbox: unique dispatch_id; partial due publication index (next_publish_at_utc,id) for pending work and lease expiry for Publishing. Preserve published identity until safe cleanup is defined.
- Idempotency: unique scope + operation + key; expiry index for bounded cleanup. Never delete an active key or accepted job as a side effect of key expiration.

Indexes are proposed physical index shapes; inspect query plans with representative data and actual predicates before optimization. Names, column lengths and migration SQL are foundation/persistence work. Run migrations once through a controlled migration step, not simultaneously in every host.

### 4.3 Transaction and lock rules

Use PostgreSQL `Read Committed` with row locks, conditional mutation and database uniqueness. `FOR UPDATE SKIP LOCKED` is a candidate for small concurrent claim/scan batches. Capture database UTC time after acquiring the relevant lock when comparing execution leases; do not use a stale transaction-start clock for ownership validity. Always check affected rows and confirmed commit before any invocation or publish step requiring that claim. If claim commit outcome is ambiguous, establish current durable ownership before running a handler; otherwise do not invoke.

| Transaction | Records changed together |
| --- | --- |
| Submission | Definition + required execution and outbox + optional scoped idempotency reference |
| Delayed/retry due | Eligible execution transition and dispatch intent |
| Recurring due | Definition cursor + execution (or skipped record) + outbox when queued |
| Execution claim | Ownership/version/lease + attempt number and attempt record |
| Execution settle | Execution, current attempt, retry eligibility or containment; no premature ACK |
| Recovery | Recheck expired ownership + invalidate version + attempt outcome + safe retry/containment |
| Publication claim/result | Short claim with owner/version/lease; result conditional on current claim |

Proposed consistent lock order when touching multiple rows: definition -> execution -> attempt -> outbox; scoped submission-key arbitration follows a single consistent order in the submission path. Avoid network calls, handler invocation, waiting for broker confirm and long computations inside database transactions. Retry deadlock/transient persistence failures only where operation outcome is known or idempotently reconcilable. Validate lock order and SQL predicates in integration tests.

## 5. Scheduling algorithm

Scheduler wakes every 1 second (configurable), bounded batches of 100, cancelable polling with bounded backoff on dependency failure. Timer is only a wake-up trigger. Durable due times are the source of truth. Use `TimeProvider` for pure policy tests; database time at coordination boundaries. Use Cronos for supported five-field standard UTC cron validation/calculation, with no advanced extensions and a documented day-of-month/day-of-week subset (one wildcard); reject invalid or unsupported expressions and no calculable future occurrence.

| Schedule | Acceptance | Eligibility |
| --- | --- | --- |
| Immediate | Job + Queued execution + outbox atomically | Immediately after commit |
| Delayed | Job + Scheduled execution | When persisted UTC due time is reached; recover overdue work after restart |
| Recurring | Job + first future UTC cursor; no speculative executions | Materialize each eligible logical occurrence or record skip |
| Retry | Existing RetryScheduled execution and persisted next retry time | When due; create new dispatch generation, not a new logical execution |

### 5.1 Recurring evaluation and misfire/overlap

1. Begin bounded, short transaction; lock selected due definition and capture evaluation UTC time. Recheck cursor and due condition.
2. Calculate undispatched occurrences through evaluation time from the persisted cursor. Missed means `evaluationTime - dueTime > threshold` (default 60 s); equality is normal, not missed.
3. Fire Once Now: coalesce the missed set into one recovery candidate, evaluated before normal due occurrences. Store missed range (`misfire_from_utc`, `misfire_to_utc`) and first missed due time as scheduled time; recovery candidate is eligible now. Avoid enumerating an unbounded historical list in memory. Use bounded, restart-safe range calculation and advance a cursor across the **whole** coalesced range; implementation must prove a batch boundary cannot split one recovery evaluation into duplicate recovery work.
4. Evaluate normal due occurrences in chronological order. For every recovery/normal candidate, apply Skip if another execution of the same definition is Queued, Running, RetryScheduled or RecoveryRequired. Persist Skipped with scheduled time/reason and no attempt or message. Otherwise snapshot and create Queued execution plus outbox.
5. Persist occurrence record(s) and cursor advancement atomically. Preserve the original cron cadence; resume from the first unprocessed time. A transaction rollback cannot advance the cursor without recording the corresponding outcome.

Durable occurrence keys: `once` for one-time definition; `normal:<canonical UTC instant>` for normal recurrence; `recovery:<first missed UTC>:<last missed UTC>` for the coalesced missed range. Use a single canonical UTC representation and database uniqueness. On restart/concurrent scan re-read committed cursor and never recreate an already processed range. Implementation must choose efficient bounded range math, cursor generation and iteration order; verify with real database locks and deterministic clock scenarios.

Example: restart 12:30 UTC with five-minute cadence and undispatched 12:05 through 12:30. 12:05–12:25 coalesce to one recovery candidate, then 12:30 normal candidate. If recovery becomes active, 12:30 is skipped; if an earlier execution remains active, both are skipped as applicable. Next normal time 12:35. Delayed jobs do not use recurring misfire/skip policy.

## 6. Execution, retry and recovery

### 6.1 Atomic ownership and fencing

```mermaid
sequenceDiagram
    participant W as Worker A
    participant D as PostgreSQL
    participant R as Recovery Service
    participant B as Worker B
    W->>D: Claim current dispatch, version 7; allocate attempt
    D-->>W: Commit valid claim and lease
    W->>D: Renew lease, version 7
    Note over W,D: Ownership eventually expires
    R->>D: Recheck, invalidate owner with version 8
    alt Retry established safe
        R->>D: Persist RetryScheduled
        Note over R,B: Scheduler/outbox create new dispatch when due
        B->>D: Claim version 9 and allocate next attempt
    else Uncertain outcome
        R->>D: Persist RecoveryRequired with diagnostics
    end
    W->>D: Late settlement, version 7
    D-->>W: Rejected
```

Only a Queued execution, eligible now, with matching active dispatch ID and remaining attempt budget may be claimed. Within short transaction lock row/compare authoritative time, conditionally mutate status, owner, monotonic version and lease; increment attempt count and insert unique attempt. Zero affected rows is not a claim. Renew at 10 s for 30 s lease; renewal checks current Running state, owner, version and valid lease, never resurrects expired ownership. Settlement must check the same ownership predicates and record attempt + execution outcome atomically. Fencing protects Kovan state, not external business effects. Lease expiration is NOT proof of termination.

### 6.2 Retry

Default MaxAttempts=3 including initial attempt (range 1–10), initial delay 5 s, multiplier 2, maximum 300 s, jitter ±20% bounded at cap. Retry index r starts at 1: base delay = min(cap, initial × multiplier^(r−1)); add bounded random jitter, cap final result, compute and persist next retry UTC once. For MaxAttempts=4 with no jitter, wait 5, 10, 20 seconds. On retry do not change ExecutionId or snapshot. A new dispatch ID and attempt are created only upon due transition and claim respectively.

| Result | Behavior |
| --- | --- |
| Success with definitive valid outcome | Succeeded |
| Retryable transient failure, safe to repeat, budget remains | RetryScheduled |
| Permanent failure or exhausted budget, safe to finalize | Failed |
| Uncertain outcome / termination or repetition unsafe | RecoveryRequired, even if budget exhausted |

Stop automatic retries for non-retryable and uncertain unsafe cases. Preserve error classification, sanitized diagnostics and attempt history. An exception type alone does not establish safe repeatability.

### 6.3 Timeout, handler termination and abandoned work

Default 60 s timeout (1–3,600 s), 10 s cooperative grace. Send cancellation token at deadline, observe actual termination and continue appropriate ownership handling until safe settlement or containment. Never release the local execution slot or initiate an unsafe retry merely because CancellationToken was signaled or grace elapsed. No forced thread termination. A handler that ignores cancellation may occupy a slot until it terminates or its process is isolated. Recovery scans expired ownership, locks and rechecks state/version/lease, fences old owner (increment version, clear ownership), records unresolved attempt, then retries ONLY when safety is established and budget remains, or safely finalizes with authoritative evidence. Otherwise keep `RecoveryRequired`, visible to authorized history queries. Unknown external effects are not reported as Failed merely because lease expired or attempts ran out.

Stable operation identity = ExecutionId (or deterministic operation-specific key derived from it). Handler safety depends on all side effects: transactional/idempotent controlled local effects, or an external service with verified idempotency and concurrency contract, or authoritative reconciliation and assurance prior attempt cannot act. No general evidence resolver/manual recovery API is promised in MVP. Initial handlers must document their safe-retry rules; unresolved effects remain contained when no safe resolution exists. Implementation must verify safety classification, cancellation-resistant tests, heartbeat failures and fenced late settlement before recovery workloads are considered Done.

## 7. Messaging and Transactional Outbox

| Setting | Decision |
| --- | --- |
| Exchange | `kovan.jobs` (durable direct) |
| Routing key | `job.execute` |
| Queue | `kovan.jobs.execution` (durable classic; single-broker local deployment) |
| Publication | Persistent messages; publisher confirm and mandatory routing/return handling |
| Consumption | Competing consumers, manual ACK, default worker concurrency 4, prefetch 4 candidate |
| Message version | 1; stable ID for repeated publication of same intent |

Envelope, illustrative JSON (not a business payload):

```json
{
  "schemaVersion": 1,
  "messageId": "018f0000-0000-7000-8000-000000000001",
  "executionId": "018f0000-0000-7000-8000-000000000002",
  "dispatchId": "018f0000-0000-7000-8000-000000000003",
  "correlationId": "018f0000-0000-7000-8000-000000000004"
}
```

No credential or raw job payload in message; Worker reads stored snapshot. Validate supported schema and bounded message format. Outbox statuses Pending, Publishing, Published. Claim bounded due Pending or expired publication ownership in transaction; assign owner/version/lease, then publish outside transaction. Await both positive broker confirm and evidence of successful routing; returned/unroutable message, nack, timeout or ambiguous outcome never marks Published. On success conditionally mark Published for the same publication owner/version. On failure persist retry/backoff or let lease expire; repeat with same MessageId and DispatchId. Exact client-library confirm/return coordination, publication lease/backoff values and safe cleanup are implementation gates. Delivery can arrive before Published is recorded; a valid committed dispatch is authoritative. A new business retry creates a new dispatch ID.

### 7.1 Consumer disposition

| Durable observation | Consumer action |
| --- | --- |
| Valid current delivery and confirmed claim | Execute, persist safe result/retry/containment, ACK after commit |
| Terminal execution | ACK stale/duplicate delivery, no attempt |
| Active valid owner | Do not invoke; ACK only if durable owner/recovery path ensures safe disposition |
| Stale dispatch or persisted RetryScheduled / RecoveryRequired | Do not invoke; ACK only after checking durable continuation/containment |
| Database unavailable or outcome commit uncertain | Do not ACK unsettled valid work; reconnect/backoff and reconcile; no tight requeue loops |
| Malformed/unsupported or missing reference | Classify using durable state when possible; sanitized diagnostic, safe reject only when proven no accepted work can be stranded; otherwise stop/contain and reconcile. No blind ACK or infinite requeue. Exact poison policy is an open work-item decision. |

### 7.2 Worker and handler contract

Registry maps stable logical handler keys to explicitly registered internal .NET implementations and payload contracts. API validates registration, application allowlist and payload contract before persistence. Worker revalidates stored registration/snapshot compatibility. Handler receives immutable payload and execution context (ExecutionId/stable operation identity, AttemptId, attempt number, cancellation token, correlation ID). Coordinator owns lease, timeout, failure classification, result and ACK; handler owns business logic. A handler must not mutate platform ownership/state directly or bypass the authorization boundary. Do not resolve arbitrary classes or scripts from user strings.

Initial demonstrations: `GenerateReportHandler` (deterministic controlled work), `UnstableJobHandler` (controlled retryable/permanent failure), `LongRunningJobHandler` (cooperative/non-cooperative cancellation scenarios in tests). Design names are illustrative; implement safe retry effect semantics and test-only fault control, not arbitrary external side effects. Limit concurrent attempts to configured slots. Stop new claims on shutdown; request cancellation where appropriate, settle durable outcomes, leave unsettled deliveries recoverable and respect safe resource lifetime. No local `lock` is a substitute for distributed ownership.

## 8. REST API contract

Versioned REST, ASP.NET Core, OpenAPI, typed DTOs, FluentValidation, Problem Details. Exact generated contracts will be validated during development. Resource ownership always comes from authenticated application context.

| Method | Route | Success behavior |
| --- | --- | --- |
| POST | `/api/v1/jobs` | 202 Accepted after durable commit; original accepted reference on equivalent replay |
| GET | `/api/v1/jobs/{id}` | 200 authorized definition/status projection (recurring may have no execution) |
| GET | `/api/v1/jobs/{id}/executions` | 200 bounded execution history |
| GET | `/api/v1/executions/{id}` | 200 authorized execution detail |
| GET | `/api/v1/executions/{id}/attempts` | 200 bounded sanitized attempt history |
| GET | `/metrics` | Trusted operational metric access |
| GET | `/health/live` | Minimal liveness signal |
| GET | `/health/ready` | Role-specific readiness (200 / 503) |

Illustrative immediate request; optional `Idempotency-Key` header, required `X-API-Key` for application operations:

```json
{
  "name": "Nightly report",
  "handlerKey": "generate-report",
  "payload": { "reportType": "sales" },
  "schedule": { "type": "Immediate" },
  "retryPolicy": { "maxAttempts": 3 },
  "timeoutSeconds": 60
}
```

Use `schedule.type=Delayed` with `runAtUtc` future UTC timestamp for a new submission, or `schedule.type=Recurring` with `cronExpression` supported by the MVP subset. Reject incompatible schedule fields, invalid JSON/handler/payload, unsupported cron, out-of-bounds policy or timeout. Maximum payload 64 KiB. Example handler keys and payload DTOs are illustrative. Do not accept client-supplied app ID as authority. Acceptance response:

```json
{
  "jobId": "018f0000-0000-7000-8000-000000000005",
  "acceptedAtUtc": "2026-12-29T12:00:00Z"
}
```

The response is not a handler result or guarantee of completion. Use 200 for owned queries (including empty history), 400 for validation, 401 for invalid/missing/inactive credentials, 403 for forbidden operation/handler, 404 for foreign or absent resources, 409 for key conflict, 503 for inability to durably accept/read. Sanitize validation errors, stack traces and responses. Apply scoped reads to nested attempts; use deterministic pagination: page 1, size 20, max 100, execution history scheduled time DESC then ID DESC; attempts deterministic by attempt number (proposed descending). Validate page bounds. Read projections should not leak sensitive payload, diagnostics or credential data. Exact DTO/error shape, filters and response headers refined with OpenAPI before relevant story is Ready.

### 8.1 Submission idempotency

Optional retained key scoped to `(ClientApplicationId, submission operation, IdempotencyKey)`, 24 h default from original acceptance. Same normalized request returns original job reference; different request gives 409; separate apps independent. Revalidate authorization on replay. Fingerprint all behavior-affecting fields (name, handler, payload, schedule and effective policy/timeout), not raw request byte order. Persist a digest and accepted reference atomically with job and any initial dispatch. Use uniqueness/conflict arbitration in short transaction so concurrent same-key requests create at most one accepted job; conflicting request cannot overwrite reference. Expired keys may be reused according to one transactional expiry rule; cleanup must not race replay/renewal, and removing key never removes historical job.

Proposed refinement: compare canonical typed values and deterministic canonical payload JSON (object key order independent, array order significant, reject ambiguous duplicate keys; explicitly specify number/Unicode semantics). Decide bounded key length and allowed characters, omitted/default value comparison when defaults change, and exact expiry-boundary clock/lock rule before US-JOB-004. Check equivalent retained replay before time-relative *new-submission* validation (e.g., delayed time already passed), while always enforcing current identity and authorization. Preserve original response on replay; never enqueue another execution. Test concurrent same/different payloads, expired key and cleanup race, restart, cross-app and response-lost-after-commit cases. Request deduplication does not replace handler-side operation idempotency.

## 9. Security design

| Concern | Decision |
| --- | --- |
| Authentication | Application bearer API key via `X-API-Key`; active application and credential required |
| Credential verifier | SHA-256 of a high-entropy random secret; constant-time fixed-length comparison; never plaintext |
| Authorization | Explicit `CanSubmitJobs`, `CanReadJobs`, application-scoped handler allowlist |
| Resource isolation | All protected projections/commands scoped by authenticated application; foreign IDs return 404 |
| Provisioning | Trusted local administrator CLI; no public registration/credential issuance endpoint |
| Operational access | Trusted management network/identity distinct from ordinary client keys; no public detailed health/metrics |
| Transport & secrets | TLS non-local; private DB/broker; environment/secret store; Git and logs secret-free |

Proposed credential format: `kv_<public-key-id>.<base64url-random-secret>`; generate 32 random bytes with .NET `RandomNumberGenerator`, strict parse/length check, lookup unique public key identifier, hash random secret and use `CryptographicOperations.FixedTimeEquals` for the fixed-length verifier comparison. Store key identifier and hash in PostgreSQL, never raw token. Show credential once via trusted provisioning; do not pass secret as process argument or log it. SHA-256 here is for cryptographically random API secrets, not human passwords. Active flags allow deny of disabled credentials/apps; full management/rotation/revocation API deferred. Fail invalid keys with generic 401. Use least-privilege DB/broker identities and no public unsecured intermediate milestone. Provisioning command, exact key grammar, authorization checks, TLS setup and secret handling require implementation tests.

Security cases: valid own data; invalid/missing/inactive key; read-only cannot submit; forbidden handler; foreign job/execution/attempt ID; replay from another app; sanitized error/log and secret scan; bounds and private operational endpoint. Protect against uncontrolled resource consumption using input limits, bounded work and admission capacity. Rate limiting and further deployment security controls are risk refinements, not silently added product features.

## 10. Observability and configuration

Use ILogger + Serilog structured JSON, UTC timestamp, service/event/level, correlation ID, execution and attempt IDs, worker ID and sanitized error codes. Carry correlation through dispatch. Do not log secrets, raw sensitive payloads or unfiltered exceptions. Record acceptance, scheduling, claim, retry, settlement, duplicate, recovery/containment and dependency changes. Correlation is not authorization; IDs belong in logs/authorized history, not metric labels.

| Metric | Type | Measurement |
| --- | --- | --- |
| `kovan.jobs.accepted` | Counter | New committed submissions; not replay |
| `kovan.executions.started` | Counter | First valid claim for logical execution |
| `kovan.executions.succeeded` / `kovan.executions.failed` | Counters | Durable terminal outcomes, not every attempt |
| `kovan.execution.attempts` | Counter | Valid claim/allocated attempt |
| `kovan.retries.scheduled` | Counter | Durable retry scheduling |
| `kovan.messages.duplicates` | Counter | Detected duplicate/stale deliveries |
| `kovan.execution.duration` | Histogram (ms) | First claim to terminal settlement, including retry waits; excludes never-started skips |
| `kovan.scheduling.latency` | Histogram (ms) | Scheduled due time to durable dispatch intent; distinguish misfire/skip in reporting |
| `kovan.dispatch.latency` | Histogram (ms) | Intent creation to observed confirm and successful routing |
| `kovan.queue.latency` | Histogram (ms) | Intent creation to claim, includes dispatch; not pure broker latency |
| `kovan.executions.active` | UpDownCounter | Locally occupied processing slots per worker; aggregate across instances carefully |
| `kovan.outbox.pending` | Gauge | Durable outstanding intents (pending/unfinished publication); sample once or deduplicate across replicas |

Instrument via System.Diagnostics.Metrics + OpenTelemetry; bounded dimensions (service, outcome class; registered handler only if bounded), never IDs as labels. Metrics are best-effort observations; PostgreSQL provides authoritative reconciliation. Export via a trusted `/metrics` access path, not merely console logging. Exporter selection, compatible package validation, histograms/buckets/percentile methodology and per-host access/wiring remain foundation tasks; report units consistently if exporter converts ms to seconds. Prometheus server and Grafana deferred.

| Host | Liveness | Readiness / degradation |
| --- | --- | --- |
| API | Process responsive | DB available and durable acceptance capacity sufficient; RabbitMQ outage alone does not require failure |
| Background | Process and loop viability | DB required; scheduler/recovery continue with DB; publisher degraded without broker; expose component-specific state |
| Worker | Process responsive | DB and broker required, not draining; no new work when dependencies fail |

Endpoints `/health/live`, `/health/ready` should return minimal safe status; detailed component state only trusted. Healthy ready 200, not ready 503, dependency outage alone does not fail liveness. Determine Background aggregate readiness and admission-capacity limit during foundation; do not claim unlimited acceptance during broker outage. No mandatory monitoring stack.

### 10.1 Configuration defaults

| Setting | Default |
| --- | --- |
| Scheduling UTC / cron | Five-field supported subset |
| Scheduler polling / batch | 1 s / 100 |
| Misfire / overlap | Fire Once Now, threshold 60 s / Skip |
| MaxAttempts / backoff | 3 (1–10) / 5 s, multiplier 2, cap 300 s, jitter ±20% |
| Handler timeout / grace | 60 s (1–3,600) / 10 s |
| Execution lease / renewal | 30 s / 10 s |
| Worker concurrency / prefetch | 4 / 4 (prefetch candidate) |
| Submission-key retention | 24 h |
| Payload / pagination | 64 KiB / page 1, 20 default, max 100 |

Use typed Options Pattern, `appsettings.json` for safe defaults, `appsettings.Development.json` for safe local overrides, environment variables/User Secrets for sensitive values. Validate startup ranges and relationships (positive bounded batch/concurrency, renewal shorter than lease, sane timeout/limits). Persist execution-effective policy snapshot; runtime configuration changes do not rewrite previous executions. Operational defaults are provisional until tested.

## 11. Verification design

Use xUnit, Testcontainers (real PostgreSQL and RabbitMQ), WebApplicationFactory, FakeTimeProvider, k6 and GitHub Actions. Unit tests cover domain, policies, value objects and controlled time; architecture tests enforce dependency direction; integration tests exercise constraints, transactions, API, messaging, contention; E2E tests exercise actual process flows and controlled failures. Concurrency/resilience/security scenarios are grouped in integration/E2E suites instead of one project per category. Proposed `tests/` suites: `Kovan.UnitTests`, `Kovan.IntegrationTests`, `Kovan.EndToEndTests`, `Kovan.PerformanceTests` or equivalent scripts/workload assets. Keep architecture dependency checks in an appropriate suite. Never rely on in-memory database as evidence of PostgreSQL locking/atomicity.

### 11.1 Critical planned scenarios

These design scenario labels are supplemental review identifiers, not replacements for existing RTM test IDs. Refine and link to actual criterion-level cases in the RTM as backlog items become Ready; all are Not Run.

| Scenario | Verification / expected observation | Requirement anchors |
| --- | --- | --- |
| DD-V01 | Valid immediate request 202 after atomic commit; injected rollback leaves no partial record; response-loss replay returns original reference | FR-JOB-001–004,011; FR-MSG-003 |
| DD-V02 | Delayed job cannot claim before due; persists across restart and becomes eligible overdue | FR-SCH-002,005,006,009; NFR-SCH-003 |
| DD-V03 | Supported cron, invalid cron rejection, independent occurrence identity, next cursor, concurrent scanner and rollback | FR-SCH-003,004,007,008 |
| DD-V04 | Strict 60-s boundary, coalesced recovery first, normal due order, active/retry/uncertain skip, no attempts for skips, cadence | FR-SCH-010,011; BR-SCH-005–010 |
| DD-V05 | Handler registry, payload validation, immutable snapshot, legal transitions, unique one-based attempts and history | FR-EXE-001–010; BR-JOB-005,008 |
| DD-V06 | Broker outage while DB healthy; accepted records and pending intent persist; resume when restored; unroutable return never Published | FR-MSG-003–007; NFR-JOB-005 |
| DD-V07 | Publisher crash after confirm before DB mark; republish same dispatch; worker crash after outcome before ACK; no new unauthorized attempt | FR-MSG-004–006; FR-REL-007 |
| DD-V08 | Two or three concurrent workers race one dispatch; at most one valid ownership and allocated attempt; stale dispatch rejected | FR-REL-006,007; NFR-EXE-002 |
| DD-V09 | Backoff/jitter bounds, MaxAttempts including first, permanent vs transient, retry UTC survives restart | FR-REL-001–005,010 |
| DD-V10 | Expired lease fences old writer; safe retries only; ambiguous effect and non-cooperative timeout remain contained; no unsafe overlap; attempt diagnostics visible | FR-EXE-009; FR-REL-008–010; BR-REL-008 |
| DD-V11 | Three independent workers, concurrency bound, graceful stop no new claims, recover in-flight work, API independent | FR-WRK-001–003; NFR-WRK-001,003–004 |
| DD-V12 | Scoped key replay/concurrent conflict/expiry, app isolation incl nested IDs and handler permission, no sensitive data/secret leakage | FR-JOB-011; FR-APP-001–004; FR-SEC-001–005; NFR-SEC-001–006 |
| DD-V13 | Owned status/history/attempts, bounded deterministic pagination, empty owned history, read-only responses | FR-JOB-005–008 |
| DD-V14 | Correlated logs and required metric types; liveness vs readiness under DB/broker outages; restricted metric access | FR-OBS-001–005; NFR-OBS-001–003 |
| DD-V15 | Clean local setup, migration, typed config failure, architecture dependency and new handler extension, CI/coverage | NFR-SYS-004–008; NFR-EXE-003,004; NFR-OPS-001–004 |
| DD-V16 | Reference load, scaling, 10,000-ID reconciliation, controlled faults and recovery targets | Performance/recovery NFRs in SRS §6 |

For concurrency tests use simultaneous independent DB connections and synchronization barriers; assert durable state/counts and guarded outcomes rather than which worker wins. For faults kill/restart appropriate process at controlled boundaries (before commit, after commit before response/ACK, after confirm before publication mark); verify persisted records and continued progress. For scheduling test pure time deterministically and real DB timing with bounded eventual observation, not arbitrary sleeps. Tests use isolated data and clean container lifecycle.

### 11.2 Benchmark and release gates

Reference 4 logical CPU, 8 GB usable RAM, SSD, local containers, same resource limits and worker concurrency; record exact hardware/OS/dependency/config, warmup 30 s, sustained runs >=5 min, >=3 repeats, separately reconcile 10,000 BW01 accepted IDs. SRS workloads BW01 lightweight deterministic; BW02 1,000 simulated ~1 s async I/O; BW03 CPU workloads; BW04 controlled failures; BW05 scheduling; BW06 controlled process/broker faults. Refine generator/arrival rates and actual resource availability before tests. Use nearest-rank latency percentiles, explicitly distinguish accepted vs completed throughput, measure CPU/RAM/backlog/errors, speedup T3/T1 and efficiency speedup/3. Report business failure separately from unexpected platform errors. Targets below are provisional and unmeasured.

| Goal | Target |
| --- | --- |
| Submit latency | p95 <=200 ms, p99 <=500 ms |
| Query latency | p95 <=150 ms |
| Accepted submission throughput | >=50/sec |
| BW01 lightweight execution throughput | >=100/sec |
| Scheduling lateness | p95 <=2 s, p99 <=5 s (due -> durable intent) |
| Unexpected API errors | <=0.1% under healthy reference load |
| Worker scaling | Three-worker BW02 >=2× one-worker throughput |
| Accepted loss | Zero in specified fault tests; account for all 10,000 accepted lightweight IDs |
| Safe abandoned-work recovery | <=60 s from recovery eligibility |
| Broker restoration / publisher restart | Dispatch resumption <=60 s from respective SRS trigger |
| API / scheduler restart | Readiness/operation resumption <=30 s from restart initiation |
| Security / invariants | No unauthorized cross-app access, illegal transitions or extra effects in controlled idempotent demo |
| Quality | >=80% core domain line coverage and all mandatory tests passing |

Use CI on pushes/pull requests to restore, build and run required automated tests; run long load/recovery benchmarks separately as repeatable release evidence. Preserve results and report actual measurements, not targets as achievements. No release of v1.0.0 until mandatory tests and release criteria pass; critical recovery/security failures block release even if other tests or features pass.

## 12. Incremental implementation direction

Use approved milestones M01–M08 from the backlog: foundation; job management/application identity; registry and local execution; persistent scheduling; broker/outbox/independent workers; retry/fencing/timeout/recovery; security & observability completion; validation/release. Early milestone slices are not the complete MVP; never expose unsecured or incomplete distributed guarantees. Setup with .NET 10 LTS/C# 14, ASP.NET Core, EF Core/Npgsql 10, PostgreSQL 18, RabbitMQ 4.4, candidate RabbitMQ.Client 7.3.1 and Cronos 0.13.0, Docker Compose, GitHub Actions. Verify supported versions, compatibility, licensing and pin actual packages/images during foundation. Keep README/run guide and source changes tied to meaningful milestones; do not rewrite approved requirements/architecture documents after every substep. See review for open decisions and readiness gates.
