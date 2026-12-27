# Kovan — Product Backlog

> Schedule. Execute. Scale.

| Property | Value |
| --- | --- |
| Product | Kovan |
| Document version | 1.0 |
| Date | 2026-12-27 |
| Status | Approved requirements baseline — Phase 2.10 |
| Target release | MVP v1.0.0 |
| Owner | Project developer |

This backlog translates approved requirements into user-value work and engineering enablers. The product backlog is not a sprint commitment.

**Baseline:** [Project Charter](01-project-charter.md). Companion documents: [Software Requirements Specification](02-software-requirements-specification.md), [Product Backlog](03-product-backlog.md), [Requirements Traceability Matrix](04-requirements-traceability-matrix.md).

Approved by the project developer on 2026-12-27. Requirements Baseline v1.0 records the agreed product behavior and scope; implementation, verification, production readiness, and external stakeholder validation are not established. Proposed verification candidates and unresolved design decisions remain explicitly marked. Resolve the applicable gaps before the affected work is Ready. The document version is independent of the software release version.

## 1. Work hierarchy and identification

Product goal → Epic (EP) → Feature/capability → User Story (US) or Technical Enabler (TE) → development tasks → acceptance and verification evidence. Feature IDs are not allocated yet (see RTM GAP-007). User stories follow INVEST: Independent, Negotiable, Valuable, Estimable, Small and Testable. Technical enablers make quality/reliability possible rather than artificially posing as user stories.

Priorities: Must for validated MVP v1.0.0; Should for important post-MVP work; Could for extensions. Won’t items remain in the charter and SRS rather than in the active backlog. All items are **Not Started**, estimates **Not Estimated**. Refined means initial acceptance scenarios exist, not Ready. Later milestones are provisional.

## 2. Epic map

| Epic | Name | Items |
| --- | --- | --- |
| EP-01 | Project Foundation | 2 |
| EP-02 | Application Management and Security | 5 |
| EP-03 | Job Management | 7 |
| EP-04 | Scheduling Engine | 7 |
| EP-05 | Execution Engine | 4 |
| EP-06 | Distributed Processing | 3 |
| EP-07 | Reliability and Recovery | 9 |
| EP-08 | Worker Management | 3 |
| EP-09 | Observability | 7 |
| EP-10 | Quality Engineering | 4 |
| EP-11 | DevOps and Documentation | 3 |
| EP-12 | Platform Extensions | 7 |

## 3. Product backlog catalogue

**61 items** (Must: 42, Should: 12, Could: 7). 13 MVP items have initial detailed acceptance scenarios; 29 remaining MVP items require refinement before Ready.

### EP-01 — Project Foundation

| ID | Title | Priority | Target milestone | Refinement |
| --- | --- | --- | --- | --- |
| TE-SYS-001 | Initialize solution and persistence boundaries | Must | M01 | Refinement required |
| TE-OPS-001 | Reproducible local development environment | Must | M01 | Refinement required |

### EP-02 — Application Management and Security

| ID | Title | Priority | Target milestone | Refinement |
| --- | --- | --- | --- | --- |
| US-APP-001 | Register independent client applications | Must | M02 | Refinement required |
| US-SEC-001 | Authenticate applications with API keys | Must | M07 | Refinement required |
| US-SEC-002 | Access only authorized resources and handlers | Must | M07 | Initial AC |
| US-SEC-003 | Authenticate human users and enforce roles | Should | Later | Deferred |
| US-APP-002 | Manage application credentials and lifecycle | Should | Later | Deferred |

### EP-03 — Job Management

| ID | Title | Priority | Target milestone | Refinement |
| --- | --- | --- | --- | --- |
| US-JOB-001 | Submit jobs | Must | M02 | Initial AC |
| US-JOB-002 | Validate submissions | Must | M02 | Refinement required |
| US-JOB-003 | View job status | Must | M02 | Refinement required |
| US-JOB-004 | Submit jobs idempotently | Must | M06 | Initial AC |
| US-JOB-005 | Update job definitions | Should | Later | Deferred |
| US-JOB-006 | Cancel jobs | Should | Later | Deferred |
| US-JOB-007 | Set job priority | Should | Later | Deferred |

### EP-04 — Scheduling Engine

| ID | Title | Priority | Target milestone | Refinement |
| --- | --- | --- | --- | --- |
| US-SCH-001 | Schedule an immediate job | Must | M03 | Refinement required |
| US-SCH-002 | Schedule a delayed job | Must | M04 | Initial AC |
| US-SCH-003 | Schedule a recurring job | Must | M04 | Initial AC |
| TE-SCH-001 | Detect and materialize due work | Must | M04 | Refinement required |
| TE-SCH-002 | Implement default misfire and overlap policies | Must | M04 | Refinement required |
| US-SCH-004 | Pause and resume recurring jobs | Should | Later | Deferred |
| US-SCH-005 | Configure scheduling policies | Should | Later | Deferred |

### EP-05 — Execution Engine

