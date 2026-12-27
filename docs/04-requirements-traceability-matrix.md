# Kovan — Requirements Traceability Matrix

> Schedule. Execute. Scale.

| Property | Value |
| --- | --- |
| Product | Kovan |
| Document version | 1.0 |
| Date | 2026-12-27 |
| Status | Approved requirements baseline — Phase 2.10 |
| Target release | MVP v1.0.0 |
| Owner | Project developer |

The RTM is the approved bidirectional requirements baseline matrix: source → requirement → backlog/use case/rule → planned verification, and reverse. It separates linkage coverage from implementation and evidence coverage.

**Baseline:** [Project Charter](01-project-charter.md). Companion documents: [Software Requirements Specification](02-software-requirements-specification.md), [Product Backlog](03-product-backlog.md), [Requirements Traceability Matrix](04-requirements-traceability-matrix.md).

Approved by the project developer on 2026-12-27. Requirements Baseline v1.0 records the agreed product behavior and scope; implementation, verification, production readiness, and external stakeholder validation are not established. Proposed verification candidates and unresolved design decisions remain explicitly marked. Resolve the applicable gaps before the affected work is Ready. The document version is independent of the software release version.

## 1. Record and lifecycle standard

Each relation uses stable IDs. Business objectives (BR-SYS) are distinct from domain business rules (BR-JOB, BR-SCH, etc.). One requirement may relate to many work items; the table identifies a primary work item and candidate verification references. Test references in the per-requirement tables are work-item-level candidate scenarios, not a claim that every criterion is covered. Refine each row into explicit criterion-to-test relationships before implementation and confirm coverage from evidence.

Priority and target release inherit the SRS. Implementation status is Not Started for all catalogue entries; verification status is Not Verified for all. All TC scenarios are designed/planned only, and additional proposal tests are explicitly identified. Deferred work requires separate verification design when prioritized.

## 2. Business to stakeholder matrix

| Business requirement | Stakeholder requirements |
| --- | --- |
| BR-SYS-001 | SR-JOB-001, SR-SCH-001, SR-JOB-003, SR-SCH-002 |
| BR-SYS-002 | SR-APP-001, SR-APP-002, SR-SYS-004 |
| BR-SYS-003 | SR-REL-001, SR-REL-002, SR-REL-003, SR-SYS-005 |
| BR-SYS-004 | SR-WRK-001 |
| BR-SYS-005 | SR-JOB-002, SR-OBS-001, SR-WRK-002, SR-OBS-002 |
| BR-SYS-006 | SR-APP-004, SR-SEC-001, SR-SEC-002, SR-SEC-003, SR-SEC-004 |
| BR-SYS-007 | SR-EXE-001, SR-HTTP-001, SR-APP-003, SR-SYS-001, SR-SYS-002, SR-OPS-001, SR-OPS-002, SR-SYS-003, SR-OPS-003 |

## 3. Stakeholder to backlog matrix

| Stakeholder requirement | Origin | Priority | Linked backlog items |
| --- | --- | --- | --- |
| SR-JOB-001 | BR-SYS-001 | Must | US-JOB-001, US-JOB-002, US-JOB-004, TE-SYS-004, US-JOB-005 |
| SR-SCH-001 | BR-SYS-001 | Must | US-SCH-001, US-SCH-002, US-SCH-003, TE-SCH-001, TE-SCH-002, TE-SYS-004, US-SCH-004, US-SCH-005, US-SCH-007 |
| SR-REL-001 | BR-SYS-003 | Must | US-REL-001, TE-REL-006 |
| SR-JOB-002 | BR-SYS-005 | Must | US-JOB-003, TE-EXE-002, TE-EXE-003, US-OBS-001, US-OBS-002, TE-SYS-004, US-OBS-006, US-OBS-007 |
| SR-EXE-001 | BR-SYS-007 | Must | TE-SYS-001, US-JOB-002, TE-EXE-001 |
| SR-JOB-003 | BR-SYS-001 | Should | US-JOB-006, US-REL-002 |
| SR-SCH-002 | BR-SYS-001 | Could | US-SCH-006 |
| SR-WRK-001 | BR-SYS-004 | Must | TE-MSG-001, US-WRK-001, TE-SYS-004, US-JOB-007 |
| SR-REL-002 | BR-SYS-003 | Must | US-JOB-004, TE-SCH-001, TE-EXE-004, TE-MSG-001, TE-MSG-002, TE-MSG-003, US-REL-001, TE-REL-001, TE-REL-002, TE-REL-003, TE-REL-004, TE-REL-005, TE-WRK-001, TE-SYS-003 |
| SR-OBS-001 | BR-SYS-005 | Must | US-OBS-003, US-OBS-004, TE-OBS-001, TE-OBS-003 |
| SR-WRK-002 | BR-SYS-005 | Should | US-WRK-002 |
| SR-REL-003 | BR-SYS-003 | Should | US-REL-003 |
| SR-OBS-002 | BR-SYS-005 | Should | TE-OBS-002 |
| SR-APP-001 | BR-SYS-002 | Must | US-JOB-001 |
| SR-APP-002 | BR-SYS-002 | Must | TE-OPS-003 |
| SR-HTTP-001 | BR-SYS-007 | Could | US-HTTP-001 |
| SR-APP-003 | BR-SYS-007 | Could | TE-OPS-005 |
| SR-APP-004 | BR-SYS-006 | Must | US-APP-001, US-APP-002 |
| SR-SEC-001 | BR-SYS-006 | Must | US-SEC-001, TE-SYS-005, US-APP-002 |
| SR-SEC-002 | BR-SYS-006 | Must | US-SEC-002, US-JOB-002, US-JOB-004, TE-OBS-001, TE-SYS-005 |
| SR-SEC-003 | BR-SYS-006 | Should | US-SEC-003 |
| SR-SEC-004 | BR-SYS-006 | Should | US-OBS-005 |
| SR-SYS-001 | BR-SYS-007 | Must | TE-SYS-001 |
| SR-SYS-002 | BR-SYS-007 | Must | TE-SYS-002, TE-SYS-003, TE-SYS-005 |
| SR-OPS-001 | BR-SYS-007 | Must | TE-OPS-001 |
| SR-OPS-002 | BR-SYS-007 | Must | TE-OPS-002 |
| SR-SYS-003 | BR-SYS-007 | Must | TE-OPS-003, TE-OPS-004 |
| SR-SYS-004 | BR-SYS-002 | Must | US-JOB-001, TE-OPS-004 |
| SR-SYS-005 | BR-SYS-003 | Must | TE-SYS-004, TE-OPS-004, TE-OBS-003 |
| SR-OPS-003 | BR-SYS-007 | Must | TE-OPS-001 |

## 4. Functional requirement traceability

