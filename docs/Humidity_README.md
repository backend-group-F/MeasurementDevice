# Inside Humidity – Module Documentation (RFDL)

## Examination 1 – MeasurementDevice – Group F

### 1. Module Information

| **Field** | **Information** |
|---|---|
| **Project** | MeasurementDevice |
| **Module** | InsideHumidityModule |
| **Responsible** | Ricardo Fernandez (RFDL) |
| **Version** | 1.3 |
| **Date** | 2026-12-27 |
| **Branch** | `main` (tested revision `cbc36af`) |
| **Framework** | ASP.NET Core / .NET 11 |
| **Status** | Post-merge verification completed within the three implemented measurement areas; peer approval and full system acceptance outstanding |
| **Jira Reference** | [MD-24](https://yh-team-otcu20z5.atlassian.net/browse/MD-24) |

### 2. System Overview

The indoor humidity module receives, validates, stores and exposes indoor humidity measurements through a REST API.

The module operates within a shared ASP.NET Core application structured as a modular monolith.

The system data flow is:

**Data Source → MQTT Broker → Climate Relay → Backend API → Dashboard**

Detailed architecture and UML diagrams are available in the [System Architecture documentation](diagrams/Humidity_System_Architecture.md).

### 3. Installation and Execution

#### 3.1 Prerequisites

- .NET 11 SDK.
- Git.
- Postman or an equivalent HTTP client.
- Climate Relay application for live sensor integration.
- A repository revision containing the indoor humidity module.

The module was developed and tested using .NET SDK 11.0.101.

#### 3.2 Clone the Repository

```powershell
git clone https://github.com/backend-group-F/MeasurementDevice.git
cd MeasurementDevice
```

#### 3.3 Restore and Build

```powershell
dotnet restore MeasurementDevice.Api
dotnet build MeasurementDevice.Api
```

#### 3.4 Start the Backend

```powershell
dotnet run --project MeasurementDevice.Api
```

The shared application was tested locally at:

`https://localhost:8001`

The application address is determined by the active launch configuration.

If the local HTTPS development certificate is not trusted, run:

```powershell
dotnet dev-certs https --trust
```

#### 3.5 Dashboard and Relay

After starting the backend, open the shared dashboard in a web browser:

`https://localhost:8001`

The dashboard retrieves measurement data automatically at 30-second intervals.

The supplied relay application receives measurement data through MQTT and forwards it to the corresponding API endpoint.

[Climate Relay – Nackademin](https://github.com/avanoria-nackademin-kvalit/backend-for-testdevelopers/tree/main/climate-relay)

From the directory containing ClimateRelay.exe, run:

```powershell
.\ClimateRelay.exe -type inside-humidity -url https://localhost:8001/api/measurements/indoor/humidity
```

The indoor humidity relay can operate simultaneously with the relays for the other measurement areas in separate terminal windows.

Live relay-to-API and relay-to-dashboard integration was successfully verified on 2026-12-20.

### 4. API Endpoints

| **Method** | **Endpoint** | **Purpose** |
|---|---|---|
| **POST** | `/api/measurements/indoor/humidity` | Receive and validate measurements. |
| **GET** | `/api/measurements/indoor/humidity` | Retrieve the latest stored valid measurement. |

The chronological measurement ordering described below reflects the correction merged through PR #5 and verified on main on 2026-12-27.

#### 4.1 POST – Submit Measurement

**Content-Type:** `application/json`

**Example request body:**

```json
{
    "deviceId": "humidity-inside-01",
    "type": "humidity",
    "location": "inside",
    "value": 55.5,
    "unit": "%",
    "timestamp": "2026-12-10 18:30 +01:00"
}
```

| **Status Code** | **Description** |
|---|---|
| **200 OK** | Valid measurement accepted. With the timestamp ordering correction, storage is updated only if empty or if the measurement has a newer chronological timestamp. |
| **400 Bad Request** | Invalid measurement or request body. |

#### 4.2 GET – Retrieve Measurement

| **Status Code** | **Description** |
|---|---|
| **200 OK** | Latest stored valid measurement returned as JSON. |
| **404 Not Found** | No measurement is currently stored. |

### 5. Measurement Validation

| **Field** | **Validation Rule** |
|---|---|
| **deviceId** | Required and cannot be empty or whitespace-only. |
| **type** | Must be `humidity`. |
| **location** | Must be `inside`. |
| **value** | Finite JSON number between 0 and 100, inclusive. |
| **unit** | Must be `%`. |
| **timestamp** | Valid date and time with explicit timezone information. |

Malformed JSON and missing measurement bodies are rejected.

Invalid measurements do not overwrite previously accepted measurement data.

### 6. Module Structure

```text
InsideHumidityModule/
├── Models/
│   ├── InsideHumidityRequest.cs
│   └── InsideHumidityResponse.cs
├── Endpoints/
│   └── InsideHumidityEndpoints.cs
├── Services/
│   ├── IInsideHumidityService.cs
│   └── InsideHumidityService.cs
└── Repositories/
    ├── IInsideHumidityRepository.cs
    └── InsideHumidityRepository.cs
```

| **Component** | **Responsibility** |
|---|---|
| **Models** | Define measurement request and response data. |
| **Endpoints** | Handle HTTP communication and JSON deserialization. |
| **Services** | Apply validation rules and coordinate storage. |
| **Repositories** | Store and retrieve accepted measurements. |
| **Program.cs** | Configure dependency injection and register endpoints. |

### 7. Technical Decisions

| **Decision** | **Motivation** |
|---|---|
| **Modular Monolith** | Separates measurement areas within one shared application. |
| **Service Layer** | Separates business rules from HTTP communication. |
| **Repository Pattern** | Separates storage operations from validation logic. |
| **Dependency Injection** | Supplies dependencies through interfaces. |
| **Singleton Repository** | Retains the latest measurement across HTTP requests. |
| **Scoped Service** | Provides a service instance within each request scope. |
| **In-Memory Storage** | Provides the required functionality without database infrastructure. |
| **Strict JSON Number Handling** | Prevents numerical strings from being accepted as measurement values. |
| **Chronological Measurement Ordering** | Prevents older or equally timestamped measurements from replacing the latest stored measurement. |
| **Synchronized Repository Access** | Protects storage and retrieval operations against concurrent access. |
| **Dashboard Error Handling** | Distinguishes missing measurements from connection failures and prevents stale values from being presented as current data. |

Chronological measurement ordering, synchronized repository access and improved dashboard error handling have been implemented and verified locally in their respective correction branches.

These corrections remain subject to peer review and final post-merge verification.

### 8. Testing and Verification

The module has been verified through manual functional, confirmation, regression, controlled integration and live integration testing using Postman, Google Chrome and Climate Relay.

Testing covers valid and invalid measurements, humidity boundaries, mandatory fields, timestamps, HTTP responses, measurement retrieval, chronological ordering, data preservation and dashboard behaviour.

Three defects were identified, corrected and successfully verified locally.

| **Defect** | **Description** | **Correction Commit** |
|---|---|---|
| **BUG-001** | Numerical strings accepted as humidity values. | `795711d` |
| **BUG-002** | Incorrect dashboard error status and stale measurement display. | `c920938` |
| **BUG-003** | Older measurements replace newer measurements. | `e2ff6fd` |

A total of 19 distinct regression test cases passed across the three defect correction activities.

#### 8.1 Live Integration Verification

Live Climate Relay integration was successfully verified on 2026-12-20 using the shared main branch at commit `20d624a`.

Actual sensor measurements were received through Climate Relay, accepted by the corresponding API endpoints, retrieved through GET requests and displayed on the shared dashboard.

| **Measurement Area** | **Observed Value** | **Verdict** |
|---|---:|---|
| Indoor humidity | 30% | PASS |
| Indoor temperature | 23.5 °C | PASS |
| Outdoor temperature | 4 °C | PASS |
| Indoor pressure | Not available during testing | NOT RUN |

All three implemented measurement areas operated successfully during simultaneous live integration testing.

#### 8.2 Verification Summary

| **Metric** | **Result** |
|---|---|
| Requirements traceability | 43/43 (100%) |
| Functional requirements verified across tested revisions | 20/20 (100%) |
| Regression tests passed | 19/19 |
| Defects corrected and locally verified | 3/3 |
| Indoor humidity relay integration | PASS |
| Live measurement areas verified | 3/4 |
| Shared system verification | PARTIAL |
| Final system acceptance | Pending |

The verification results represent cumulative evidence obtained across the documented implementation revisions and correction branches.

Post-merge verification of the latest corrections was completed on 2026-12-27; pre-merge peer approval was not recorded.

#### 8.2.1 Final Post-Merge Verification – 2026-12-27

On merged main (`cbc36af`), the API build succeeded, the xUnit suite passed 2/2 tests and 11/11 scripted HTTP verification groups passed. The dashboard displayed the controlled values, handled API shutdown and empty storage correctly, and recovered when Climate Relay supplied new data. All three implemented measurement areas returned HTTP 200: indoor humidity 37%, indoor temperature 23.5 °C and outdoor temperature 5.5 °C. See the [final execution results](testing/Humidity_STC_STCR.md#102-final-post-merge-verification--2026-12-27) and [summary report](testing/Humidity_STR.md#81-final-post-merge-verification--2026-12-27). Indoor pressure was not tested.

#### 8.3 QA Documentation

| **Document** | **Purpose** |
|---|---|
| [Requirements Specification](requirements/Humidity_Requirements.md) | Module requirements. |
| [Features and User Stories](planning/Humidity_Features_User_Stories.md) | Functionality and acceptance criteria. |
| [Software Test Plan](testing/Humidity_STP.md) | Testing scope and strategy. |
| [Test Cases and Results](testing/Humidity_STC_STCR.md) | Test procedures and execution results. |
| [Requirements Traceability Matrix](testing/Humidity_RTM.md) | Requirements and verification traceability. |
| [Software Test Summary Report](testing/Humidity_STR.md) | Verification results and remaining risks. |
| [System Architecture](diagrams/Humidity_System_Architecture.md) | Architecture, dependencies and data flow. |

### 9. Project Management and Version Control

Development and documentation are maintained through dedicated Git branches.

| **Branch** | **Purpose** |
|---|---|
| `feature/indoor-humidity` | Original indoor humidity implementation. |
| `fix/indoor-humidity-timestamp-ordering` | Chronological measurement ordering correction. |
| `fix/dashboard-error-handling` | Dashboard error handling correction. |
| `docs/final-verification` | Updated requirements, QA documentation and architecture. |

Jira is used for planning, implementation tasks, verification activities and defect tracking.

| **Reference** | **Work Item** |
|---|---|
| **MD-1** | Indoor Humidity Monitoring |
| **MD-2** | Measurement Validation |
| **MD-3** | Measurement Retrieval |
| **MD-4** | Missing Measurement Handling |
| **MD-5** | Dashboard Monitoring |
| **MD-22** | Formal QA Documentation |
| **MD-23** | Technical Diagrams and Architecture |
| **MD-24** | README and AI Disclosure |
| **MD-25** | Climate Relay Integration |
| **MD-26** | Repository Access and Pull Requests |
| **MD-27** | Peer Review |
| **MD-28** | Integrated System Verification |
| **MD-30** | BUG-001 – Numerical String Validation |
| **MD-31** | BUG-002 – Dashboard Error Handling |
| **MD-32** | BUG-003 – Measurement Timestamp Ordering |

[Jira – Indoor Humidity Monitoring](https://yh-team-otcu20z5.atlassian.net/browse/MD-1)

[GitHub – MeasurementDevice](https://github.com/backend-group-F/MeasurementDevice)

#### 9.1 Pull Requests and Peer Review

| **Pull Request** | **Purpose** | **Status** |
|---|---|---|
| [PR #4](https://github.com/backend-group-F/MeasurementDevice/pull/4) | Teammate contribution and shared application configuration. | Retrospectively reviewed and approved |
| [PR #5](https://github.com/backend-group-F/MeasurementDevice/pull/5) | Timestamp ordering correction. | Merged 2026-12-27; no recorded pre-merge peer approval |
| [PR #6](https://github.com/backend-group-F/MeasurementDevice/pull/6) | Dashboard error handling correction. | Merged 2026-12-27; no recorded pre-merge peer approval |
| [PR #7](https://github.com/backend-group-F/MeasurementDevice/pull/7) | Final verification documentation. | Merged 2026-12-27; no recorded pre-merge peer approval |

Repository write access has been established and changes have been submitted through pull requests.

A retrospective review of PR #4 was completed on 2026-12-20. This review was performed after the pull request had already been merged and does not constitute pre-merge approval.

The latest corrections and documentation updates were merged on 2026-12-27. The three implemented measurement areas were verified on merged main (`cbc36af`). Pre-merge peer approval for PRs #5–7 was not obtained.

### 10. AI Usage

OpenAI ChatGPT was used as a collaborative development, learning, planning and documentation tool in accordance with the permitted AI level for Examination 1.

The working process was iterative and student-directed. Requirements, implementation decisions, architectural alternatives, testing strategies and documentation structures were discussed with AI throughout the project.

AI was used not only to generate material but also to explain concepts, challenge assumptions, explore alternatives and support technical problem-solving.

Proposed solutions were subject to discussion, revision and student approval rather than being accepted automatically.

Beyond supporting the completion of the examination, the use of AI was also a deliberate learning activity. Throughout the education at Nackademin, students have been encouraged to explore, understand and develop competence in the use of AI tools.

This project therefore provided an opportunity to explore how AI can be incorporated into professional software development, quality assurance, technical documentation and project management workflows in a structured, responsible and effective manner.

An additional objective was to develop practical experience in communicating requirements to AI, establishing working conventions, critically evaluating generated material, identifying limitations and implementing controlled automation.

This approach reflects the growing role of AI in the professional technology sector and the importance of preparing for a future labour market in which collaboration with AI-assisted tools is increasingly relevant.

The objective was not to replace technical understanding or independent judgement, but to develop these competencies alongside the ability to work effectively with emerging technologies.

#### 10.1 Working Methodology

Before generating implementation or documentation, the applicable requirements, objectives, conventions and expected structure were established.

The working methodology included:

- Interpretation and discussion of examination requirements.
- Establishment of document structures, naming conventions and formatting rules.
- Discussion and comparison of alternative implementation approaches.
- Incremental implementation with explanations of code and technical decisions.
- Review and revision of AI-generated material.
- Manual execution of tests and analysis of observed results.
- Identification, investigation and correction of defects.
- Continuous alignment between requirements, implementation, testing and project management.

Documentation followed established structures and methodologies from the Basic QA course, supported by relevant ISTQB concepts.

Consistency between documents was maintained through shared identifiers, terminology, traceability conventions and approval structures.

#### 10.2 Areas of Assistance

| **Area** | **AI Usage** |
|---|---|
| **Requirements** | Collaborative interpretation, discussion and structuring of examination requirements. |
| **Planning** | Development and refinement of features, user stories, acceptance criteria and tasks according to established conventions. |
| **Implementation** | Generation, explanation and iterative refinement of C# source code. |
| **Architecture** | Discussion and evaluation of architectural decisions, component responsibilities and design patterns. |
| **Troubleshooting** | Collaborative investigation of build errors, unexpected behaviour and identified defects. |
| **Testing** | Test design, selection of test techniques, preparation of test data and interpretation of observed results. |
| **Documentation** | Generation and revision of technical and QA documentation according to predefined structures, course methodologies and project-specific conventions. |
| **Diagrams** | Generation and refinement of Mermaid system architecture and UML diagrams based on the implementation. |
| **Jira** | Assisted planning and authorized automation of work item creation and organization according to previously established structures, examples and rules. |
| **Version Control** | Assistance with Git commands, branch organization, commit messages and pull request descriptions. |

#### 10.3 Jira Automation and Structured Documentation

The authorized Atlassian integration was used to automate repetitive project management activities, including the creation and organization of Jira work items.

Before automation was performed, the project management structure was established through discussion and defined examples.

This included:

- Feature, user story, task, subtask and defect hierarchy.
- Naming conventions and identification rules.
- User story and acceptance criteria structures.
- Work item descriptions and expected content.
- Requirements and test traceability.
- Assignment of responsibilities.
- Workflow statuses and completion criteria.
- Documentation and repository references.

AI-assisted automation followed these established rules and was performed with student authorization.

The purpose of automation was to reduce repetitive administrative work while maintaining consistency across the project.

Automation did not replace the planning process, the interpretation of requirements or the responsibility for determining whether work had been completed.

The same structured approach was applied to technical and QA documentation. Documents were developed according to established templates, examples, formatting conventions and testing methodologies rather than generated independently without project-specific guidance.

#### 10.4 Verification of AI-Assisted Work

AI-assisted implementation was verified through local application builds, execution, manual API testing using Postman, dashboard testing using Google Chrome and live sensor integration using Climate Relay.

Test verdicts were based on observed application behaviour rather than AI-generated execution results.

AI assistance was used to investigate defects, propose corrections, design confirmation and regression tests, and interpret observed results.

Three identified defects were corrected and successfully verified locally.

Documentation was developed and revised iteratively using examination requirements, implementation details, observed test results and established QA methodologies.

Outstanding verification activities and known limitations are explicitly documented. AI-assisted documentation does not constitute evidence that unperformed testing or integration activities have been completed.

#### 10.5 Student Responsibility and Accountability

AI was used as a collaborative tool throughout the development process, supporting both practical implementation and technical understanding.

The responsible student directed the working process, participated in technical discussions, established project conventions, authorized automation activities, executed manual tests and reviewed the resulting implementation and documentation.

AI-generated source code, documentation and project management content remain subject to student verification and applicable peer review.

The responsible student retains accountability for the implementation, technical decisions, verification results and submitted documentation.

### 11. Known Limitations

- Measurements are stored in memory rather than persistent storage.
- Only the latest stored valid measurement is retained.
- The locally verified timestamp ordering correction preserves existing measurements when older or equally timestamped measurements are received.
- Restarting the application clears stored measurements.
- Measurement history is not maintained.
- The dashboard retrieves measurements at 30-second intervals.
- Post-merge verification of the latest corrections was completed on 2026-12-27; pre-merge peer approval was not recorded.
- Complete shared system verification remains outstanding.
- Indoor pressure was not verified and is outside the assigned indoor humidity responsibility.
- Concurrent repository access has not been independently stress-tested.
- Dedicated performance and security testing have not been performed.
- The final merged-revision verification covers three implemented areas; it does not establish full system or examination acceptance.

### 12. Approval and Sign-Off

The author confirms that this document describes the module implementation, technical decisions, documented verification results, AI usage and known limitations.

This approval covers the completed functional, confirmation, regression and live integration testing within the documented scope and tested implementation revisions.

Outstanding peer reviews and indoor pressure integration are excluded from the historical author approval. The final execution results are recorded separately.

This approval does not constitute final acceptance of the integrated system.

| **Name** | **Role** | **Date** | **Signature** |
|---|---|---|---|
| Ricardo Fernandez | Author / Module Responsible | 2026-12-20 | RFDL |
| Pending | Peer Reviewer | Pending | Pending |

---

**MeasurementDevice – Group F | Module Documentation | RFDL | v1.2 | 2026-12-20**