| ID | Title | Priority | Target milestone | Refinement |
| --- | --- | --- | --- | --- |
| TE-EXE-001 | Implement registered handler resolution | Must | M03 | Refinement required |
| TE-EXE-002 | Enforce execution state transitions | Must | M03 | Refinement required |
| TE-EXE-003 | Persist execution and attempt history | Must | M03 | Refinement required |
| TE-EXE-004 | Implement cooperative timeout | Must | M06 | Initial AC |

### EP-06 — Distributed Processing

| ID | Title | Priority | Target milestone | Refinement |
| --- | --- | --- | --- | --- |
| TE-MSG-001 | Set up durable messaging infrastructure | Must | M05 | Refinement required |
| TE-MSG-002 | Publish messages reliably | Must | M05 | Refinement required |
| TE-MSG-003 | Acknowledge only safe message dispositions | Must | M05 | Refinement required |

### EP-07 — Reliability and Recovery

| ID | Title | Priority | Target milestone | Refinement |
| --- | --- | --- | --- | --- |
| US-REL-001 | Recover automatically from retryable failures | Must | M06 | Initial AC |
| TE-REL-001 | Transactional Outbox | Must | M05 | Initial AC |
| TE-REL-002 | Atomic Execution Claiming | Must | M05 | Initial AC |
| TE-REL-003 | Duplicate message handling | Must | M06 | Initial AC |
| TE-REL-004 | Execution ownership and fencing | Must | M06 | Initial AC |
| TE-REL-005 | Recover abandoned execution | Must | M06 | Initial AC |
| TE-REL-006 | Classify terminal and uncertain failures | Must | M06 | Refinement required |
| US-REL-002 | Manually retry failed executions | Should | Later | Deferred |
| US-REL-003 | Inspect and replay dead-letter jobs | Should | Later | Deferred |

### EP-08 — Worker Management

| ID | Title | Priority | Target milestone | Refinement |
| --- | --- | --- | --- | --- |
| US-WRK-001 | Scale independent workers | Must | M05 | Refinement required |
| TE-WRK-001 | Graceful worker shutdown | Must | M06 | Refinement required |
| US-WRK-002 | Monitor worker heartbeat and availability | Should | Later | Deferred |

### EP-09 — Observability

| ID | Title | Priority | Target milestone | Refinement |
| --- | --- | --- | --- | --- |
| US-OBS-001 | View execution history | Must | M02 | Initial AC |
| US-OBS-002 | View execution attempt details | Must | M03 | Refinement required |
| US-OBS-003 | View system metrics | Must | M07 | Refinement required |
| US-OBS-004 | Check system health | Must | M07 | Refinement required |
| TE-OBS-001 | Structured correlated logging | Must | M07 | Refinement required |
| US-OBS-005 | View security audit records | Should | Later | Deferred |
| TE-OBS-002 | Distributed tracing | Should | Later | Deferred |

### EP-10 — Quality Engineering

| ID | Title | Priority | Target milestone | Refinement |
| --- | --- | --- | --- | --- |
| TE-SYS-002 | Automated unit and integration tests | Must | M01–M08 | Refinement required |
| TE-SYS-003 | Concurrency and recovery test suite | Must | M05–M08 | Refinement required |
| TE-SYS-004 | Performance and scaling validation | Must | M08 | Refinement required |
| TE-SYS-005 | Security and isolation validation | Must | M02–M08 | Refinement required |

### EP-11 — DevOps and Documentation

| ID | Title | Priority | Target milestone | Refinement |
| --- | --- | --- | --- | --- |
| TE-OPS-002 | CI build and test | Must | M01–M08 | Refinement required |
| TE-OPS-003 | API, setup and architecture documentation | Must | M01–M08 | Refinement required |
| TE-OPS-004 | Validate and release MVP | Must | M08 | Refinement required |

### EP-12 — Platform Extensions

| ID | Title | Priority | Target milestone | Refinement |
| --- | --- | --- | --- | --- |
| US-SCH-006 | Schedule continuation jobs | Could | Later | Deferred |
| US-HTTP-001 | Execute external HTTP jobs | Could | Later | Deferred |
| US-OBS-006 | Minimal management dashboard | Could | Later | Deferred |
| US-OBS-007 | Real-time status updates | Could | Later | Deferred |
| US-SCH-007 | Advanced time-zone scheduling | Could | Later | Deferred |
| TE-OPS-005 | .NET client SDK | Could | Later | Deferred |
| TE-OBS-003 | Advanced metrics visualization | Could | Later | Deferred |

## 4. User stories and technical enabler rationale

All US records use the user-value format. For TE records the objective and linked requirements express engineering value. The RTM contains the approved baseline cross-references; criterion-level verification remains subject to refinement.