| Requirement | Source | Priority | Primary backlog | Planned verification candidates |
| --- | --- | --- | --- | --- |
| FR-JOB-001 | SR-JOB-001 | Must | US-JOB-001 | TC-REL-001, TC-REL-002, TC-PROP-JOB-004 |
| FR-JOB-002 | SR-JOB-001 | Must | US-JOB-001 | TC-REL-001, TC-REL-002, TC-PROP-JOB-004 |
| FR-JOB-003 | SR-JOB-001 | Must | US-JOB-002 | TC-PROP-JOB-005 |
| FR-JOB-004 | SR-JOB-001 | Must | US-JOB-001 | TC-REL-001, TC-REL-002, TC-PROP-JOB-004 |
| FR-JOB-005 | SR-JOB-002 | Must | US-JOB-003 | TC-PROP-JOB-006 |
| FR-JOB-006 | SR-JOB-002 | Must | US-JOB-003 | TC-PROP-JOB-006 |
| FR-JOB-007 | SR-JOB-002 | Must | US-OBS-001 | TC-OBS-001, TC-OBS-002, TC-SEC-002 |
| FR-JOB-008 | SR-JOB-002 | Must | US-OBS-002 | TC-SEC-002, TC-PROP-OBS-003 |
| FR-JOB-009 | SR-JOB-001 | Should | US-JOB-005 | Deferred |
| FR-JOB-010 | SR-JOB-003 | Should | US-JOB-006 | Deferred |
| FR-JOB-011 | SR-JOB-001 | Must | US-JOB-004 | TC-JOB-001, TC-JOB-002, TC-JOB-003, TC-PROP-JOB-007 |
| FR-SCH-001 | SR-SCH-001 | Must | US-SCH-001 | TC-PROP-SCH-005 |
| FR-SCH-002 | SR-SCH-001 | Must | US-SCH-002 | TC-SCH-001, TC-SCH-004 |
| FR-SCH-003 | SR-SCH-001 | Must | US-SCH-003 | TC-SCH-002, TC-SCH-003, TC-PROP-SCH-006 |
| FR-SCH-004 | SR-SCH-001 | Must | US-SCH-003 | TC-SCH-002, TC-SCH-003, TC-PROP-SCH-006 |
| FR-SCH-005 | SR-SCH-001 | Must | US-SCH-002 | TC-SCH-001, TC-SCH-004 |
| FR-SCH-006 | SR-SCH-001 | Must | TE-SCH-001 | TC-SCH-001, TC-SCH-002, TC-SCH-004, TC-PROP-SCH-007 |
| FR-SCH-007 | SR-SCH-001 | Must | TE-SCH-001 | TC-SCH-001, TC-SCH-002, TC-SCH-004, TC-PROP-SCH-007 |
| FR-SCH-008 | SR-REL-002 | Must | TE-SCH-001 | TC-SCH-001, TC-SCH-002, TC-SCH-004, TC-PROP-SCH-007 |
| FR-SCH-009 | SR-REL-002 | Must | TE-SCH-001 | TC-SCH-001, TC-SCH-002, TC-SCH-004, TC-PROP-SCH-007 |
| FR-SCH-010 | SR-SCH-001 | Must | TE-SCH-002 | TC-SCH-003 |
| FR-SCH-011 | SR-SCH-001 | Must | TE-SCH-002 | TC-SCH-003 |
| FR-SCH-012 | SR-SCH-001 | Should | US-SCH-004 | Deferred |
| FR-SCH-013 | SR-SCH-001 | Should | US-SCH-004 | Deferred |
| FR-SCH-014 | SR-SCH-001 | Should | US-SCH-005 | Deferred |
| FR-SCH-015 | SR-SCH-002 | Could | US-SCH-006 | Deferred |
| FR-SCH-016 | SR-SCH-001 | Could | US-SCH-007 | Deferred |
| FR-EXE-001 | SR-EXE-001 | Must | TE-EXE-001 | TC-PROP-EXE-004 |
| FR-EXE-002 | SR-EXE-001 | Must | TE-EXE-001 | TC-PROP-EXE-004 |
| FR-EXE-003 | SR-EXE-001 | Must | US-JOB-002 | TC-PROP-JOB-005 |
| FR-EXE-004 | SR-JOB-002 | Must | TE-EXE-003 | TC-REL-003, TC-OBS-001, TC-PROP-EXE-006 |
| FR-EXE-005 | SR-JOB-002 | Must | TE-EXE-003 | TC-REL-003, TC-OBS-001, TC-PROP-EXE-006 |
| FR-EXE-006 | SR-EXE-001 | Must | TE-EXE-001 | TC-PROP-EXE-004 |
| FR-EXE-007 | SR-JOB-002 | Must | TE-EXE-002 | TC-EXE-001, TC-MSG-001, TC-REL-005, TC-PROP-EXE-005 |
| FR-EXE-008 | SR-JOB-002 | Must | TE-EXE-003 | TC-REL-003, TC-OBS-001, TC-PROP-EXE-006 |
| FR-EXE-009 | SR-REL-002 | Must | TE-EXE-004 | TC-EXE-003, TC-PROP-EXE-007 |
| FR-EXE-010 | SR-EXE-001 | Must | TE-EXE-001 | TC-PROP-EXE-004 |
| FR-MSG-001 | SR-WRK-001 | Must | TE-MSG-001 | TC-REL-001, TC-REL-009, TC-PROP-MSG-003 |
| FR-MSG-002 | SR-WRK-001 | Must | TE-MSG-001 | TC-REL-001, TC-REL-009, TC-PROP-MSG-003 |
| FR-MSG-003 | SR-REL-002 | Must | TE-REL-001 | TC-REL-001, TC-REL-002, TC-MSG-002 |
| FR-MSG-004 | SR-REL-002 | Must | TE-MSG-002 | TC-MSG-002, TC-REL-011, TC-PROP-MSG-004 |
| FR-MSG-005 | SR-REL-002 | Must | TE-MSG-003 | TC-MSG-001, TC-MSG-002, TC-PROP-MSG-005 |
| FR-MSG-006 | SR-REL-002 | Must | TE-MSG-002 | TC-MSG-002, TC-REL-011, TC-PROP-MSG-004 |
| FR-MSG-007 | SR-REL-002 | Must | TE-MSG-001 | TC-REL-001, TC-REL-009, TC-PROP-MSG-003 |
| FR-MSG-008 | SR-WRK-001 | Should | US-JOB-007 | Deferred |
| FR-REL-001 | SR-REL-001 | Must | TE-REL-006 | TC-REL-004, TC-REL-005, TC-REL-007, TC-PROP-REL-014 |
| FR-REL-002 | SR-REL-001 | Must | US-REL-001 | TC-REL-003, TC-REL-004, TC-REL-005 |
| FR-REL-003 | SR-REL-001 | Must | US-REL-001 | TC-REL-003, TC-REL-004, TC-REL-005 |
| FR-REL-004 | SR-REL-001 | Must | US-REL-001 | TC-REL-003, TC-REL-004, TC-REL-005 |
| FR-REL-005 | SR-REL-002 | Must | US-REL-001 | TC-REL-003, TC-REL-004, TC-REL-005 |
| FR-REL-006 | SR-REL-002 | Must | TE-REL-002 | TC-EXE-001 |
| FR-REL-007 | SR-REL-002 | Must | TE-REL-003 | TC-MSG-001, TC-MSG-002, TC-PROP-REL-012 |
| FR-REL-008 | SR-REL-002 | Must | TE-REL-003 | TC-MSG-001, TC-MSG-002, TC-PROP-REL-012 |
| FR-REL-009 | SR-REL-002 | Must | TE-REL-005 | TC-REL-006, TC-REL-007, TC-REL-009 |
| FR-REL-010 | SR-REL-001 | Must | TE-REL-006 | TC-REL-004, TC-REL-005, TC-REL-007, TC-PROP-REL-014 |
| FR-REL-011 | SR-JOB-003 | Should | US-REL-002 | Deferred |
| FR-REL-012 | SR-REL-003 | Should | US-REL-003 | Deferred |
| FR-REL-013 | SR-REL-003 | Should | US-REL-003 | Deferred |
| FR-REL-014 | SR-REL-003 | Should | US-REL-003 | Deferred |
| FR-WRK-001 | SR-WRK-001 | Must | US-WRK-001 | TC-REL-009, TC-PERF-006, TC-PROP-WRK-001 |
| FR-WRK-002 | SR-WRK-001 | Must | US-WRK-001 | TC-REL-009, TC-PERF-006, TC-PROP-WRK-001 |
| FR-WRK-003 | SR-REL-002 | Must | TE-WRK-001 | TC-PROP-WRK-002 |
| FR-WRK-004 | SR-WRK-002 | Should | US-WRK-002 | Deferred |
| FR-WRK-005 | SR-WRK-002 | Should | US-WRK-002 | Deferred |
| FR-WRK-006 | SR-WRK-002 | Should | US-WRK-002 | Deferred |
| FR-APP-001 | SR-APP-004 | Must | US-APP-001 | TC-PROP-APP-001 |
| FR-APP-002 | SR-APP-004 | Must | US-APP-001 | TC-PROP-APP-001 |
| FR-APP-003 | SR-SEC-002 | Must | US-SEC-002 | TC-SEC-001, TC-SEC-002, TC-SEC-003 |
| FR-APP-004 | SR-SEC-001 | Must | US-SEC-001 | TC-SEC-003, TC-PROP-SEC-004 |
| FR-APP-005 | SR-APP-004 | Should | US-APP-002 | Deferred |
| FR-APP-006 | SR-SEC-001 | Should | US-APP-002 | Deferred |
| FR-SEC-001 | SR-SEC-001 | Must | US-SEC-001 | TC-SEC-003, TC-PROP-SEC-004 |
| FR-SEC-002 | SR-SEC-001 | Must | US-SEC-001 | TC-SEC-003, TC-PROP-SEC-004 |
| FR-SEC-003 | SR-SEC-002 | Must | US-SEC-002 | TC-SEC-001, TC-SEC-002, TC-SEC-003 |
| FR-SEC-004 | SR-SEC-002 | Must | US-SEC-002 | TC-SEC-001, TC-SEC-002, TC-SEC-003 |
| FR-SEC-005 | SR-SEC-002 | Must | US-SEC-002 | TC-SEC-001, TC-SEC-002, TC-SEC-003 |
| FR-SEC-006 | SR-SEC-003 | Should | US-SEC-003 | Deferred |
| FR-SEC-007 | SR-SEC-003 | Should | US-SEC-003 | Deferred |
| FR-SEC-008 | SR-SEC-004 | Should | US-OBS-005 | Deferred |
| FR-OBS-001 | SR-OBS-001 | Must | TE-OBS-001 | TC-PROP-OBS-006 |
| FR-OBS-002 | SR-OBS-001 | Must | TE-OBS-001 | TC-PROP-OBS-006 |
| FR-OBS-003 | SR-OBS-001 | Must | US-OBS-004 | TC-PROP-OBS-005 |
| FR-OBS-004 | SR-OBS-001 | Must | US-OBS-003 | TC-PROP-OBS-004 |
| FR-OBS-005 | SR-OBS-001 | Must | US-OBS-003 | TC-PROP-OBS-004 |
| FR-OBS-006 | SR-OBS-002 | Should | TE-OBS-002 | Deferred |
| FR-OBS-007 | SR-JOB-002 | Could | US-OBS-006 | Deferred |
| FR-OBS-008 | SR-JOB-002 | Could | US-OBS-007 | Deferred |
| FR-HTTP-001 | SR-HTTP-001 | Could | US-HTTP-001 | Deferred |
| FR-HTTP-002 | SR-HTTP-001 | Could | US-HTTP-001 | Deferred |
| FR-HTTP-003 | SR-HTTP-001 | Could | US-HTTP-001 | Deferred |
| FR-HTTP-004 | SR-HTTP-001 | Could | US-HTTP-001 | Deferred |
| FR-HTTP-005 | SR-HTTP-001 | Could | US-HTTP-001 | Deferred |

