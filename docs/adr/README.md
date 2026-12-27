# Kovan — Architecture Decision Records

The 20 architecture choices below consolidate decisions approved through Phase 3.14 on 2026-12-27. Dates record consolidation, not independently reconstructed approval timestamps. The Phase 3.15 architecture review is tracked in [Architecture Review](../06-architecture-review.md). Accepted ADRs are decisions, not proof that features are implemented.

| ID | Decision | Status |
| --- | --- | --- |
| ADR-001 | [Adopt .NET 10 LTS](0001-adopt-dotnet-10-lts.md) | Accepted |
| ADR-002 | [Adopt Clean Architecture](0002-adopt-clean-architecture.md) | Accepted |
| ADR-003 | [Use Independently Deployable Hosts](0003-use-independently-deployable-hosts.md) | Accepted |
| ADR-004 | [Adopt Pragmatic CQRS](0004-adopt-pragmatic-cqrs.md) | Accepted |
| ADR-005 | [Use PostgreSQL as Source of Truth](0005-use-postgresql-as-source-of-truth.md) | Accepted |
| ADR-006 | [Use RabbitMQ as Message Broker](0006-use-rabbitmq-as-message-broker.md) | Accepted |
| ADR-007 | [Implement a Custom Scheduling Engine](0007-implement-a-custom-scheduling-engine.md) | Accepted |
| ADR-008 | [Adopt Transactional Outbox Pattern](0008-adopt-transactional-outbox.md) | Accepted |
| ADR-009 | [Adopt At-Least-Once Message Delivery](0009-adopt-at-least-once-message-delivery.md) | Accepted |
| ADR-010 | [Implement Atomic Execution Claiming](0010-implement-atomic-execution-claiming.md) | Accepted |
| ADR-011 | [Adopt Lease-Based Ownership and Fencing](0011-adopt-lease-based-ownership-and-fencing.md) | Accepted |
| ADR-012 | [Use Database-Persisted Retry Scheduling](0012-use-database-persisted-retry-scheduling.md) | Accepted |
| ADR-013 | [Adopt Application-Scoped Idempotency](0013-adopt-application-scoped-idempotency.md) | Accepted |
| ADR-014 | [Adopt API Key Authentication](0014-adopt-api-key-authentication.md) | Accepted |
| ADR-015 | [Defer Redis Adoption](0015-defer-redis-adoption.md) | Accepted |
| ADR-016 | [Adopt OpenTelemetry-Based Observability](0016-adopt-opentelemetry-based-observability.md) | Accepted |
| ADR-017 | [Adopt Container-Based Integration Testing](0017-adopt-container-based-integration-testing.md) | Accepted |
| ADR-018 | [Adopt Internal Job Execution for MVP](0018-adopt-internal-job-execution-for-mvp.md) | Accepted |
| ADR-019 | [Use Docker Compose for Local Deployment](0019-use-docker-compose-for-local-deployment.md) | Accepted |
| ADR-020 | [Adopt Uncertain Execution Outcome Handling](0020-adopt-uncertain-execution-outcome-handling.md) | Accepted |

## Maintenance convention

- Use permanent numerical IDs and descriptive kebab-case filenames.
- Use Proposed before approval, Accepted after approval, Rejected for a considered but declined record, and Superseded for an older accepted decision replaced by a new ADR.
- Keep historical decisions. Add links in both directions when superseding; never delete or silently rewrite historical rationale.
- Include context, alternatives, decision, consequences, traceability and follow-up. Use a change request when behavior/scope/quality target changes.
- Review relevant ADRs with [SRS](../02-software-requirements-specification.md), [RTM](../04-requirements-traceability-matrix.md) and [Architecture](../05-software-architecture-document.md).
- See [ADR template](template.md) for new records.