| ID | Story or enabler objective | Source requirements |
| --- | --- | --- |
| TE-SYS-001 | Implement initialize solution and persistence boundaries to satisfy the linked quality, reliability or delivery objectives. | SR-EXE-001, SR-SYS-001 |
| TE-OPS-001 | Implement reproducible local development environment to satisfy the linked quality, reliability or delivery objectives. | SR-OPS-001, SR-OPS-003 |
| US-APP-001 | As a technical administrator, I want to register independent client applications, so that I can share the platform without mixing ownership. | SR-APP-004 |
| US-SEC-001 | As an integration developer, I want to authenticate my application with its own API key, so that I can submit jobs securely. | SR-SEC-001 |
| US-SEC-002 | As a client application developer, I want to access only my authorized resources and handlers, so that I can keep other applications' jobs private. | SR-SEC-002 |
| US-JOB-001 | As a backend developer, I want to submit background jobs through a REST API, so that I can offload work without blocking requests. | SR-APP-001, SR-JOB-001, SR-SYS-004 |
| US-JOB-002 | As a backend developer, I want to receive clear validation errors, so that I can avoid creating invalid work. | SR-EXE-001, SR-JOB-001, SR-SEC-002 |
| US-JOB-003 | As a backend developer, I want to view the current status of my jobs, so that I can track their progress. | SR-JOB-002 |
| US-JOB-004 | As an integration developer, I want to submit jobs idempotently, so that I can retry uncertain API requests without creating duplicates. | SR-JOB-001, SR-REL-002, SR-SEC-002 |
| US-SCH-001 | As a backend developer, I want to schedule a job immediately, so that I can process work as soon as capacity is available. | SR-SCH-001 |
| US-SCH-002 | As a backend developer, I want to schedule a background job for future execution, so that I can automate time-dependent tasks. | SR-SCH-001 |
| US-SCH-003 | As a backend developer, I want to schedule a recurring job, so that I can automate repeated tasks. | SR-SCH-001 |
| TE-SCH-001 | Implement detect and materialize due work to satisfy the linked quality, reliability or delivery objectives. | SR-REL-002, SR-SCH-001 |
| TE-SCH-002 | Implement implement default misfire and overlap policies to satisfy the linked quality, reliability or delivery objectives. | SR-SCH-001 |
| TE-EXE-001 | Implement implement registered handler resolution to satisfy the linked quality, reliability or delivery objectives. | SR-EXE-001 |
| TE-EXE-002 | Implement enforce execution state transitions to satisfy the linked quality, reliability or delivery objectives. | SR-JOB-002 |
| TE-EXE-003 | Implement persist execution and attempt history to satisfy the linked quality, reliability or delivery objectives. | SR-JOB-002 |
| TE-EXE-004 | Implement implement cooperative timeout to satisfy the linked quality, reliability or delivery objectives. | SR-REL-002 |
| TE-MSG-001 | Implement set up durable messaging infrastructure to satisfy the linked quality, reliability or delivery objectives. | SR-REL-002, SR-WRK-001 |
| TE-MSG-002 | Implement publish messages reliably to satisfy the linked quality, reliability or delivery objectives. | SR-REL-002 |
| TE-MSG-003 | Implement acknowledge only safe message dispositions to satisfy the linked quality, reliability or delivery objectives. | SR-REL-002 |
| US-REL-001 | As a backend developer, I want to recover automatically from retryable failures, so that I can reduce manual intervention. | SR-REL-001, SR-REL-002 |
| TE-REL-001 | Implement transactional Outbox to satisfy the linked quality, reliability or delivery objectives. | SR-REL-002 |
| TE-REL-002 | Implement atomic Execution Claiming to satisfy the linked quality, reliability or delivery objectives. | SR-REL-002 |
| TE-REL-003 | Implement duplicate message handling to satisfy the linked quality, reliability or delivery objectives. | SR-REL-002 |
| TE-REL-004 | Implement execution ownership and fencing to satisfy the linked quality, reliability or delivery objectives. | SR-REL-002 |
| TE-REL-005 | Implement recover abandoned execution to satisfy the linked quality, reliability or delivery objectives. | SR-REL-002 |
| TE-REL-006 | Implement classify terminal and uncertain failures to satisfy the linked quality, reliability or delivery objectives. | SR-REL-001 |
| US-WRK-001 | As a DevOps engineer, I want to add independent workers, so that I can increase capacity without redeploying the API. | SR-WRK-001 |
| TE-WRK-001 | Implement graceful worker shutdown to satisfy the linked quality, reliability or delivery objectives. | SR-REL-002 |
| US-OBS-001 | As a backend developer, I want to view paginated execution history, so that I can investigate past failures and progress. | SR-JOB-002 |
| US-OBS-002 | As a backend developer, I want to inspect execution attempt details, so that I can diagnose retries and failures. | SR-JOB-002 |
| US-OBS-003 | As a DevOps engineer, I want to view system metrics, so that I can understand workload and operational health. | SR-OBS-001 |
| US-OBS-004 | As a DevOps engineer, I want to check system health, so that I can distinguish healthy components from unavailable dependencies. | SR-OBS-001 |
| TE-OBS-001 | Implement structured correlated logging to satisfy the linked quality, reliability or delivery objectives. | SR-OBS-001, SR-SEC-002 |
| TE-SYS-002 | Implement automated unit and integration tests to satisfy the linked quality, reliability or delivery objectives. | SR-SYS-002 |
| TE-SYS-003 | Implement concurrency and recovery test suite to satisfy the linked quality, reliability or delivery objectives. | SR-REL-002, SR-SYS-002 |
| TE-SYS-004 | Implement performance and scaling validation to satisfy the linked quality, reliability or delivery objectives. | SR-JOB-001, SR-JOB-002, SR-SCH-001, SR-SYS-005, SR-WRK-001 |
| TE-SYS-005 | Implement security and isolation validation to satisfy the linked quality, reliability or delivery objectives. | SR-SEC-001, SR-SEC-002, SR-SYS-002 |
| TE-OPS-002 | Implement cI build and test to satisfy the linked quality, reliability or delivery objectives. | SR-OPS-002 |
| TE-OPS-003 | Implement aPI, setup and architecture documentation to satisfy the linked quality, reliability or delivery objectives. | SR-APP-002, SR-SYS-003 |
| TE-OPS-004 | Implement validate and release MVP to satisfy the linked quality, reliability or delivery objectives. | SR-SYS-003, SR-SYS-004, SR-SYS-005 |
| US-JOB-005 | As a backend developer, I want to update job definitions, so that I can change future work without rewriting history. | SR-JOB-001 |
| US-JOB-006 | As a backend developer, I want to cancel eligible jobs, so that I can avoid unnecessary work. | SR-JOB-003 |
| US-SCH-004 | As a backend developer, I want to pause and resume recurring jobs, so that I can control future occurrences. | SR-SCH-001 |
| US-SCH-005 | As a backend developer, I want to configure scheduling policies, so that I can control misfires and overlapping executions. | SR-SCH-001 |
| US-REL-002 | As an operator, I want to manually retry failed work, so that I can recover after correcting a problem. | SR-JOB-003 |
| US-REL-003 | As an operator, I want to inspect and replay dead-letter jobs, so that I can recover failed jobs under safe policies. | SR-REL-003 |
| US-WRK-002 | As a DevOps engineer, I want to monitor worker availability, so that I can detect unhealthy capacity. | SR-WRK-002 |
| US-SEC-003 | As an administrator, I want to manage human roles and sign-in, so that I can control management access. | SR-SEC-003 |
| US-APP-002 | As an administrator, I want to manage application credentials and lifecycle, so that I can respond to credential or application changes. | SR-APP-004, SR-SEC-001 |
| US-OBS-005 | As an administrator, I want to view security audit records, so that I can investigate security events. | SR-SEC-004 |
| TE-OBS-002 | Implement distributed tracing to satisfy the linked quality, reliability or delivery objectives. | SR-OBS-002 |
| US-JOB-007 | As a backend developer, I want to set job priorities, so that I can process important work sooner. | SR-WRK-001 |
| US-SCH-006 | As a backend developer, I want to schedule continuation jobs, so that I can run dependent work after success. | SR-SCH-002 |
| US-HTTP-001 | As an integration developer, I want to schedule permitted HTTP calls, so that I can integrate services in other languages. | SR-HTTP-001 |
| US-OBS-006 | As an operator, I want to use a minimal management dashboard, so that I can inspect and manage supported jobs conveniently. | SR-JOB-002 |
| US-OBS-007 | As an operator, I want to receive real-time job status updates, so that I can observe execution without repeated polling. | SR-JOB-002 |
| US-SCH-007 | As a backend developer, I want to schedule in supported time zones, so that I can express local-time business schedules. | SR-SCH-001 |
| TE-OPS-005 | Implement .NET client SDK to satisfy the linked quality, reliability or delivery objectives. | SR-APP-003 |
| TE-OBS-003 | Implement advanced metrics visualization to satisfy the linked quality, reliability or delivery objectives. | SR-OBS-001, SR-SYS-005 |