## 5. Non-functional requirement traceability

| Requirement | Source | Priority | Primary backlog | Method | Planned verification candidates |
| --- | --- | --- | --- | --- | --- |
| NFR-JOB-001 | SR-JOB-001 | Must | TE-SYS-004 | Load test | TC-PERF-001, TC-PERF-002, TC-PERF-003, TC-PERF-004, TC-PERF-005, TC-PERF-006 |
| NFR-JOB-002 | SR-JOB-001 | Must | TE-SYS-004 | Load test | TC-PERF-001, TC-PERF-002, TC-PERF-003, TC-PERF-004, TC-PERF-005, TC-PERF-006 |
| NFR-JOB-003 | SR-JOB-002 | Must | TE-SYS-004 | Load test | TC-PERF-001, TC-PERF-002, TC-PERF-003, TC-PERF-004, TC-PERF-005, TC-PERF-006 |
| NFR-JOB-004 | SR-JOB-001 | Must | TE-SYS-004 | Load test | TC-PERF-001, TC-PERF-002, TC-PERF-003, TC-PERF-004, TC-PERF-005, TC-PERF-006 |
| NFR-EXE-001 | SR-WRK-001 | Must | TE-SYS-004 | Benchmark | TC-PERF-001, TC-PERF-002, TC-PERF-003, TC-PERF-004, TC-PERF-005, TC-PERF-006 |
| NFR-SCH-001 | SR-SCH-001 | Must | TE-SYS-004 | Benchmark | TC-PERF-001, TC-PERF-002, TC-PERF-003, TC-PERF-004, TC-PERF-005, TC-PERF-006 |
| NFR-SCH-002 | SR-SCH-001 | Must | TE-SYS-004 | Benchmark | TC-PERF-001, TC-PERF-002, TC-PERF-003, TC-PERF-004, TC-PERF-005, TC-PERF-006 |
| NFR-SYS-001 | SR-SYS-005 | Must | TE-SYS-004 | Load test | TC-PERF-001, TC-PERF-002, TC-PERF-003, TC-PERF-004, TC-PERF-005, TC-PERF-006 |
| NFR-WRK-001 | SR-WRK-001 | Must | US-WRK-001 | Integration | TC-REL-009, TC-PERF-006, TC-PROP-WRK-001 |
| NFR-WRK-002 | SR-WRK-001 | Must | TE-SYS-004 | Benchmark | TC-PERF-001, TC-PERF-002, TC-PERF-003, TC-PERF-004, TC-PERF-005, TC-PERF-006 |
| NFR-WRK-003 | SR-WRK-001 | Must | US-WRK-001 | Integration | TC-REL-009, TC-PERF-006, TC-PROP-WRK-001 |
| NFR-SYS-002 | SR-SYS-005 | Must | TE-SYS-004 | Load and reconciliation | TC-PERF-001, TC-PERF-002, TC-PERF-003, TC-PERF-004, TC-PERF-005, TC-PERF-006 |
| NFR-REL-001 | SR-REL-002 | Must | TE-SYS-003 | Fault injection | TC-SCH-004, TC-EXE-001, TC-EXE-002, TC-EXE-003, TC-REL-006, TC-REL-007, TC-REL-008, TC-REL-009, TC-REL-010, TC-REL-011 |
| NFR-REL-002 | SR-REL-002 | Must | TE-SYS-003 | Concurrency / recovery | TC-SCH-004, TC-EXE-001, TC-EXE-002, TC-EXE-003, TC-REL-006, TC-REL-007, TC-REL-008, TC-REL-009, TC-REL-010, TC-REL-011 |
| NFR-EXE-002 | SR-REL-002 | Must | TE-SYS-003 | Concurrency | TC-SCH-004, TC-EXE-001, TC-EXE-002, TC-EXE-003, TC-REL-006, TC-REL-007, TC-REL-008, TC-REL-009, TC-REL-010, TC-REL-011 |
| NFR-SCH-003 | SR-REL-002 | Must | TE-SYS-003 | Recovery | TC-SCH-004, TC-EXE-001, TC-EXE-002, TC-EXE-003, TC-REL-006, TC-REL-007, TC-REL-008, TC-REL-009, TC-REL-010, TC-REL-011 |
| NFR-MSG-001 | SR-REL-002 | Must | TE-MSG-001 | Integration / recovery | TC-REL-001, TC-REL-009, TC-PROP-MSG-003 |
| NFR-WRK-004 | SR-REL-002 | Must | TE-SYS-003 | Recovery | TC-SCH-004, TC-EXE-001, TC-EXE-002, TC-EXE-003, TC-REL-006, TC-REL-007, TC-REL-008, TC-REL-009, TC-REL-010, TC-REL-011 |
| NFR-JOB-005 | SR-REL-002 | Must | TE-REL-001 | Recovery | TC-REL-001, TC-REL-002, TC-MSG-002 |
| NFR-SYS-003 | SR-OBS-001 | Should | US-OBS-003 | Monitoring | Deferred |
| NFR-REL-003 | SR-REL-002 | Must | TE-REL-005 | Recovery | TC-REL-006, TC-REL-007, TC-REL-009 |
| NFR-SCH-004 | SR-REL-002 | Must | TE-SYS-003 | Recovery | TC-SCH-004, TC-EXE-001, TC-EXE-002, TC-EXE-003, TC-REL-006, TC-REL-007, TC-REL-008, TC-REL-009, TC-REL-010, TC-REL-011 |
| NFR-JOB-006 | SR-REL-002 | Must | TE-SYS-003 | Recovery | TC-SCH-004, TC-EXE-001, TC-EXE-002, TC-EXE-003, TC-REL-006, TC-REL-007, TC-REL-008, TC-REL-009, TC-REL-010, TC-REL-011 |
| NFR-MSG-002 | SR-REL-002 | Must | TE-MSG-002 | Recovery | TC-MSG-002, TC-REL-011, TC-PROP-MSG-004 |
| NFR-MSG-003 | SR-REL-002 | Must | TE-MSG-002 | Recovery | TC-MSG-002, TC-REL-011, TC-PROP-MSG-004 |
| NFR-SEC-001 | SR-SEC-002 | Must | TE-SYS-005 | Security integration | TC-SEC-001, TC-SEC-002, TC-SEC-003, TC-PROP-SEC-005 |
| NFR-SEC-002 | SR-SEC-001 | Must | US-SEC-001 | Security inspection | TC-SEC-003, TC-PROP-SEC-004 |
| NFR-SEC-003 | SR-SEC-001 | Must | TE-SYS-005 | Secret scan | TC-SEC-001, TC-SEC-002, TC-SEC-003, TC-PROP-SEC-005 |
| NFR-SEC-004 | SR-SEC-002 | Must | TE-OBS-001 | Security integration | TC-PROP-OBS-006 |
| NFR-SEC-005 | SR-SEC-001 | Must | US-SEC-001 | Deployment verification | TC-SEC-003, TC-PROP-SEC-004 |
| NFR-SEC-006 | SR-SEC-002 | Must | US-JOB-002 | Boundary test | TC-PROP-JOB-005 |
| NFR-OBS-001 | SR-OBS-001 | Must | TE-OBS-001 | Integration | TC-PROP-OBS-006 |
| NFR-OBS-002 | SR-OBS-001 | Must | US-OBS-003 | Integration | TC-PROP-OBS-004 |
| NFR-OBS-003 | SR-OBS-001 | Must | US-OBS-004 | Fault injection | TC-PROP-OBS-005 |
| NFR-OBS-004 | SR-OBS-002 | Should | TE-OBS-002 | Integration | Deferred |
| NFR-SYS-004 | SR-SYS-001 | Must | TE-SYS-001 | Architecture review | TC-PROP-SYS-001 |
| NFR-SYS-005 | SR-SYS-003 | Must | TE-OPS-003 | Review | TC-PROP-OPS-003 |
| NFR-SYS-006 | SR-SYS-001 | Must | TE-SYS-001 | Build | TC-PROP-SYS-001 |
| NFR-SYS-007 | SR-SYS-002 | Must | TE-SYS-002 | Coverage report | TC-QUAL-001, TC-PROP-QUAL-002 |
| NFR-SYS-008 | SR-SYS-002 | Must | TE-SYS-002 | CI report | TC-QUAL-001, TC-PROP-QUAL-002 |
| NFR-SCH-005 | SR-SYS-002 | Must | TE-SYS-002 | Unit test | TC-QUAL-001, TC-PROP-QUAL-002 |
| NFR-OPS-001 | SR-OPS-002 | Must | TE-OPS-002 | CI run | TC-PROP-OPS-002 |
| NFR-EXE-003 | SR-EXE-001 | Must | TE-EXE-001 | Architecture / integration | TC-PROP-EXE-004 |
| NFR-EXE-004 | SR-EXE-001 | Must | TE-SYS-001 | Architecture review | TC-PROP-SYS-001 |
| NFR-OPS-002 | SR-OPS-001 | Must | TE-OPS-001 | Setup test | TC-PROP-OPS-001 |
| NFR-OPS-003 | SR-OPS-001 | Must | TE-OPS-001 | Configuration review | TC-PROP-OPS-001 |
| NFR-OPS-004 | SR-OPS-003 | Must | TE-OPS-001 | Setup test | TC-PROP-OPS-001 |

