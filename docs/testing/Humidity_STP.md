# Software Test Plan (STP) by (RFDL)

## Examination 1 – MeasurementDevice – Inside Humidity

### 1. Document Information

| **Field** | **Information** |
|---|---|
| **Project** | MeasurementDevice – Group F |
| **Measurement Area** | Inside Humidity |
| **Version** | 1.0 |
| **Date** | 2026-12-11 |
| **Author** | Ricardo Fernandez (RFDL) |
| **Status** | Historical test plan; final execution recorded in STR |
| **Branch** | `feature/indoor-humidity` |
| **Jira Feature** | [MD-1 – F-IH-01](https://yh-team-otcu20z5.atlassian.net/browse/MD-1) |

### 2. Purpose

The purpose of testing is to verify that the indoor humidity module fulfils the requirements and acceptance criteria defined for Examination 1.

Initial local functional testing was performed on 2026-12-10. This test plan formalizes the testing approach retrospectively and defines the remaining verification activities.

### 3. Test Object

| **Field** | **Information** |
|---|---|
| **System** | MeasurementDevice |
| **Module** | InsideHumidityModule |
| **Framework** | ASP.NET Core / .NET 11 |
| **Storage** | In-memory repository |
| **Local API** | `https://localhost:8000` |
| **Endpoint** | `/api/measurements/indoor/humidity` |
| **HTTP Methods** | POST and GET |

The intended system data flow is:

**Data Source → MQTT Broker → Relay Application → Backend API → Dashboard**

The endpoint and port reflect the locally tested configuration and remain subject to group agreement.

### 4. Test Objectives

- Verify that valid measurements are accepted, stored and retrieved correctly.
- Verify that invalid measurements are rejected without modifying previously accepted data.
- Verify boundary values, error responses and missing measurement handling.
- Verify relay and dashboard integration.
- Identify defects and verify corrections.
- Establish traceability between requirements, test cases and results.

### 5. Scope

#### 5.1 Included

- Measurement reception and input validation.
- Measurement storage and retrieval.
- HTTP responses and error handling.
- Data preservation.
- Relay and dashboard integration.
- Confirmation and regression testing.

#### 5.2 Excluded

- Detailed testing of other measurement modules.
- Internal functionality of sensors, MQTT broker and relay application.
- Persistent database storage.
- Dedicated performance, security and accessibility testing.
- The individual Python and FastAPI examination.

### 6. Quality Characteristics

| **Characteristic** | **Priority** | **Motivation** |
|---|---|---|
| **Functional Suitability** | High | Measurements must be processed correctly. |
| **Reliability** | High | Invalid input must not compromise stored data. |
| **Compatibility** | High | System components must operate together. |
| **Usability** | Medium | Errors and dashboard messages must be understandable. |
| **Maintainability** | Medium | Responsibilities must be clearly separated. |

### 7. Risk Analysis

| **ID** | **Risk** | **Priority** | **Mitigation** |
|---|---|---|---|
| **R-IH-01** | Invalid measurements accepted. | High | Positive and negative testing. |
| **R-IH-02** | Valid data overwritten by invalid input. | High | Verify stored data after rejected requests. |
| **R-IH-03** | Incorrect boundary handling. | High | Boundary value analysis. |
| **R-IH-04** | Invalid timestamps accepted. | High | Timestamp validation tests. |
| **R-IH-05** | Relay and API incompatibility. | High | Integration testing. |
| **R-IH-06** | Incorrect dashboard data. | High | Dashboard verification. |
| **R-IH-07** | Empty storage causes errors. | Medium | Missing measurement tests. |
| **R-IH-08** | Inconsistent shared configuration. | High | Coordinate endpoint and port conventions. |
| **R-IH-09** | GitHub write permissions unavailable. | High | Resolve access and monitor MD-26. |
| **R-IH-10** | Insufficient time for integration. | High | Prioritize mandatory requirements. |

Risk priorities represent qualitative assessments and may be revised during development.

### 8. Test Strategy

#### 8.1 Test Types

- Functional testing.
- Confirmation testing.
- Regression testing.

#### 8.2 Test Techniques

| **Technique** | **Application** |
|---|---|
| **Equivalence Partitioning** | Representative valid and invalid input groups. |
| **Boundary Value Analysis** | Humidity values at and outside the permitted boundaries. |
| **Acceptance Criteria-Based Testing** | Verification of documented acceptance criteria. |
| **Error Guessing** | Malformed JSON, incorrect data types and other potentially problematic input. |

#### 8.3 Test Execution

Manual API tests are performed through Postman.

Valid measurements are verified through POST and subsequent GET requests. Invalid measurements are followed by GET requests where applicable to verify data preservation.

Relay and dashboard integration are verified separately.

#### 8.4 Test Verdicts

| **Verdict** | **Definition** |
|---|---|
| **PASS** | Actual result corresponds to expected result. |
| **FAIL** | Actual result differs from expected result. |
| **BLOCKED** | A dependency prevents test execution. |
| **NOT RUN** | Test has not been executed. |

### 9. Test Environment

| **Component** | **Environment** |
|---|---|
| **Operating System** | Windows |
| **Development Environment** | Visual Studio Code |
| **SDK** | .NET 11.0.101 |
| **API Testing** | Postman |
| **Dashboard Testing** | Web browser |
| **Version Control** | Git / GitHub |
| **Project Management** | Jira |
| **Integration** | Climate Relay |

Testing uses controlled JSON payloads containing the six required measurement fields. Actual relay data will be used during integration testing.

The in-memory repository is cleared when the application restarts.

### 10. Roles and Responsibilities

| **Responsible** | **Responsibility** |
|---|---|
| **RFDL** | Module development, testing and documentation. |
| **Peer Reviewer** | Pull request review. |
| **Group F** | Shared system integration and verification. |
| **Hans** | Examination and assessment. |

### 11. Test Activities and Schedule

| **Activity** | **Date / Deadline** | **Status** |
|---|---|---|
| **Local Functional Testing** | 2026-12-10 | Completed |
| **Defect Correction and Retesting** | 2026-12-10 | Completed |
| **Formal Test Planning** | 2026-12-11 | Draft |
| **Test Documentation** | By 2026-12-21 | In Progress |
| **Peer Review** | By 2026-12-21 | Pending |
| **Integration Verification** | By 2026-12-21 | Pending |
| **Final Reporting** | By 2026-12-21 | Pending |

The personal completion deadline is 2026-12-21.

**Final status update – 2026-12-27:** Test documentation and reporting were completed for the implemented humidity scope. The three implemented modules passed final integrated verification on merged main (`cbc36af`). Peer approval before merging PRs #5–7 was not obtained, and indoor pressure was not integrated or verified. The schedule above records the original plan, not current progress. See [STR Section 8.1](Humidity_STR.md#81-final-post-merge-verification--2026-12-27).

### 12. Entry and Exit Criteria

#### 12.1 Entry Criteria

- Relevant requirements and expected behaviour are identified.
- Test object, environment, tools and test data are available.
- Application state and applicable configuration are known.
- Required dependencies are available for integration testing.

#### 12.2 Exit Criteria

- All planned mandatory tests have been executed.
- Functional requirements and acceptance criteria have been verified.
- Required relay and dashboard integration has been verified.
- No unresolved critical defects remain.
- Deviations, limitations and blocked tests are documented.
- Test results and traceability are documented.

Completion of local testing does not constitute completion of integrated system testing.

### 13. Deliverables

| **Deliverable** | **Purpose** |
|---|---|
| **STP** | Test planning. |
| **STC / STCR** | Test design, procedures and execution results, including regression testing. |
| **BUG** | Defect documentation. |
| **RTM** | Requirements traceability. |
| **STR** | Final test summary. |

### 14. Communication and Reporting

Jira is used for planning, progress monitoring and defect tracking. GitHub is used for version control and peer review.

Test documentation is maintained in the repository under the `docs` directory.

Progress and outstanding dependencies are communicated during group reviews.

#### 14.1 References

- Examination 1 – Backend for a Climate Measurement System, Nackademin, Hans.
- Basic QA – Test Plan Template, Nackademin, Jennifer Shen.
- [ISTQB CTFL Syllabus v4.0.1](https://istqb.org/wp-content/uploads/2024/11/ISTQB_CTFL_Syllabus_v4.0.1.pdf), Sections 1.4.4, 4.2.1 and 4.2.2.
- [Humidity Requirements](../requirements/Humidity_Requirements.md)
- [Humidity Features and User Stories](../planning/Humidity_Features_User_Stories.md)
- [Jira – Indoor Humidity Monitoring](https://yh-team-otcu20z5.atlassian.net/browse/MD-1)

### 15. Approval and Sign-Off

| **Name** | **Role** | **Date** | **Signature** |
|---|---|---|---|
| Ricardo Fernandez | Author / Tester | 2026-12-11 | RFDL |
| Pending | Peer Reviewer | Pending | Pending |

---

**MeasurementDevice – Group F | STP | RFDL | v1.0 | 2026-12-11**