## 5. Detailed specifications and acceptance criteria

BDD scenarios are written in Given–When–Then form to describe externally observable or technically verifiable behavior. Scenario IDs are local to each backlog item (AC-01 etc.). Test catalogue IDs are cross-referenced in the RTM.

### US-JOB-001 — Submit jobs

As a backend developer, I want to submit background jobs through a REST API, so that I can offload work without blocking requests.

- Priority: Must Have; target: MVP v1.0.0 (M02)
- Dependencies: US-APP-001, US-JOB-002, TE-SYS-001
- Traceability: FR-JOB-001, FR-JOB-002, FR-JOB-004
- Verification references: TC-REL-001, TC-REL-002, TC-PROP-JOB-004
- Status: Not Started; Ready gate pending

**AC-01**

```gherkin
Given a valid authorized immediate submission
When it is accepted
Then 202 references a durably persisted job, execution and dispatch intent (once distributed milestone is complete).
```

**AC-02**

```gherkin
Given invalid payload
When submitted
Then 400 is returned and no job is created.
```

**AC-03**

```gherkin
Given an injected persistence failure
When the transaction fails
Then no partial records or successful acceptance exist.
```


### US-SCH-002 — Schedule a delayed job

As a backend developer, I want to schedule a background job for future execution, so that I can automate time-dependent tasks.