## 6. Business rule traceability

| Rule | Primary backlog | Planned verification candidates |
| --- | --- | --- |
| BR-JOB-001 | US-SEC-002 | TC-SEC-001, TC-SEC-002, TC-SEC-003 |
| BR-JOB-002 | TE-EXE-001 | TC-PROP-EXE-004 |
| BR-JOB-003 | US-JOB-002 | TC-PROP-JOB-005 |
| BR-JOB-004 | TE-REL-001 | TC-REL-001, TC-REL-002, TC-MSG-002 |
| BR-JOB-005 | TE-EXE-003 | TC-REL-003, TC-OBS-001, TC-PROP-EXE-006 |
| BR-JOB-006 | US-JOB-004 | TC-JOB-001, TC-JOB-002, TC-JOB-003, TC-PROP-JOB-007 |
| BR-JOB-007 | US-JOB-004 | TC-JOB-001, TC-JOB-002, TC-JOB-003, TC-PROP-JOB-007 |
| BR-JOB-008 | TE-EXE-003 | TC-REL-003, TC-OBS-001, TC-PROP-EXE-006 |
| BR-SCH-001 | US-SCH-001 | TC-PROP-SCH-005 |
| BR-SCH-002 | US-SCH-002 | TC-SCH-001, TC-SCH-004 |
| BR-SCH-003 | US-SCH-003 | TC-SCH-002, TC-SCH-003, TC-PROP-SCH-006 |
| BR-SCH-004 | US-SCH-003 | TC-SCH-002, TC-SCH-003, TC-PROP-SCH-006 |
| BR-SCH-005 | TE-SCH-001 | TC-SCH-001, TC-SCH-002, TC-SCH-004, TC-PROP-SCH-007 |
| BR-SCH-006 | TE-SCH-002 | TC-SCH-003 |
| BR-SCH-007 | TE-SCH-002 | TC-SCH-003 |
| BR-SCH-008 | TE-SCH-002 | TC-SCH-003 |
| BR-SCH-009 | TE-SCH-002 | TC-SCH-003 |
| BR-SCH-010 | TE-SCH-002 | TC-SCH-003 |
| BR-SCH-011 | TE-SCH-001 | TC-SCH-001, TC-SCH-002, TC-SCH-004, TC-PROP-SCH-007 |
| BR-EXE-001 | TE-EXE-003 | TC-REL-003, TC-OBS-001, TC-PROP-EXE-006 |
| BR-EXE-002 | TE-EXE-003 | TC-REL-003, TC-OBS-001, TC-PROP-EXE-006 |
| BR-EXE-003 | TE-EXE-003 | TC-REL-003, TC-OBS-001, TC-PROP-EXE-006 |
| BR-EXE-004 | TE-EXE-002 | TC-EXE-001, TC-MSG-001, TC-REL-005, TC-PROP-EXE-005 |
| BR-EXE-005 | TE-EXE-002 | TC-EXE-001, TC-MSG-001, TC-REL-005, TC-PROP-EXE-005 |
| BR-EXE-006 | TE-REL-002 | TC-EXE-001 |
| BR-EXE-007 | TE-REL-004 | TC-EXE-002, TC-PROP-REL-013 |
| BR-EXE-008 | TE-EXE-004 | TC-EXE-003, TC-PROP-EXE-007 |
| BR-EXE-009 | TE-EXE-004 | TC-EXE-003, TC-PROP-EXE-007 |
| BR-EXE-010 | TE-REL-006 | TC-REL-004, TC-REL-005, TC-REL-007, TC-PROP-REL-014 |
| BR-EXE-011 | TE-EXE-003 | TC-REL-003, TC-OBS-001, TC-PROP-EXE-006 |
| BR-REL-001 | US-REL-001 | TC-REL-003, TC-REL-004, TC-REL-005 |
| BR-REL-002 | US-REL-001 | TC-REL-003, TC-REL-004, TC-REL-005 |
| BR-REL-003 | TE-REL-006 | TC-REL-004, TC-REL-005, TC-REL-007, TC-PROP-REL-014 |
| BR-REL-004 | US-REL-001 | TC-REL-003, TC-REL-004, TC-REL-005 |
| BR-REL-005 | US-REL-001 | TC-REL-003, TC-REL-004, TC-REL-005 |
| BR-REL-006 | TE-REL-003 | TC-MSG-001, TC-MSG-002, TC-PROP-REL-012 |
| BR-REL-007 | TE-REL-005 | TC-REL-006, TC-REL-007, TC-REL-009 |
| BR-REL-008 | TE-REL-005 | TC-REL-006, TC-REL-007, TC-REL-009 |
| BR-REL-009 | TE-REL-006 | TC-REL-004, TC-REL-005, TC-REL-007, TC-PROP-REL-014 |
| BR-MSG-001 | TE-REL-001 | TC-REL-001, TC-REL-002, TC-MSG-002 |
| BR-MSG-002 | TE-MSG-002 | TC-MSG-002, TC-REL-011, TC-PROP-MSG-004 |
| BR-MSG-003 | TE-MSG-003 | TC-MSG-001, TC-MSG-002, TC-PROP-MSG-005 |
| BR-MSG-004 | TE-REL-003 | TC-MSG-001, TC-MSG-002, TC-PROP-REL-012 |
| BR-MSG-005 | TE-MSG-002 | TC-MSG-002, TC-REL-011, TC-PROP-MSG-004 |
| BR-WRK-001 | US-WRK-001 | TC-REL-009, TC-PERF-006, TC-PROP-WRK-001 |
| BR-WRK-002 | TE-REL-004 | TC-EXE-002, TC-PROP-REL-013 |
| BR-WRK-003 | TE-REL-005 | TC-REL-006, TC-REL-007, TC-REL-009 |
| BR-WRK-004 | TE-REL-004 | TC-EXE-002, TC-PROP-REL-013 |
| BR-WRK-005 | TE-WRK-001 | TC-PROP-WRK-002 |
| BR-SEC-001 | US-SEC-001 | TC-SEC-003, TC-PROP-SEC-004 |
| BR-SEC-002 | US-SEC-002 | TC-SEC-001, TC-SEC-002, TC-SEC-003 |
| BR-SEC-003 | US-SEC-002 | TC-SEC-001, TC-SEC-002, TC-SEC-003 |
| BR-SEC-004 | US-SEC-002 | TC-SEC-001, TC-SEC-002, TC-SEC-003 |
| BR-SEC-005 | US-SEC-002 | TC-SEC-001, TC-SEC-002, TC-SEC-003 |
| BR-SEC-006 | TE-OBS-001 | TC-PROP-OBS-006 |
| BR-APP-001 | US-SEC-001 | TC-SEC-003, TC-PROP-SEC-004 |

