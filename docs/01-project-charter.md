# Kovan — Project Charter

> Schedule. Execute. Scale.

| Property | Value |
| --- | --- |
| Product | Kovan |
| Category | Distributed Job Scheduling Platform |
| Repository | `kovan` |
| Root namespace | `Kovan` |
| Document version | 1.0 |
| Date | 2026-12-25 |
| Status | Approved planning baseline |
| Baseline approval date | 2026-12-27 |
| Owner | Project developer |
| Target release | v1.0.0 (validated MVP) |

## 1. Project Overview

Kovan is a planned API-first, multi-application distributed job scheduling platform. Its name means “beehive” in Turkish, reflecting independent workers cooperating toward a shared purpose. The project is an educational backend infrastructure portfolio project, not a claim of production readiness.

## 2. Problem Statement

Applications frequently need to execute time-consuming, delayed, or recurring tasks without blocking request processing. Implementing scheduling, retries, coordination, recovery, and monitoring separately in each application increases complexity and operational risk. Kovan aims to centralize these responsibilities while leaving business logic with client applications and registered handlers.

## 3. Project Vision

To build a reliable, scalable, and observable distributed job scheduling platform that enables developers to schedule, execute, monitor, and manage background tasks across multiple worker instances.

## 4. Objectives

- Provide a centralized REST API for multiple applications within one organization.
- Persist schedules, execution state, and attempt history.
- Distribute work across independently scalable workers.
- Implement bounded retries, recovery, and duplicate-safe processing.
- Enforce application-level isolation and expose operational signals.
- Demonstrate engineering decisions through automated tests, reproducible infrastructure, architecture documentation, and measured performance.

## 5. Target Users and Use Cases

Primary users are backend developers; secondary users are DevOps/SRE engineers, integration developers, and technical administrators. Non-human actors include client applications and, in later releases, external APIs and webhook services.

Representative use cases include e-commerce reports and reservation expiration, financial reconciliation, ERP synchronization, logistics updates, SaaS maintenance, and AI/data processing. Domain-specific logic remains outside the scheduling engine.

The planned human roles are Administrator, Developer, Operator, and Viewer. MVP access is application API-key based; human JWT authentication and RBAC are later extensions. Resource ownership must be enforced independently of action permissions.

## 6. Product Principles

| Principle | Intent |
| --- | --- |
| Reliability | Preserve accepted jobs and make failures manageable. |
| Scalability | Increase worker capacity independently. |
| Observability | Expose execution status, errors, and performance. |
| Fault tolerance | Recover from defined infrastructure and worker failures. |
| Extensibility | Support new registered handlers and later executor types. |
| Security | Authenticate clients and isolate application resources. |

## 7. Project Scope

The project aims to design and implement an API-first, multi-application distributed job scheduling platform that supports persistent job scheduling, distributed execution, configurable retry policies, failure recovery, application-level isolation, and centralized observability. The platform will initially support registered .NET job handlers and will be extended with external HTTP job execution capabilities.

### 7.1 In Scope (Product Vision)

Job management; immediate, delayed, recurring and continuation scheduling; cron, time zones, misfire and overlap policies; internal and HTTP executors; handler registry; distributed processing; retry, outbox, idempotency, dead-letter handling and recovery; worker health and graceful shutdown; application management; authentication, authorization, audit and secret management; HTTP SSRF protection; observability; testing; DevOps and documentation; minimal management dashboard after the backend MVP.

### 7.2 Out of Scope

Multi-tenant SaaS, billing, advanced DAG orchestration, deterministic workflow replay, arbitrary user code execution, custom message broker or database, Kubernetes, multi-region deployment, mobile apps, AI scheduling, visual workflow builder, multi-language SDKs, and dynamic autoscaling.

### 7.3 System Boundary

Kovan owns scheduling, dispatch, execution tracking, retry and operational visibility. Handlers and client systems own business rules and external side effects. Kovan does not guarantee exactly-once external effects; external idempotency or reconciliation may be required.

## 8. MVP Definition

Deliver a functional, reliable, and testable distributed job scheduling platform that enables multiple client applications to schedule, execute, and monitor background jobs through a centralized REST API and independently scalable .NET workers.

### 8.1 MoSCoW Prioritization

| Priority | Capabilities |
| --- | --- |
| Must | Create/status/history APIs; payload validation; immediate, delayed and recurring jobs; cron and UTC; basic misfire/overlap policies; registered internal handlers; state and attempt tracking; cooperative timeout; RabbitMQ and multiple workers; durable queues, persistent messages, confirms and acknowledgements; transactional outbox, atomic claiming, idempotency, retry, crash recovery and terminal failure; application registration, API keys, resource authorization and isolation; structured logs, health checks, basic metrics; unit, integration, concurrency, recovery and basic load tests; Docker, CI and documentation. |
| Should (after MVP) | DLQ and replay, heartbeat, manual retry, cancellation, pause/resume, priority, configurable misfire/overlap, JWT/RBAC, audit logs, distributed tracing and expanded performance reporting. |
| Could (after MVP) | Continuation jobs, HTTP executor, advanced time zones, minimal dashboard, SignalR, advanced metrics/Grafana and .NET client SDK. |
| Won't (this release) | Features listed in section 7.2. |