- Priority: Must Have; target: MVP v1.0.0 (M04)
- Dependencies: US-JOB-001, TE-SCH-001
- Traceability: FR-SCH-002, FR-SCH-005, BR-SCH-002, UC-03
- Verification references: TC-SCH-001, TC-SCH-004
- Status: Not Started; Ready gate pending

**AC-01**

```gherkin
Given a future UTC due time
When a delayed job is accepted
Then it is durably scheduled.
```

**AC-02**

```gherkin
Given current time before due time
When the scheduler polls
Then no execution is started.
```

**AC-03**

```gherkin
Given a persisted delayed schedule
When the scheduler restarts after due time
Then it is eligible for recovery.
```


### US-SCH-003 — Schedule a recurring job

As a backend developer, I want to schedule a recurring job, so that I can automate repeated tasks.

- Priority: Must Have; target: MVP v1.0.0 (M04)
- Dependencies: US-JOB-001, TE-SCH-001, TE-SCH-002
- Traceability: FR-SCH-003, FR-SCH-004, BR-SCH-003, BR-SCH-004, UC-04
- Verification references: TC-SCH-002, TC-SCH-003, TC-PROP-SCH-006
- Status: Not Started; Ready gate pending

**AC-01**

```gherkin
Given a supported valid cron
When a recurring job is submitted
Then the definition and next UTC occurrence are persisted.
```

**AC-02**

```gherkin
Given invalid cron
When submitted
Then 400 is returned without saving the definition.
```

**AC-03**

```gherkin
Given two schedulers detect the same occurrence
When both materialize it
Then at most one occurrence execution exists.
```


### US-JOB-004 — Submit jobs idempotently

As an integration developer, I want to submit jobs idempotently, so that I can retry uncertain API requests without creating duplicates.

- Priority: Must Have; target: MVP v1.0.0 (M06)
- Dependencies: US-JOB-001, US-SEC-002
- Traceability: FR-JOB-011, BR-JOB-006, BR-JOB-007, UC-21
- Verification references: TC-JOB-001, TC-JOB-002, TC-JOB-003, TC-PROP-JOB-007
- Status: Not Started; Ready gate pending

**AC-01**

```gherkin
Given an accepted scoped key and equivalent request
When the same application repeats it
Then the original submission reference is returned with no new job.
```

**AC-02**

```gherkin
Given the same scoped key and a different fingerprint
When submitted
Then 409 is returned and no new job is created.
```

**AC-03**

```gherkin
Given two distinct applications
When they use the same key
Then both may independently create jobs.
```

**AC-04**

```gherkin
Given concurrent submissions with the same scoped key
When equivalent requests are processed
Then at most one job is created and the same submission reference is returned.
```

For conflicting requests, only the winning fingerprint may create the job; the other returns 409 Conflict.

**AC-05**

```gherkin
Given a committed submission with a valid retained idempotency key
When the API process is restarted and the equivalent request is submitted within retention
Then the original reference is returned with no duplicate records.
```

Replay remains authenticated and authorized. Fingerprint normalization, expiry mechanics, key limits and atomic uniqueness remain design decisions under GAP-009.

### US-REL-001 — Recover automatically from retryable failures

As a backend developer, I want to recover automatically from retryable failures, so that I can reduce manual intervention.

- Priority: Must Have; target: MVP v1.0.0 (M06)
- Dependencies: TE-REL-006, TE-EXE-002, TE-EXE-003
- Traceability: FR-REL-002, FR-REL-003, FR-REL-004, FR-REL-005, BR-REL-001, BR-REL-002, BR-REL-004, BR-REL-005, IS-05
- Verification references: TC-REL-003, TC-REL-004, TC-REL-005
- Status: Not Started; Ready gate pending

**AC-01**

```gherkin
Given a safe transient failure and remaining attempts
When failure is recorded
Then the same execution schedules a new attempt after persisted backoff.
```

**AC-02**

```gherkin
Given a permanent failure
When recorded
Then no automatic retry is scheduled.
```

**AC-03**

```gherkin
Given the last allowed attempt fails
When safely finalized
Then the execution is Failed and no further automatic retry occurs.
```


### US-SEC-002 — Access only authorized resources and handlers

As a client application developer, I want to access only my authorized resources and handlers, so that I can keep other applications' jobs private.

- Priority: Must Have; target: MVP v1.0.0 (M07)
- Dependencies: US-SEC-001, US-APP-001
- Traceability: FR-APP-003, FR-SEC-003, FR-SEC-004, FR-SEC-005, BR-JOB-001, BR-SEC-002, BR-SEC-003, BR-SEC-004, BR-SEC-005
- Verification references: TC-SEC-001, TC-SEC-002, TC-SEC-003
- Status: Not Started; Ready gate pending