## 7. Backlog reverse traceability

| Backlog | Stakeholder source(s) | FR/NFR/rules | Use cases / internal scenarios | Planned verification candidates |
| --- | --- | --- | --- | --- |
| TE-SYS-001 | SR-EXE-001, SR-SYS-001 | NFR-SYS-004, NFR-SYS-006, NFR-EXE-004 | — | TC-PROP-SYS-001 |
| TE-OPS-001 | SR-OPS-001, SR-OPS-003 | NFR-OPS-002, NFR-OPS-003, NFR-OPS-004 | — | TC-PROP-OPS-001 |
| US-APP-001 | SR-APP-004 | FR-APP-001, FR-APP-002 | UC-01 | TC-PROP-APP-001 |
| US-SEC-001 | SR-SEC-001 | FR-APP-004, FR-SEC-001, FR-SEC-002, NFR-SEC-002, NFR-SEC-005, BR-SEC-001, BR-APP-001 | — | TC-SEC-003, TC-PROP-SEC-004 |
| US-SEC-002 | SR-SEC-002 | FR-APP-003, FR-SEC-003, FR-SEC-004, FR-SEC-005, BR-JOB-001, BR-SEC-002, BR-SEC-003, BR-SEC-004, BR-SEC-005 | — | TC-SEC-001, TC-SEC-002, TC-SEC-003 |
| US-JOB-001 | SR-APP-001, SR-JOB-001, SR-SYS-004 | FR-JOB-001, FR-JOB-002, FR-JOB-004 | — | TC-REL-001, TC-REL-002, TC-PROP-JOB-004 |
| US-JOB-002 | SR-EXE-001, SR-JOB-001, SR-SEC-002 | FR-JOB-003, FR-EXE-003, NFR-SEC-006, BR-JOB-003 | — | TC-PROP-JOB-005 |
| US-JOB-003 | SR-JOB-002 | FR-JOB-005, FR-JOB-006 | UC-10 | TC-PROP-JOB-006 |
| US-JOB-004 | SR-JOB-001, SR-REL-002, SR-SEC-002 | FR-JOB-011, BR-JOB-006, BR-JOB-007 | UC-21 | TC-JOB-001, TC-JOB-002, TC-JOB-003, TC-PROP-JOB-007 |
| US-SCH-001 | SR-SCH-001 | FR-SCH-001, BR-SCH-001 | UC-02 | TC-PROP-SCH-005 |
| US-SCH-002 | SR-SCH-001 | FR-SCH-002, FR-SCH-005, BR-SCH-002 | UC-03 | TC-SCH-001, TC-SCH-004 |
| US-SCH-003 | SR-SCH-001 | FR-SCH-003, FR-SCH-004, BR-SCH-003, BR-SCH-004 | UC-04 | TC-SCH-002, TC-SCH-003, TC-PROP-SCH-006 |
| TE-SCH-001 | SR-REL-002, SR-SCH-001 | FR-SCH-006, FR-SCH-007, FR-SCH-008, FR-SCH-009, BR-SCH-005, BR-SCH-011 | IS-01, IS-02 | TC-SCH-001, TC-SCH-002, TC-SCH-004, TC-PROP-SCH-007 |
| TE-SCH-002 | SR-SCH-001 | FR-SCH-010, FR-SCH-011, BR-SCH-006, BR-SCH-007, BR-SCH-008, BR-SCH-009, BR-SCH-010 | IS-08 | TC-SCH-003 |
| TE-EXE-001 | SR-EXE-001 | FR-EXE-001, FR-EXE-002, FR-EXE-006, FR-EXE-010, NFR-EXE-003, BR-JOB-002 | — | TC-PROP-EXE-004 |
| TE-EXE-002 | SR-JOB-002 | FR-EXE-007, BR-EXE-004, BR-EXE-005 | — | TC-EXE-001, TC-MSG-001, TC-REL-005, TC-PROP-EXE-005 |
| TE-EXE-003 | SR-JOB-002 | FR-EXE-004, FR-EXE-005, FR-EXE-008, BR-JOB-005, BR-JOB-008, BR-EXE-001, BR-EXE-002, BR-EXE-003, BR-EXE-011 | — | TC-REL-003, TC-OBS-001, TC-PROP-EXE-006 |
| TE-EXE-004 | SR-REL-002 | FR-EXE-009, BR-EXE-008, BR-EXE-009 | IS-09 | TC-EXE-003, TC-PROP-EXE-007 |
| TE-MSG-001 | SR-REL-002, SR-WRK-001 | FR-MSG-001, FR-MSG-002, FR-MSG-007, NFR-MSG-001 | — | TC-REL-001, TC-REL-009, TC-PROP-MSG-003 |
| TE-MSG-002 | SR-REL-002 | FR-MSG-004, FR-MSG-006, NFR-MSG-002, NFR-MSG-003, BR-MSG-002, BR-MSG-005 | IS-03 | TC-MSG-002, TC-REL-011, TC-PROP-MSG-004 |
| TE-MSG-003 | SR-REL-002 | FR-MSG-005, BR-MSG-003 | — | TC-MSG-001, TC-MSG-002, TC-PROP-MSG-005 |
| US-REL-001 | SR-REL-001, SR-REL-002 | FR-REL-002, FR-REL-003, FR-REL-004, FR-REL-005, BR-REL-001, BR-REL-002, BR-REL-004, BR-REL-005 | IS-05 | TC-REL-003, TC-REL-004, TC-REL-005 |
| TE-REL-001 | SR-REL-002 | FR-MSG-003, NFR-JOB-005, BR-JOB-004, BR-MSG-001 | — | TC-REL-001, TC-REL-002, TC-MSG-002 |
| TE-REL-002 | SR-REL-002 | FR-REL-006, BR-EXE-006 | IS-04 | TC-EXE-001 |
| TE-REL-003 | SR-REL-002 | FR-REL-007, FR-REL-008, BR-REL-006, BR-MSG-004 | IS-07 | TC-MSG-001, TC-MSG-002, TC-PROP-REL-012 |
| TE-REL-004 | SR-REL-002 | BR-EXE-007, BR-WRK-002, BR-WRK-004 | — | TC-EXE-002, TC-PROP-REL-013 |
| TE-REL-005 | SR-REL-002 | FR-REL-009, NFR-REL-003, BR-REL-007, BR-REL-008, BR-WRK-003 | IS-06 | TC-REL-006, TC-REL-007, TC-REL-009 |
| TE-REL-006 | SR-REL-001 | FR-REL-001, FR-REL-010, BR-EXE-010, BR-REL-003, BR-REL-009 | — | TC-REL-004, TC-REL-005, TC-REL-007, TC-PROP-REL-014 |
| US-WRK-001 | SR-WRK-001 | FR-WRK-001, FR-WRK-002, NFR-WRK-001, NFR-WRK-003, BR-WRK-001 | — | TC-REL-009, TC-PERF-006, TC-PROP-WRK-001 |
| TE-WRK-001 | SR-REL-002 | FR-WRK-003, BR-WRK-005 | IS-10 | TC-PROP-WRK-002 |
| US-OBS-001 | SR-JOB-002 | FR-JOB-007 | UC-11 | TC-OBS-001, TC-OBS-002, TC-SEC-002 |
| US-OBS-002 | SR-JOB-002 | FR-JOB-008 | UC-22 | TC-SEC-002, TC-PROP-OBS-003 |
| US-OBS-003 | SR-OBS-001 | FR-OBS-004, FR-OBS-005, NFR-SYS-003, NFR-OBS-002 | UC-16 | TC-PROP-OBS-004 |
| US-OBS-004 | SR-OBS-001 | FR-OBS-003, NFR-OBS-003 | UC-23 | TC-PROP-OBS-005 |
| TE-OBS-001 | SR-OBS-001, SR-SEC-002 | FR-OBS-001, FR-OBS-002, NFR-SEC-004, NFR-OBS-001, BR-SEC-006 | — | TC-PROP-OBS-006 |
| TE-SYS-002 | SR-SYS-002 | NFR-SYS-007, NFR-SYS-008, NFR-SCH-005 | — | TC-QUAL-001, TC-PROP-QUAL-002 |
| TE-SYS-003 | SR-REL-002, SR-SYS-002 | NFR-REL-001, NFR-REL-002, NFR-EXE-002, NFR-SCH-003, NFR-WRK-004, NFR-SCH-004, NFR-JOB-006 | — | TC-SCH-004, TC-EXE-001, TC-EXE-002, TC-EXE-003, TC-REL-006, TC-REL-007, TC-REL-008, TC-REL-009, TC-REL-010, TC-REL-011 |
| TE-SYS-004 | SR-JOB-001, SR-JOB-002, SR-SCH-001, SR-SYS-005, SR-WRK-001 | NFR-JOB-001, NFR-JOB-002, NFR-JOB-003, NFR-JOB-004, NFR-EXE-001, NFR-SCH-001, NFR-SCH-002, NFR-SYS-001, NFR-WRK-002, NFR-SYS-002 | — | TC-PERF-001, TC-PERF-002, TC-PERF-003, TC-PERF-004, TC-PERF-005, TC-PERF-006 |
| TE-SYS-005 | SR-SEC-001, SR-SEC-002, SR-SYS-002 | NFR-SEC-001, NFR-SEC-003 | — | TC-SEC-001, TC-SEC-002, TC-SEC-003, TC-PROP-SEC-005 |
| TE-OPS-002 | SR-OPS-002 | NFR-OPS-001 | — | TC-PROP-OPS-002 |
| TE-OPS-003 | SR-APP-002, SR-SYS-003 | NFR-SYS-005 | — | TC-PROP-OPS-003 |
| TE-OPS-004 | SR-SYS-003, SR-SYS-004, SR-SYS-005 | — | — | TC-PROP-OPS-004 |
| US-JOB-005 | SR-JOB-001 | FR-JOB-009 | UC-06 | Deferred |
| US-JOB-006 | SR-JOB-003 | FR-JOB-010 | UC-07 | Deferred |
| US-SCH-004 | SR-SCH-001 | FR-SCH-012, FR-SCH-013 | UC-08, UC-09 | Deferred |
| US-SCH-005 | SR-SCH-001 | FR-SCH-014 | — | Deferred |
| US-REL-002 | SR-JOB-003 | FR-REL-011 | UC-12 | Deferred |
| US-REL-003 | SR-REL-003 | FR-REL-012, FR-REL-013, FR-REL-014 | UC-13, UC-14 | Deferred |
| US-WRK-002 | SR-WRK-002 | FR-WRK-004, FR-WRK-005, FR-WRK-006 | UC-15 | Deferred |
| US-SEC-003 | SR-SEC-003 | FR-SEC-006, FR-SEC-007 | UC-19 | Deferred |
| US-APP-002 | SR-APP-004, SR-SEC-001 | FR-APP-005, FR-APP-006 | UC-18 | Deferred |
| US-OBS-005 | SR-SEC-004 | FR-SEC-008 | UC-20 | Deferred |
| TE-OBS-002 | SR-OBS-002 | FR-OBS-006, NFR-OBS-004 | — | Deferred |
| US-JOB-007 | SR-WRK-001 | FR-MSG-008 | — | Deferred |
| US-SCH-006 | SR-SCH-002 | FR-SCH-015 | UC-05 | Deferred |
| US-HTTP-001 | SR-HTTP-001 | FR-HTTP-001, FR-HTTP-002, FR-HTTP-003, FR-HTTP-004, FR-HTTP-005 | UC-17 | Deferred |
| US-OBS-006 | SR-JOB-002 | FR-OBS-007 | — | Deferred |
| US-OBS-007 | SR-JOB-002 | FR-OBS-008 | — | Deferred |
| US-SCH-007 | SR-SCH-001 | FR-SCH-016 | — | Deferred |
| TE-OPS-005 | SR-APP-003 | — | — | Deferred |
| TE-OBS-003 | SR-OBS-001, SR-SYS-005 | — | — | Deferred |