### 8.2 Proposed MVP Defaults

| Policy | Default |
| --- | --- |
| Delivery | At-least-once, with duplicate-safe processing |
| Retry | Maximum 3 attempts including initial execution; exponential backoff |
| Misfire | Fire once now |
| Overlap | Skip |
| Time | UTC |
| Timeout | Cooperative cancellation; configurable per handler |
| Execution | Registered internal handlers only |
| Terminal failure | Failed |
| Authorization | Deny by default |
| Scaling | Manual horizontal worker scaling |

Exact timeout, backoff, jitter and policy semantics will be specified during requirements engineering.

## 9. Conceptual Architecture

```mermaid
flowchart LR
    C[Client Applications] --> A[Job Management API]
    A --> P[(PostgreSQL)]
    S[Scheduler] --> P
    P --> O[Outbox Publisher]
    O --> Q[RabbitMQ]
    Q --> W1[Worker 1]
    Q --> W2[Worker 2]
    Q --> W3[Worker 3]
    W1 --> P
    W2 --> P
    W3 --> P
    A -.-> M[Logs / Metrics / Health]
    S -.-> M
    O -.-> M
    W1 -.-> M
    W2 -.-> M
    W3 -.-> M
```

The scheduler identifies due jobs; the outbox publisher dispatches persisted messages; workers execute registered handlers and persist outcomes. Job Definition has many Job Executions; each execution has many Execution Attempts. Logical components do not imply separate microservices. Final process boundaries, lifecycle transitions and data model are deferred to design phases.

### 9.1 Build vs. Reuse

Build the scheduling and execution logic, job API, state machine, handler registry, retry/recovery and application isolation for educational value. Reuse established database, messaging, cron parsing, authentication, telemetry and testing libraries. Hangfire, Quartz.NET, Celery, Temporal and Airflow are reference products, not the core engine. No claim of feature parity or unique market differentiation is made.

## 10. Candidate Technology Stack

| Area | Candidate |
| --- | --- |
| Runtime/API | .NET 10 LTS, ASP.NET Core |
| Persistence | PostgreSQL, EF Core |
| Messaging | RabbitMQ |
| Scheduling | Cron parser library (e.g., Cronos) |
| Coordination | PostgreSQL transactions, locks and constraints; Redis only if justified |
| Observability | Structured logging, health checks, OpenTelemetry |
| Testing | xUnit, Testcontainers; load tool to be selected |
| Infrastructure | Docker; Compose/Aspire to be evaluated |
| CI | GitHub Actions |
| Later dashboard | Next.js, TypeScript, Tailwind CSS (candidate) |

Final technology decisions and rationale will be documented in the technology and architecture phases.

## 11. Constraints, Assumptions and Dependencies

### Constraints

Single developer; estimated 8–12 weeks for a testable MVP, not a fixed deadline; local development using free/open-source tooling without mandatory paid cloud services; .NET backend; English code identifiers, commits and documentation.

### Assumptions

Clients use REST; internal handlers are registered; multiple workers consume shared queues; workers are replaceable; clocks are synchronized and scheduling uses UTC; duplicate delivery and external failures are possible; client applications belong to one organization; infrastructure can run in containers; test capacity depends on local hardware.

### Dependencies

Runtime, database, broker, container runtime, Git/GitHub and test tooling. Versions, licensing, compatibility and local capacity must be validated before implementation.

## 12. Risk Management

Probability (P) and impact (I) use a subjective 1–5 scale. Score = P × I; scores 16–25 are critical, 10–15 high.

| ID | Risk | P | I | Score | Mitigation |
| --- | --- | ---: | ---: | ---: | --- |
| R01 | Scope creep | 5 | 5 | 25 | Enforce MVP boundaries. |
| R02 | Distributed complexity | 4 | 5 | 20 | Start with local execution. |
| R03 | Job loss | 3 | 5 | 15 | Persistence, outbox, confirms, acknowledgements. |
| R04 | Duplicate execution | 4 | 5 | 20 | Atomic claiming, idempotency, deduplication. |
| R05 | Race conditions | 4 | 4 | 16 | Transactions and concurrency tests. |
| R06 | Performance bottlenecks | 3 | 4 | 12 | Indexes, metrics, load tests. |
| R07 | Security vulnerabilities | 3 | 5 | 15 | Isolation, validation, authorization tests. |
| R08 | Infrastructure complexity | 4 | 3 | 12 | Introduce containers gradually. |
| R09 | Insufficient testing | 4 | 4 | 16 | Test at every milestone. |
| R10 | Project abandonment | 3 | 5 | 15 | Small milestones and regular commits. |

## 13. Deliverables