**AC-01**

```gherkin
Given an authenticated app with allowed resource/handler
When it requests its own data or allowed operation
Then access succeeds.
```

**AC-02**

```gherkin
Given a foreign object ID
When an authenticated app requests it
Then no foreign details are returned (404); forbidden operations/handlers return 403.
```

**AC-03**

```gherkin
Given invalid credentials
When a protected operation is requested
Then 401 is returned.
```


### US-OBS-001 — View execution history

As a backend developer, I want to view paginated execution history, so that I can investigate past failures and progress.

- Priority: Must Have; target: MVP v1.0.0 (M02)
- Dependencies: US-JOB-003, US-SEC-002, TE-EXE-003
- Traceability: FR-JOB-007, UC-11
- Verification references: TC-OBS-001, TC-OBS-002, TC-SEC-002
- Status: Not Started; Ready gate pending

**AC-01**

```gherkin
Given an owned job with execution history
When valid/default pagination is supplied
Then the response contains only an ordered bounded page of owned history.
```

**AC-02**

```gherkin
Given an owned existing job with no matching executions
When queried
Then 200 returns an empty page.
```

**AC-03**

```gherkin
Given invalid pagination or foreign ownership
When queried
Then 400 or 404 respectively is returned without exposing data.
```


### TE-REL-001 — Transactional Outbox

Technical enabler: Transactional Outbox.

- Priority: Must Have; target: MVP v1.0.0 (M05)
- Dependencies: TE-SYS-001, US-JOB-001
- Traceability: FR-MSG-003, NFR-JOB-005, BR-JOB-004, BR-MSG-001
- Verification references: TC-REL-001, TC-REL-002, TC-MSG-002
- Status: Not Started; Ready gate pending

**AC-01**

```gherkin
Given PostgreSQL is available and broker is unavailable
When an immediate job is submitted
Then job/execution/intent are committed and 202 returned; later publishing drains intent.
```

**AC-02**

```gherkin
Given a fault inside the acceptance transaction
When the transaction rolls back
Then neither the new records nor intent persist.
```

**AC-03**

```gherkin
Given broker acceptance before publisher crash
When intent is retried
Then duplicate publication is safely tolerated by the consumer.
```


### TE-REL-002 — Atomic Execution Claiming

Technical enabler: Atomic Execution Claiming.

- Priority: Must Have; target: MVP v1.0.0 (M05)
- Dependencies: TE-EXE-002, TE-EXE-003
- Traceability: FR-REL-006, BR-EXE-006, IS-04
- Verification references: TC-EXE-001
- Status: Not Started; Ready gate pending

**AC-01**

```gherkin
Given an eligible execution and two consumers
When both claim concurrently
Then one valid claim and one new attempt exist.
```

**AC-02**

```gherkin
Given a terminal execution
When claim is attempted
Then no handler is invoked.
```

**AC-03**

```gherkin
Given incompatible ownership or state
When claim is attempted
Then it is rejected without invalid mutation.
```


### TE-REL-003 — Duplicate message handling

Technical enabler: Duplicate message handling.

- Priority: Must Have; target: MVP v1.0.0 (M06)
- Dependencies: TE-REL-002, TE-MSG-003
- Traceability: FR-REL-007, FR-REL-008, BR-REL-006, BR-MSG-004, IS-07
- Verification references: TC-MSG-001, TC-MSG-002, TC-PROP-REL-012
- Status: Not Started; Ready gate pending

**AC-01**

```gherkin
Given a Succeeded execution and redelivery
When another worker consumes it
Then no new attempt or handler invocation occurs and it is safely ACKed.
```

**AC-02**

```gherkin
Given an active valid owner
When a duplicate arrives
Then no unauthorized new claim occurs and a safe durable disposition governs it.
```

**AC-03**

```gherkin
Given a stable operation identity
When a safely retried demo effect executes
Then the controlled effect is not duplicated.
```


### TE-REL-004 — Execution ownership and fencing

Technical enabler: Execution ownership and fencing.

- Priority: Must Have; target: MVP v1.0.0 (M06)
- Dependencies: TE-REL-002
- Traceability: BR-EXE-007, BR-WRK-002, BR-WRK-004
- Verification references: TC-EXE-002, TC-PROP-REL-013
- Status: Not Started; Ready gate pending

**AC-01**

```gherkin
Given previous ownership version 7 and safe recovery to version 8
When the old owner writes a success result
Then the write is rejected.
```

**AC-02**

```gherkin
Given a current owner
When it renews its lease
Then ownership remains valid.
```

**AC-03**

```gherkin
Given expired ownership
When recovery is evaluated
Then expiry alone is not treated as termination proof.
```


### TE-EXE-004 — Implement cooperative timeout

Technical enabler: Implement cooperative timeout.