### 7.1 Detailed end-to-end examples

| Field | Delayed job | Transactional Outbox | Submission idempotency |
| --- | --- | --- | --- |
| Business | BR-SYS-001, BR-SYS-003 | BR-SYS-003 | BR-SYS-001, BR-SYS-003, BR-SYS-006 |
| Stakeholder | SR-SCH-001, SR-REL-002 | SR-REL-002 | SR-JOB-001, SR-SEC-002, SR-REL-002 |
| Functional | FR-SCH-002, FR-SCH-005, FR-SCH-009 | FR-MSG-003, FR-MSG-006, FR-JOB-004 | FR-JOB-011, FR-JOB-001, FR-JOB-004 |
| Business rules | BR-SCH-002, BR-SCH-011 | BR-JOB-004, BR-MSG-001, BR-MSG-005 | BR-JOB-006, BR-JOB-007 |
| Use case / scenario | UC-03, IS-01 | UC-02, IS-03 | UC-21 |
| Work item | US-SCH-002, TE-SCH-001 | TE-REL-001, TE-MSG-002 | US-JOB-004 |
| Priority / release | Must / v1.0.0 | Must / v1.0.0 | Must / v1.0.0 |
| Planned verification | TC-SCH-001, TC-SCH-004 | TC-REL-001, TC-REL-002, TC-MSG-002 | TC-JOB-001–003, TC-PROP-JOB-007 |
| Implementation | Not Started | Not Started | Not Started |
| Verification | Not Verified | Not Verified | Not Verified |

### 7.2 FR-JOB-011 criterion-level planned mapping

| Acceptance criterion (SRS FR-JOB-011) | Candidate verification |
| --- | --- |
| AC-01 Equivalent scoped replay | TC-JOB-001 |
| AC-02 Conflicting request rejected | TC-JOB-002 |
| AC-03 Independent application scopes | TC-JOB-003 |
| AC-04 Concurrent equivalent/conflicting requests | TC-PROP-JOB-007 |
| AC-05 Restart within retention | TC-PROP-JOB-007 |

All tests remain Not Run; proposed identifiers are candidate tests, not accepted detailed verification designs. Finalize criterion-level mappings during refinement.

## 8. Initial verification catalogue

Initial catalogue contains **35 scenarios**, with status Not Run. These are planned scenarios, not executable test artifacts. Additional candidate tests below improve design coverage and need review.

| Test ID | Verification objective | Status |
| --- | --- | --- |
| TC-JOB-001 | Replay an equivalent submission; return original reference and create no extra job. | Not Run |
| TC-JOB-002 | Reuse scoped key with different request; reject with 409 and no extra job. | Not Run |
| TC-JOB-003 | Reuse key across independent applications; accept independently. | Not Run |
| TC-SCH-001 | Verify delayed work cannot start before due time. | Not Run |
| TC-SCH-002 | Concurrent recurring materialization creates at most one occurrence execution. | Not Run |
| TC-SCH-003 | Verify lateness at/beyond 60 s, coalesced recovery evaluated before normal due occurrence, Skip for prior active or unsafe unresolved execution, persisted skip reason and cursor continuity. At 12:30 restart, coalesce 12:05–12:25; evaluate 12:30 separately, skip if recovery active, retain 12:35. Repeat/concurrent recovery shall not duplicate the recovery event. | Not Run |
| TC-SCH-004 | Restart with persisted delayed and recurring schedules; recover due work without loss. | Not Run |
| TC-EXE-001 | Race two workers for one eligible execution; one valid claim and attempt. | Not Run |
| TC-EXE-002 | Reject the previous owner's stale outcome and renewal after ownership changes. | Not Run |
| TC-EXE-003 | Signal timeout; a handler ignoring cancellation must not cause an unsafe overlapping retry. | Not Run |
| TC-MSG-001 | Redeliver a completed execution; no extra attempt or handler invocation; safe ACK. | Not Run |
| TC-MSG-002 | Terminate publisher after broker acceptance but before local completion; republish safely. | Not Run |
| TC-REL-001 | Accept while broker is unavailable, persist execution and outbox, then dispatch after restoration. | Not Run |
| TC-REL-002 | Inject transaction failure and verify job/execution/intent roll back atomically. | Not Run |
| TC-REL-003 | Transient failure is retried on schedule; same execution, increasing attempts. | Not Run |
| TC-REL-004 | Permanent failure produces terminal failure without automatic retry. | Not Run |
| TC-REL-005 | Reach attempt limit; verify terminal failure and no additional retry. | Not Run |
| TC-REL-006 | Crash worker; recover an eligible safely recoverable execution. | Not Run |
| TC-REL-007 | Induce uncertain outcome or termination, including expired lease; persist containment and diagnostics across restart, expose only authorized sanitized history, reject unsafe retry and overlapping execution until safety is established. | Not Run |
| TC-REL-008 | Reconcile accepted job IDs after defined process and broker interruptions; no loss. | Not Run |
| TC-REL-009 | Kill one of multiple workers; other workers continue and eligible work recovers. | Not Run |
| TC-REL-010 | Restart API and scheduler with healthy dependencies; measure readiness and resumption. | Not Run |
| TC-REL-011 | Restore broker or restart outbox publisher; measure dispatch resumption. | Not Run |
| TC-SEC-001 | Read own application's protected resources and allowed handlers. | Not Run |
| TC-SEC-002 | Attempt two-way cross-application access to job, execution, attempt and handler resources; no leakage. | Not Run |
| TC-SEC-003 | Reject missing, invalid and inactive credentials. | Not Run |
| TC-OBS-001 | Query own execution history with valid/default pagination; reject invalid parameters. | Not Run |
| TC-OBS-002 | Return empty history only for an accessible existing job with no matching executions. | Not Run |
| TC-PERF-001 | Measure job submission p95 and p99 latency and unexpected error rate. | Not Run |
| TC-PERF-002 | Measure status API p95 latency. | Not Run |
| TC-PERF-003 | Measure sustained accepted submission throughput. | Not Run |
| TC-PERF-004 | Measure lightweight execution throughput and reconcile the 10,000-job workload. | Not Run |
| TC-PERF-005 | Measure scheduling lateness p95 and p99. | Not Run |
| TC-PERF-006 | Compare one and three workers on identical parallel workloads. | Not Run |
| TC-QUAL-001 | Measure core domain line coverage. | Not Run |