- D01: Modular .NET source code and workers.
- D02: ERD, migrations, constraints and indexes.
- D03: Context, container, component and sequence diagrams.
- D04: OpenAPI specification and usage examples.
- D05: Automated test suite.
- D06: Measured load and worker scaling report.
- D07: Observability environment (MVP logs, metrics, health; tracing later).
- D08: Reproducible container environment.
- D09: GitHub Actions build/test pipeline.
- D10: README, ADRs and developer documentation.
- D11: Demonstration scenarios and sample handlers.

## 14. Milestones and Indicative Schedule

| Milestone | Outcome | Indicative week | Release |
| --- | --- | --- | --- |
| Planning and design | Approved requirements and design | 1–2 | — |
| M01 Foundation | Solution, database, containers, API | 3 | v0.1.0 |
| M02 Job Management | Definitions, executions, attempts | 4 | v0.2.0 |
| M03 Local Execution | Handler registry and single worker | 5 | v0.3.0 |
| M04 Scheduling | Delayed/recurring jobs and policies | 6 | v0.4.0 |
| M05 Distributed Processing | RabbitMQ, outbox, multi-worker dispatch | 7–8 | v0.5.0 |
| M06 Reliability | Retry, idempotency, recovery, timeout | 9–10 | v0.6.0 |
| M07 Security and Observability | API keys, isolation, operational signals | 11 | v0.7.0 |
| M08 Validation | Tests, load measurements, CI, docs | 12 | v1.0.0 |

Testing and security-aware design begin early, not only in their named milestones. Schedule is illustrative and subject to revision.

## 15. MVP Acceptance Criteria

| ID | Required outcome |
| --- | --- |
| AC-01 | Valid application API key can create a job. |
| AC-02 | Immediate job executes when capacity is available. |
| AC-03 | Delayed job does not execute before its due time. |
| AC-04 | Recurring jobs follow the configured schedule and policies. |
| AC-05 | At least three worker instances process work concurrently. |
| AC-06 | Retryable failures trigger bounded retry. |
| AC-07 | Exhausted attempts produce terminal Failed status. |
| AC-08 | Defined worker crash scenarios recover. |
| AC-09 | No accepted jobs are lost in defined broker outage tests. |
| AC-10 | Duplicate delivery causes no extra side effect in the idempotent demo. |
| AC-11 | Unauthorized cross-application access is blocked. |
| AC-12 | Execution and attempt history is available. |
| AC-13 | Scheduler restart preserves schedules. |
| AC-14 | Invalid payloads and cron expressions are rejected. |
| AC-15 | Logs, health checks and basic metrics are accessible. |
| AC-16 | Required CI tests pass. |
| AC-17 | Local setup is reproducible using the README. |
| AC-18 | Basic load and worker scaling results are documented. |

Provisional validation targets: 10,000-job test workload, 80%+ core-domain coverage, all defined unauthorized-access tests blocked, and improved capacity for a suitable parallel workload. Hardware, workload, latency and recovery thresholds will be defined in requirements engineering. These are targets, not measured results or universal guarantees.

## 16. Demonstration Plan

Demonstrate immediate execution; delayed and recurring scheduling; one versus three workers; automatic retry; crash recovery and duplicate delivery; and ERP/CRM application isolation. Candidate sample handlers: `GenerateReportHandler`, `SendNotificationHandler`, `UnstableJobHandler`, `LongRunningJobHandler`, `ProcessDataHandler`. Use controlled local side effects rather than real payments, emails or paid APIs.

## 17. Definition of Done

- [ ] Implementation and applicable acceptance criteria complete.
- [ ] Unit and required integration tests pass.
- [ ] Error paths, edge cases, security and authorization addressed.
- [ ] Relevant logs present; no hardcoded secrets.
- [ ] Documentation updated.
- [ ] Build and CI pass.
- [ ] Meaningful Git commit recorded.

## 18. Release Strategy

Use semantic versioning. Development milestones use v0.x releases. Publish v1.0.0 only after mandatory acceptance criteria and release gates pass. Critical recovery or security failures block the validated MVP release. Later compatible features may be released as v1.1.0+ (management and reliability extensions) and v1.2.0+ (hybrid execution and dashboard); exact versions depend on compatibility and scope.

## 19. Open Decisions and Change Control

- Validate name availability if publishing packages or commercializing Kovan; known historical Ethereum testnet name overlap exists. No trademark or domain clearance has been completed.
- Finalize measurable requirements, API contracts, state transitions, process boundaries, database design, technology versions, licensing and infrastructure choices in subsequent phases.
- Record material scope changes in this charter and architecture decisions in ADRs. Reassess milestones, risks and acceptance criteria when scope changes.

## 20. Approval

The product vision, target users, multi-application model, hybrid execution direction, scope, MVP priorities, policies, milestones, release strategy and project name were selected during project planning. The project developer approved the planning scope and Requirements Baseline v1.0 on 2026-12-27. The approved details are maintained in the [SRS](02-software-requirements-specification.md), [Product Backlog](03-product-backlog.md) and [RTM](04-requirements-traceability-matrix.md). The charter is the planning reference; no software release or verification is implied.