- Priority: Must Have; target: MVP v1.0.0 (M06)
- Dependencies: TE-EXE-001, TE-EXE-002
- Traceability: FR-EXE-009, BR-EXE-008, BR-EXE-009, IS-09
- Verification references: TC-EXE-003, TC-PROP-EXE-007
- Status: Not Started; Ready gate pending

**AC-01**

```gherkin
Given a cooperative handler exceeding timeout
When cancellation is requested
Then completion or cancellation is detected and recorded safely.
```

**AC-02**

```gherkin
Given a handler ignoring cancellation
When grace expires
Then Kovan does not claim that the handler stopped or immediately start an unsafe retry.
```

**AC-03**

```gherkin
Given uncertain termination
When the outcome is evaluated
Then unresolved diagnostics are durably persisted, unsafe retries and overlapping executions are blocked, and safe recovery policy governs further action.
```


### TE-REL-005 — Recover abandoned execution

Technical enabler: Recover abandoned execution.

- Priority: Must Have; target: MVP v1.0.0 (M06)
- Dependencies: TE-REL-004, TE-REL-006, TE-REL-003
- Traceability: FR-REL-009, NFR-REL-003, BR-REL-007, BR-REL-008, BR-WRK-003, IS-06
- Verification references: TC-REL-006, TC-REL-007, TC-REL-009
- Status: Not Started; Ready gate pending

**AC-01**

```gherkin
Given an abandoned safely recoverable execution
When the recovery mechanism establishes valid ownership
Then eligible work is recovered with preserved attempt history.
```

**AC-02**

```gherkin
Given ambiguous external side effect or termination
When recovery is evaluated
Then no unsafe repeated operation occurs, unresolved diagnostics and containment are durable, and the unresolved execution is visible in authorized history.
```

**AC-03**

```gherkin
Given an old owner returns
When it attempts to update state
Then stale fencing prevents mutation.
```

### Approved behavioral constraints for TE-SCH-002 (refinement required)

These requirements are binding on implementation but do not mark the item Ready or add another fully refined story:

- Classify as missed only undispatched occurrences whose lateness exceeds the threshold (default 60 seconds); verify the exact boundary.
- Under Fire Once Now, coalesce the missed set and evaluate its recovery candidate before normal due occurrences. Evaluate Skip for each, including unresolved prior work that cannot safely overlap.
- At a 12:30 UTC restart of a five-minute schedule, coalesce the five missed occurrences between 12:05 and 12:25; evaluate 12:30 as normal due work. If the recovery is active, the 12:30 occurrence is skipped. Preserve the next normal occurrence at 12:35.
- Persist skipped outcomes and reasons, preserve the original cron cadence, and prevent repeated or concurrent materialization of the same recovery event.
- Resolve recovery identity, atomic cursor changes and detailed deterministic tests before Ready (GAP-010; TC-SCH-003).

### Approved behavioral constraints for TE-REL-005 / TE-REL-006 / TE-EXE-004

Safe Recovery & Containment is mandatory. An uncertain outcome must survive process restart, remain visible in authorized execution history, and block unsafe retry/overlap. Fencing protects the platform's writes; external idempotency or reconciliation may establish retry safety but lease expiry alone does not. The durable state model and recovery transitions are open design decisions (GAP-004). No manual retry dashboard, DLQ replay or new executor is introduced into MVP.

## 6. Dependency and delivery strategy

Dependencies here describe conceptual prerequisites, not a finalized sprint graph. Develop vertical slices, using local execution first, then the broker. Access protection must be designed and developed early even if the full security milestone is M07. Never publicly expose an unsecured milestone build. TE-REL-001 extends the acceptance transaction with outbox in the distributed milestone; US-JOB-001's complete distributed acceptance criteria are not Done merely because the local slice works. Test continuously. Resolve open decisions before affected work is Ready (see RTM GAP-004 and GAP-008 onward).