### 8.1 Proposed additional verification scenarios

| Proposed ID | Work item | Verification objective | Status |
| --- | --- | --- | --- |
| TC-PROP-SYS-001 | TE-SYS-001 | Review dependency direction and extension boundaries; build solution with configured diagnostics. | Proposed / Not Run |
| TC-PROP-OPS-001 | TE-OPS-001 | Rebuild on clean supported machine; check external configuration and absence of paid dependencies. | Proposed / Not Run |
| TC-PROP-APP-001 | US-APP-001 | Provision two applications through trusted mechanism; verify unique IDs and deny untrusted registration. | Proposed / Not Run |
| TC-PROP-SEC-004 | US-SEC-001 | Inspect credential storage, provisioning and TLS; verify credentials are not recoverable plaintext. | Proposed / Not Run |
| TC-PROP-SEC-005 | TE-SYS-005 | Scan repo and fixtures for active secrets; check protected-resource authorization and negative cases. | Proposed / Not Run |
| TC-PROP-JOB-004 | US-JOB-001 | Submit valid job; assert 202 with durable ID and required records; invalid persistence cannot return acceptance. | Proposed / Not Run |
| TC-PROP-JOB-005 | US-JOB-002 | Exercise malformed, oversized, unknown and forbidden handler payloads; assert rejection and no records. | Proposed / Not Run |
| TC-PROP-JOB-006 | US-JOB-003 | Retrieve authorized status and definition; check timestamps and nonexistent/foreign ID behavior. | Proposed / Not Run |
| TC-PROP-JOB-007 | US-JOB-004 | Race equivalent and conflicting scoped-key requests; assert one job and stable reference or 409; restart after commit and replay within retention; test documented retention boundary. | Proposed / Not Run |
| TC-PROP-SCH-005 | US-SCH-001 | Verify immediate eligibility after commit and processing when capacity is available. | Proposed / Not Run |
| TC-PROP-SCH-006 | US-SCH-003 | Validate valid/invalid cron and UTC next occurrence, including no calculable future occurrence. | Proposed / Not Run |
| TC-PROP-SCH-007 | TE-SCH-001 | Advance controlled clock to due boundary; ensure persisted cursor, no early work or duplicate materialization. | Proposed / Not Run |
| TC-PROP-EXE-004 | TE-EXE-001 | Resolve registered handlers; reject unknown and unauthorized; add handler without core modification. | Proposed / Not Run |
| TC-PROP-EXE-005 | TE-EXE-002 | Exercise all permitted and prohibited state transitions including terminal protection. | Proposed / Not Run |
| TC-PROP-EXE-006 | TE-EXE-003 | Verify relationships, snapshots, unique attempt numbers, UTC timestamps and historical retention. | Proposed / Not Run |
| TC-PROP-EXE-007 | TE-EXE-004 | Confirm cooperative handler cancellation and durable outcome; verify grace behavior. | Proposed / Not Run |
| TC-PROP-MSG-003 | TE-MSG-001 | Inspect durable queue/message settings and restart broker with retained storage; verify multi-worker delivery. | Proposed / Not Run |
| TC-PROP-MSG-004 | TE-MSG-002 | Simulate nack/unroutable message and retry; do not mark publication complete until confirmed and routed. | Proposed / Not Run |
| TC-PROP-MSG-005 | TE-MSG-003 | Crash before durable outcome and after commit before ACK; validate safe redelivery and dispositions. | Proposed / Not Run |
| TC-PROP-REL-012 | TE-REL-003 | Use stable operation identity in local idempotent demo; confirm no extra side effect after duplicate/retry. | Proposed / Not Run |
| TC-PROP-REL-013 | TE-REL-004 | Verify lease renewal, expiry and fencing including concurrent renewal and stale write. | Proposed / Not Run |
| TC-PROP-REL-014 | TE-REL-006 | Assert recorded classified and unresolved outcomes with sanitized diagnostics; avoid false success. | Proposed / Not Run |
| TC-PROP-WRK-001 | US-WRK-001 | Start three workers without API redeploy; assert configured concurrency bound and concurrent progress. | Proposed / Not Run |
| TC-PROP-WRK-002 | TE-WRK-001 | Signal shutdown during execution; verify no new claims and safe settle/recovery. | Proposed / Not Run |
| TC-PROP-OBS-003 | US-OBS-002 | Verify owned attempt records, numbering, sanitization and foreign-ID rejection. | Proposed / Not Run |
| TC-PROP-OBS-004 | US-OBS-003 | Generate known workload; compare metric counters/durations and label cardinality; verify trusted access. | Proposed / Not Run |
| TC-PROP-OBS-005 | US-OBS-004 | Fail dependencies independently; verify liveness, readiness, degradation semantics. | Proposed / Not Run |
| TC-PROP-OBS-006 | TE-OBS-001 | Inspect structured correlated logs; inject sensitive values and assert redaction. | Proposed / Not Run |
| TC-PROP-QUAL-002 | TE-SYS-002 | Run unit and integration suite with controllable time and check mandatory test outcomes. | Proposed / Not Run |
| TC-PROP-OPS-002 | TE-OPS-002 | Run CI from clean checkout; required build/tests fail the pipeline on failure. | Proposed / Not Run |
| TC-PROP-OPS-003 | TE-OPS-003 | Review OpenAPI, README, ADRs, ERD and migration instructions against current behavior. | Proposed / Not Run |
| TC-PROP-OPS-004 | TE-OPS-004 | Review all mandatory charter acceptance criteria, evidence and benchmark report; block release on failures. | Proposed / Not Run |


When promoting proposals, finalize stable TC IDs by module, test levels, preconditions, data, steps, expected outcomes, environment, automation path and evidence link. Do not count proposal links as approved verification designs.

## 9. Charter acceptance criteria traceability

| Charter criterion | Backlog | Verification candidates | Evidence |
| --- | --- | --- | --- |
| AC-01 | US-APP-001, US-SEC-001, US-JOB-001 | TC-PROP-APP-001, TC-PROP-JOB-004, TC-SEC-003 | Pending |
| AC-02 | US-SCH-001, TE-EXE-001 | TC-PROP-SCH-005, TC-PROP-EXE-004 | Pending |
| AC-03 | US-SCH-002 | TC-SCH-001 | Pending |
| AC-04 | US-SCH-003, TE-SCH-001, TE-SCH-002 | TC-SCH-002, TC-SCH-003, TC-PROP-SCH-006 | Pending |
| AC-05 | US-WRK-001 | TC-PROP-WRK-001, TC-PERF-006 | Pending |
| AC-06 | US-REL-001 | TC-REL-003 | Pending |
| AC-07 | US-REL-001, TE-REL-006 | TC-REL-005 | Pending |
| AC-08 | TE-REL-005, TE-REL-004, TE-SYS-003 | TC-REL-006, TC-REL-009, TC-EXE-002 | Pending |
| AC-09 | TE-REL-001, TE-MSG-002 | TC-REL-001, TC-REL-008, TC-REL-011 | Pending |
| AC-10 | TE-REL-003 | TC-MSG-001, TC-PROP-REL-012 | Pending |
| AC-11 | US-SEC-002, TE-SYS-005 | TC-SEC-002 | Pending |
| AC-12 | US-OBS-001, US-OBS-002, TE-EXE-003 | TC-OBS-001, TC-PROP-OBS-003 | Pending |
| AC-13 | TE-SCH-001 | TC-SCH-004 | Pending |
| AC-14 | US-JOB-002, US-SCH-003 | TC-PROP-JOB-005, TC-PROP-SCH-006 | Pending |
| AC-15 | US-OBS-003, US-OBS-004, TE-OBS-001 | TC-PROP-OBS-004, TC-PROP-OBS-005, TC-PROP-OBS-006 | Pending |
| AC-16 | TE-OPS-002, TE-SYS-002 | TC-PROP-OPS-002, TC-PROP-QUAL-002 | Pending |
| AC-17 | TE-OPS-001, TE-OPS-003 | TC-PROP-OPS-001, TC-PROP-OPS-003 | Pending |
| AC-18 | TE-SYS-004, TE-OPS-004 | TC-PERF-004, TC-PERF-006, TC-PROP-OPS-004 | Pending |