| Must item | Initial dependency candidates |
| --- | --- |
| TE-SYS-001 | — |
| TE-OPS-001 | — |
| US-APP-001 | TE-SYS-001 |
| US-SEC-001 | US-APP-001 |
| US-SEC-002 | US-SEC-001, US-APP-001 |
| US-JOB-001 | US-APP-001, US-JOB-002, TE-SYS-001 |
| US-JOB-002 | TE-SYS-001 |
| US-JOB-003 | US-JOB-001 |
| US-JOB-004 | US-JOB-001, US-SEC-002 |
| US-SCH-001 | US-JOB-001, TE-EXE-001 |
| US-SCH-002 | US-JOB-001, TE-SCH-001 |
| US-SCH-003 | US-JOB-001, TE-SCH-001, TE-SCH-002 |
| TE-SCH-001 | TE-SYS-001, TE-EXE-002 |
| TE-SCH-002 | TE-SCH-001 |
| TE-EXE-001 | TE-SYS-001 |
| TE-EXE-002 | TE-SYS-001 |
| TE-EXE-003 | TE-SYS-001, TE-EXE-002 |
| TE-EXE-004 | TE-EXE-001, TE-EXE-002 |
| TE-MSG-001 | TE-OPS-001 |
| TE-MSG-002 | TE-REL-001, TE-MSG-001 |
| TE-MSG-003 | TE-REL-002, TE-MSG-001 |
| US-REL-001 | TE-REL-006, TE-EXE-002, TE-EXE-003 |
| TE-REL-001 | TE-SYS-001, US-JOB-001 |
| TE-REL-002 | TE-EXE-002, TE-EXE-003 |
| TE-REL-003 | TE-REL-002, TE-MSG-003 |
| TE-REL-004 | TE-REL-002 |
| TE-REL-005 | TE-REL-004, TE-REL-006, TE-REL-003 |
| TE-REL-006 | TE-EXE-002 |
| US-WRK-001 | TE-MSG-001, TE-REL-002 |
| TE-WRK-001 | US-WRK-001, TE-REL-004 |
| US-OBS-001 | US-JOB-003, US-SEC-002, TE-EXE-003 |
| US-OBS-002 | TE-EXE-003, US-SEC-002 |
| US-OBS-003 | TE-OPS-001 |
| US-OBS-004 | TE-OPS-001 |
| TE-OBS-001 | TE-SYS-001 |
| TE-SYS-002 | TE-SYS-001 |
| TE-SYS-003 | TE-SYS-002 |
| TE-SYS-004 | US-WRK-001, US-OBS-003 |
| TE-SYS-005 | US-SEC-002 |
| TE-OPS-002 | TE-SYS-001 |
| TE-OPS-003 | — |
| TE-OPS-004 | TE-SYS-003, TE-SYS-004, TE-SYS-005, TE-OPS-002, TE-OPS-003 |


| Milestone | Indicative outcome | Release |
| --- | --- | --- |
| M01 | Foundation; solution, persistence, environment and CI start | v0.1.0 |
| M02 | Job management, definitions and application identity | v0.2.0 |
| M03 | Internal handler registry and local execution | v0.3.0 |
| M04 | Delayed and recurring scheduling, default policies | v0.4.0 |
| M05 | Broker/outbox and independent workers | v0.5.0 |
| M06 | Reliability, retry, fencing, timeout and recovery | v0.6.0 |
| M07 | Complete security and observability | v0.7.0 |
| M08 | Validation, load evidence, documentation and release | v1.0.0 |

These follow charter milestones; the 8–12 week estimate is a working forecast, not a deadline. Technical debt, test work and documentation are part of delivery. Estimate at refinement using Fibonacci 1, 2, 3, 5, 8, 13, 21 points, split oversized work, and revise only before commitment unless scope changes. Do not equate points with hours.

## 7. Definition of Ready and Done

### Definition of Ready

- [ ] Clear actor/objective and user value or engineering rationale.
- [ ] Explicit, verifiable acceptance criteria and applicable failure scenarios.
- [ ] Traceable requirements, business rules and tests.
- [ ] Dependencies and relevant constraints understood.
- [ ] Security, reliability and data ownership considered.
- [ ] Small enough to implement and verify; estimate agreed.
- [ ] Relevant policy/design decisions resolved.
- [ ] Priority and target release clear.

### Definition of Done

- [ ] Implementation satisfies acceptance criteria and linked business rules.
- [ ] Unit and required database/broker integration tests pass; applicable negative, concurrency and recovery tests pass.
- [ ] Security, error paths and limits addressed; no hardcoded or exposed secrets.
- [ ] Relevant logs/metrics and documentation updated.
- [ ] Build and CI green; meaningful Conventional Commit recorded.
- [ ] Verification evidence linked and RTM updated.

Lifecycle: Backlog → Refinement → Ready → In Progress → Review → Done (or Blocked until resolved). Story acceptance is not sufficient to override failed integration or security tests. No backlog item is Ready merely because it appears in this document.

## 8. Documentation and release deliverables

Approved clarification to TE-OPS-003: maintain English SRS, backlog, RTM, OpenAPI, README/setup, ERD/migrations, architecture and sequence diagrams, ADRs and demonstration instructions; keep artifacts synchronized. Approved clarification to TE-OPS-004: produce evidence for all charter AC-01–AC-18, measured workload/scaling report, demo recordings or reproducible scenarios, security/recovery gates, and versioned release notes. No additional feature scope is implied; these make existing charter deliverables explicit. Release v1.0.0 only after all mandatory gates pass.

## 9. Change management

Record change requests and traceability impact before prioritization. Do not add unapproved features to implementation scope. Review sources, dependencies, business rules, data model/constraints and verification; approve, defer or reject. Update affected SRS/backlog/RTM records consistently and preserve IDs. The project developer approved Requirements Baseline v1.0 on 2026-12-27. All 61 items retain their original priority and remain Not Started. The 13 initially detailed items are not automatically Ready; the remaining 29 Must items require detailed refinement before development. Use controlled baseline revisions for behavior, scope and quality-target changes.