## 10. Coverage and gap analysis

Denominator is the enumerated Must functional and non-functional requirements only (109 = 64 FR + 45 NFR). Rules and business/stakeholder records are separately counted; no double-counting. Coverage of a link does not mean full verification-design coverage or completion.

| Measure | Numerator / denominator | Result |
| --- | --- | --- |
| Business objectives linked to stakeholder requirements | 7 / 7 | 100% |
| Stakeholder requirements linked to backlog (all releases) | 30 / 30 | 100% baseline structural linkage |
| Must FR/NFR linked to backlog | 109 / 109 | 100% baseline structural linkage |
| Must FR/NFR with original test candidate at primary-item level | 78 / 109 | 71.6% candidate linkage, not full criterion coverage |
| Must FR/NFR with original or proposed test candidate | 109 / 109 | 100.0% candidate linkage |
| Confirmed complete verification design coverage | Not established | Review each acceptance criterion |
| Implemented coverage | 0 / 109 | 0% |
| Verified coverage | 0 / 109 | 0% |
| MVP backlog items with initial detailed scenarios | 13 / 42 | 31.0% |

No runtime verification has occurred. All FR/NFR rows have primary backlog associations and all rules have a work item. Structural linkage is complete, not proof of test completeness. Refine causal validity, multi-item prerequisites and criterion-level scenario coverage before the affected work is Ready; retain the 32 proposed candidates as proposed, not confirmed test designs.

### 10.1 Gap register and resolution plan

| ID | Gap / decision | Impact | Owner / resolution gate | Status |
| --- | --- | --- | --- | --- |
| GAP-001 | 29 Must backlog items require detailed refinement | Ready gate | Developer; before relevant implementation | Open |
| GAP-002 | Clarify TE-OPS-003/004 documentation deliverables and release evidence | Charter D01–D11, AC-16–18 | Developer; Phase 2.10 review | Resolved at requirements level; deliverables pending |
| GAP-003 | Reconcile each FR/NFR/rule against complete criterion-level verification and dependencies | Verification design | Developer; before affected item is Ready | Structural links accepted; detailed design open |
| GAP-004 | Durable uncertain outcome/abandoned execution representation and recovery transition | BR-EXE-009, BR-REL-008; unsafe repeat risk | Developer; Phase 3–4 before recovery | Behavior approved: Safe Recovery & Containment; state design open; release blocking if unresolved |
| GAP-005 | No execution evidence, CI, benchmark or recovery results | All Must requirements | Developer; M08 release gate | Open |
| GAP-006 | Shared BR prefix for business objective/domain rule | Identification ambiguity | Developer; record type clarification in SRS | Resolved by explicit record-type convention |
| GAP-007 | Feature-level IDs not allocated | Hierarchy convention | Developer; before detailed feature tracking if needed | Open |
| GAP-008 | Submission idempotency lacked a dedicated original FR ID | BR-JOB-006/007, UC-21, US-JOB-004 | Developer; Phase 2.10 | Resolved: FR-JOB-011 approved and mapped |
| GAP-009 | Exact idempotency request normalization, concurrent replay, expiry/reuse and key limits | API, unique constraint and safe replay | Developer; API/data model design before US-JOB-004 | Open |
| GAP-010 | Misfire threshold edge, normal occurrence at restart, coalesced identity and overlap ordering | Scheduler correctness | Developer; scheduling design before TE-SCH-002 | Behavior approved (strict threshold, recovery first, Skip, cadence); recovery identity and atomic cursor design open |
| GAP-011 | Trusted application provisioning and operational access; API fields, pagination/sorting, errors | Authentication, API contract and scope | Developer; API design and M02/M07 | Open |
| GAP-012 | Benchmark protocol, sustained vs finite workloads, hardware capacity, eligibility/dispatch latency measurement | Measurable NFRs | Developer; before performance testing | Proposed clarification / Open |
| GAP-013 | Catalogue count discrepancy: 23 use cases include 10 Must, 11 Should, 2 Could | Documentation | Developer; Phase 2.10 | Resolved: corrected count approved |
| GAP-014 | Explicit standalone requirement IDs for lease renewal/fencing, skipped recording and pagination may improve direct traceability | FR and rule traceability | Developer; refine affected requirements, retain approved rules and stories | Open identification review; existing behavior mandatory, no additional ID approved in v1.0 |
| GAP-015 | Manual retry lineage, cancellation and DLQ replay policy | Deferred functionality | Developer; before relevant post-MVP refinement | Deferred |

### 10.2 Change impact example

Proposed global uniqueness of Idempotency-Key would affect SR-JOB-001, SR-SEC-002, BR-JOB-006/007, UC-21, US-JOB-004, FR-JOB-011, storage uniqueness, normalization/retention and TC-JOB-001–003 plus concurrent and migration scenarios. Reject as default for Kovan: distinct applications should use the same key independently, and global uniqueness introduces cross-application interference. Actual database constraint depends on design; candidate unique scope is (ApplicationId, Operation, IdempotencyKey) while retained, not global key alone.

## 11. Change request process

| Field | Required entry |
| --- | --- |
| CR ID / requester / date | Stable identifier and origin |
| Current baseline / proposed change / rationale | Affected behavior and user value |
| Impact | BR, SR, FR, NFR, domain rules, UC/IS, backlog, ADR, API, storage and test links |
| Risk / effort / release impact | Security, reliability, data migration, scope and milestone effects |
| Decision | Approved / Deferred / Rejected, with rationale |
| Follow-up | Updated IDs, docs, tests, evidence; preserve change history |

Gold plating (e.g., unapproved Kubernetes autoscaling) has no backward requirement linkage. Do not silently introduce it to MVP. Raise change request, assess impact, and defer or reject unless justified and approved.

## 12. Traceability quality gates

| Gate | Required condition | Current assessment |
| --- | --- | --- |
| GATE-RTM-001 | Approved source for each requirement | Baseline sources and structural cross-references accepted |
| GATE-RTM-002 | Every Must requirement mapped to work | Structural linkage complete |
| GATE-RTM-003 | Every Must criterion has adequate verification design | Not established; proposals/refinement |
| GATE-RTM-004 | Every backlog item has backward rationale | Structural linkage complete |
| GATE-RTM-005 | Business rules mapped to work and verification | Candidate links accepted; criterion-level review open |
| GATE-RTM-006 | Deferred work explicitly prioritized | Baseline classification complete |
| GATE-RTM-007 | Verified only with passing evidence | Not run; no verified records |
| GATE-RTM-008 | No unresolved release-blocking conflict, mandatory gates pass | Not met; design and testing pending |

Phase 2.10 requirements baseline quality gate is distinct from these ongoing traceability and release-validation gates. The project developer approved the requirements baseline and remaining behavior decisions on 2026-12-27. GATE-RTM-003 and GATE-RTM-008 remain open: detailed verification design and resolution of applicable design gaps are mandatory before affected implementation/release. No claim of readiness to publish v1.0.0.

## 13. Baseline status

Requirements Baseline v1.0 approved by the project developer on 2026-12-27. Implementation Not Started; Verification Not Verified; planned verification evidence Pending. Record actual commit/test run references and result dates only after execution.

| Configuration item | Document | Status |
| --- | --- | --- |
| CI-DOC-001 | [Project Charter](01-project-charter.md) | Approved planning baseline |
| CI-DOC-002 | [SRS](02-software-requirements-specification.md) | Requirements baseline v1.0 |
| CI-DOC-003 | [Product Backlog](03-product-backlog.md) | Requirements baseline v1.0 |
| CI-DOC-004 | [RTM](04-requirements-traceability-matrix.md) | Requirements baseline v1.0 |

Approval covers MVP/product scope, reconciled FR-JOB-011, use case catalogue counts, Safe Recovery & Containment, recovery-first scheduling with Skip and cron continuity, HTTP status standard, gap resolution plan, verification strategy and change-control/versioning standard. External stakeholder validation remains unperformed.

After baseline, record material changes as CRs, evaluate traceability impact, and update approved affected records together. Document versions are independent of software versions; minor approved requirement revisions use v1.1, major baseline revisions v2.0. Editorial corrections are ordinary documentation commits. The dashboard CR exercise did not change scope; FR-OBS-007 and US-OBS-006 remain Could / post-MVP.
