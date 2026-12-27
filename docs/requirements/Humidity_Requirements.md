# Examination 1 – Indoor Humidity (RFDL)
## Requirements Specification

### 1. Introduction

The purpose of this document is to define the requirements for the indoor humidity module of the climate measurement system.

The requirements are based on the group examination instructions provided by Nackademin. This document consolidates the requirements identified during development and provides the basis for planning, verification and requirements traceability.

The first version of this document was written after the initial implementation and local functional testing. The requirements are not presented as a specification that was formally approved before development.


#### 1.1 How to Read This Document

A requirement describes something that the system or project must fulfil. The word **shall** is used to express an obligation. An assumption is something that has not yet been confirmed, while a design decision describes a choice made during implementation.

Each requirement has an identifier (ID). An ID is a unique reference that allows a requirement to be found in other documents without repeating its full description.

For example, `FR-IH-17` is read as follows:

| **Part** | **Meaning** | **Explanation** |
|---|---|---|
| **FR** | Functional Requirement | Describes what the system must do. |
| **IH** | Inside Humidity | Identifies the indoor humidity module. |
| **17** | Sequential number | Identifies requirement 17 within this category and module. |

The number does not indicate priority, severity, a test result or a section of the examination instructions. The full identifier is the reference that must be used when linking the requirement to other documents.

The general format is `CATEGORY-MODULE-NUMBER`. Numbering starts at 01 for each category and module. Existing identifiers are retained when wording is clarified. If a requirement is withdrawn, its identifier is not reused for a different requirement.

| **Prefix** | **Full Name** | **Purpose** |
|---|---|---|
| **FR** | Functional Requirement | Defines expected system behaviour. |
| **TR** | Technical Requirement | Defines technical or architectural constraints. |
| **PR** | Project Requirement | Defines examination, documentation and collaboration obligations. |

In this document, the prefix PR means Project Requirement. A GitHub pull request is also commonly abbreviated as PR, but it is a separate concept.

The identifiers are a naming convention adopted for this module, not a numbering scheme prescribed by the teacher or ISTQB.


#### 1.2 Source and Classification

The examination instructions are the primary test basis: the information from which the expected behaviour and tests are derived.

The source column in the following tables refers to the corresponding numbered section of the group examination instructions. Additional implementation-level rules are marked as derived requirements. They are not presented as separate requirements explicitly stated by the teacher.

| **Source** | **Meaning** |
|---|---|
| **Exam §n** | Requirement based on section n of the group examination instructions. |
| **Derived** | A rule selected to support the examination requirements or maintain consistent data. |
| **Submission** | Requirement stated in the submission instructions. |
| **Presentation** | Requirement stated in the oral presentation instructions. |


### 2. System Description

The climate measurement system receives sensor measurements through a relay application.

The backend is implemented in C# using ASP.NET Core and follows a modular monolith architecture. This means that the measurement modules belong to one application while keeping their own responsibilities separated.

Each group member is responsible for a separate measurement area.


#### 2.1 Area of Responsibility

My area of responsibility is indoor humidity (`InsideHumidity`).

The module is responsible for:

- Receiving and validating indoor humidity measurements.
- Storing the latest valid measurement.
- Providing the measurement through a REST API.
- Making the measurement available to the dashboard.
- Verifying and documenting the functionality.


#### 2.2 Scope

The scope of this module is limited to indoor humidity. Other measurement areas are handled by the respective group members.

The sensors, MQTT broker and relay application are provided by the teacher and are not developed as part of this module.

The intended data flow is:

**Sensor data source → MQTT broker → Relay application → Backend API → Dashboard**

An API (Application Programming Interface) allows applications to communicate with one another. POST is used to submit measurement data, while GET is used to retrieve it.


### 3. Functional Requirements

Functional requirements describe what the system is expected to do. Each requirement should have a clear expected behaviour that can be verified through testing or another suitable verification method.

| **ID** | **Requirement** | **Source** |
|---|---|---|
| **FR-IH-01** | The API shall receive indoor humidity measurements through a POST endpoint. | Exam §3 |
| **FR-IH-02** | The API shall reject a measurement if any of the six measurement fields is missing. | Derived from Exam §§1, 3 |
| **FR-IH-03** | The API shall reject a device ID that is empty or contains only whitespace. | Exam §3 |
| **FR-IH-04** | The API shall reject measurement values that are not valid, finite numbers. | Exam §3 |
| **FR-IH-05** | The API shall accept otherwise valid humidity measurements from 0 to 100 percent, including both boundaries. | Exam §3 |
| **FR-IH-06** | The API shall reject humidity values outside the permitted range. | Exam §3 |
| **FR-IH-07** | The API shall reject measurements with a unit other than `%`. | Exam §3 |
| **FR-IH-08** | The API shall reject timestamps that do not represent a valid date and time. | Exam §3 |
| **FR-IH-09** | The API shall reject timestamps without timezone information. | Exam §3 |
| **FR-IH-10** | The API shall return the latest valid measurement through a GET endpoint, determined by chronological measurement timestamp rather than request arrival order. | Exam §3; derived ordering rule |
| **FR-IH-11** | The API shall reject invalid measurement data with an understandable error response. | Exam §3 |
| **FR-IH-12** | Invalid measurements shall not overwrite the latest valid measurement. | Exam §3 |
| **FR-IH-13** | The API shall return a response indicating that no measurement exists when storage is empty, without causing an internal server error. | Exam §3 |
| **FR-IH-14** | The dashboard shall display the indoor humidity measurement area, latest value, unit and timestamp. | Exam §4 |
| **FR-IH-15** | The dashboard shall retrieve updated measurements automatically at the interval agreed by the group. | Exam §4 |
| **FR-IH-16** | The dashboard shall indicate missing measurements or failed API requests without displaying invented or stale values as current measurements. | Exam §4; derived data presentation rule |

#### 3.1 Measurement Data

Incoming measurements follow a common data structure used by the climate measurement system.

The following is an example of a valid indoor humidity measurement used during local testing:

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

| **Field** | **Description** |
|---|---|
| **`deviceId`** | Identifier of the measurement device. |
| **`type`** | Type of measurement. |
| **`location`** | Location of the measurement device. |
| **`value`** | Measured humidity as a numerical value. |
| **`unit`** | Unit of measurement. |
| **`timestamp`** | Date and time of the measurement, including timezone information. |

The example above represents controlled local test data.

Compatibility with actual Climate Relay measurements was successfully verified on 2026-12-20 through measurement reception, API retrieval and dashboard presentation.


#### 3.2 Additional Validation Rules

The following derived requirements were selected during implementation to maintain consistent data and prevent invalid input from being stored.

| **ID** | **Requirement** | **Source** |
|---|---|---|
| **FR-IH-17** | The API shall reject measurements whose type is not `humidity`. | Derived from Exam §§1, 2 |
| **FR-IH-18** | The API shall reject measurements whose location is not `inside`. | Derived from Exam §§1, 2 |
| **FR-IH-19** | The API shall reject measurement values represented as JSON strings rather than JSON numbers. | Derived from FR-IH-04 and Exam §1 |
| **FR-IH-20** | The API shall reject malformed JSON and missing request bodies without causing an internal server error. | Derived from FR-IH-11 |

The measurement type `humidity` and location `inside` were successfully verified against actual Climate Relay data on 2026-12-20.

Strict rejection of numerical strings was implemented after a weakness was discovered during local testing (BUG-001).


### 4. Technical Requirements

Technical requirements describe constraints on the implementation and its architecture.

| **ID** | **Requirement** | **Source** |
|---|---|---|
| **TR-IH-01** | The backend shall be implemented using C# and ASP.NET Core. | Exam §2 and assignment introduction |
| **TR-IH-02** | The module shall form part of a modular monolith. | Exam §2 |
| **TR-IH-03** | Models shall represent incoming, stored and outgoing measurement data. | Exam §2 |
| **TR-IH-04** | Endpoints shall handle HTTP requests and responses. | Exam §2 |
| **TR-IH-05** | The service shall handle validation and business logic. | Exam §2 |
| **TR-IH-06** | The repository shall handle measurement storage and retrieval. | Exam §§2, 3 |
| **TR-IH-07** | Dependencies shall be registered through dependency injection. | Exam §2 |
| **TR-IH-08** | The module shall receive measurement data from the provided relay application. | Exam §1 |
| **TR-IH-09** | The dashboard shall retrieve measurements from the API rather than directly from the relay application. | Exam §4 |


#### 4.1 Storage

Persistent database storage is optional according to the examination instructions.

The indoor humidity module uses an in-memory repository to store the latest valid measurement. The response model is also used as the stored representation, so a separate storage model is not needed for this implementation.

Following the identification of BUG-003, chronological measurement ordering was implemented in correction commit `e2ff6fd`.

The following ordering rules apply:

- The first valid measurement is stored.
- A valid measurement with a newer timestamp replaces the stored measurement.
- A valid measurement with an older timestamp does not replace the stored measurement.
- Measurements with identical chronological timestamps preserve the existing measurement.
- Timestamp comparisons account for timezone offsets.

Valid measurements may be accepted without replacing the stored measurement when their timestamps are older or equal.

Repository access is synchronized to protect measurement storage and retrieval.

These ordering rules are derived implementation decisions supporting FR-IH-10. The correction remains subject to peer review and post-merge verification.

Stored measurements are lost when the application is restarted.


#### 4.2 Endpoint Addresses

The current local implementation uses the following endpoints:

| **Method** | **Endpoint** | **Purpose** |
|---|---|---|
| **POST** | `/api/measurements/indoor/humidity` | Receive a measurement. |
| **GET** | `/api/measurements/indoor/humidity` | Retrieve the latest measurement. |

Initial local testing was performed at `https://localhost:8000` on 2026-12-10.

Subsequent testing using the shared backend and dashboard was performed at `https://localhost:8001` on 2026-12-20.

The current HTTP response contract is an implementation decision, not a specific set of status codes required by the examination.

| **Status Code** | **Meaning in This Module** |
|---|---|
| **200 OK** | A valid measurement was accepted or successfully retrieved. |
| **400 Bad Request** | Invalid measurement data was rejected. |
| **404 Not Found** | No measurement is currently stored. |

The documented endpoint and port reflect the tested shared application configuration.


### 5. Project Requirements

Project requirements describe how the work must be planned, documented, reviewed and submitted. They are verified through project records, inspection and demonstration rather than API tests alone.

| **ID** | **Requirement** | **Source** |
|---|---|---|
| **PR-IH-01** | Development shall take place within the shared Git repository. | Exam §§2, 8 |
| **PR-IH-02** | Changes shall be developed on a separate feature branch. | Exam §8 |
| **PR-IH-03** | Commits shall contain descriptive messages. | Exam §8 |
| **PR-IH-04** | At least one pull request shall be created for the module. | Exam §8 |
| **PR-IH-05** | At least one other group member's pull request shall be reviewed. | Exam §8 |
| **PR-IH-06** | Changes shall be reviewed by another group member before being merged into the main branch. | Exam §8 |
| **PR-IH-07** | The group shall plan and track its work in Jira or Azure DevOps using features, user stories and tasks, with regular joint progress reviews. | Exam §5 |
| **PR-IH-08** | User stories shall contain verifiable acceptance criteria. | Exam §5 |
| **PR-IH-09** | Tasks shall identify responsibilities and current work status. | Exam §5 |
| **PR-IH-10** | Each student shall document and execute at least one valid and one invalid measurement test, recording preconditions, test data, steps, expected and actual results, and verdicts. The group shall also verify dashboard updates and empty measurement handling. | Exam §7 |
| **PR-IH-11** | Test documentation and any diagrams produced shall be stored in the `docs` directory. | Submission |
| **PR-IH-12** | The README shall describe group responsibilities, startup instructions, endpoint addresses, system overview, technical decisions, AI usage and known limitations. | Exam §9; Submission |
| **PR-IH-13** | The module shall be demonstrated and explained during the examination presentation, including its implementation, validation, storage and verification. | Presentation |
| **PR-IH-14** | The final solution shall be submitted by providing a link to the shared public Git repository. | Submission |


### 6. Verification Requirements

Verification is the process of checking whether the implemented solution fulfils its requirements.

The group examination requires at least one valid measurement test and one invalid measurement test per measurement area. Manual testing is sufficient. Additional test cases have been executed for the indoor humidity module to provide more detailed verification.

The verification activities include:

- **Positive testing:** checking that valid inputs are accepted.
- **Negative testing:** checking that invalid inputs are rejected.
- **Equivalence Partitioning (EP):** dividing inputs into groups expected to behave in the same way, such as valid and invalid humidity values.
- **Boundary Value Analysis (BVA):** testing values at and close to the limits of an allowed range.
- **Data preservation:** checking that invalid input does not replace valid stored data.
- **Chronological ordering:** checking that older or equal measurement timestamps do not replace newer stored data and that timezone offsets are handled correctly.
- **Confirmation testing:** repeating a failed test after a defect has been corrected.
- **Regression testing:** checking that changes have not introduced unwanted effects in previously working functionality.
- **Integration testing:** checking that the relay, API and dashboard work together.

Initial local functional verification was performed manually using Postman on 2026-12-10.

Additional integration, confirmation and regression testing was performed on 2026-12-20 using Postman and Google Chrome.

Detailed verification results and outstanding activities are documented in the STC/STCR, RTM and STR.

### 7. Assumptions and Limitations

The following decisions describe the scope of the current implementation:

- Only the chronologically latest valid measurement is stored in memory.
- Measurements with identical chronological timestamps preserve the existing measurement.
- Measurement history and persistent database storage are outside the current scope.
- Authentication is not implemented as a module requirement.
- The shared dashboard uses a 30-second refresh interval.

The following verification activities remain outstanding:

- Recorded pre-merge peer approval was not obtained for PRs #5–7.
- Complete shared system verification remains partial because indoor pressure is not integrated or verified in the tested revision.
- Group-wide acceptance and individual oral examination are not established by the test evidence.

Final post-merge verification of the three implemented measurement areas was completed on 2026-12-27 on main (`cbc36af`). See the [STR](../testing/Humidity_STR.md#81-final-post-merge-verification--2026-12-27).

These limitations do not change the assigned responsibility for indoor humidity.


### 8. Requirements Traceability

Traceability means being able to follow a requirement through the work performed to implement and verify it. It also makes it possible to start with a test result and identify the requirement that the test verifies.

For this project, the documentation follows the Basic QA workflow: analysis, design, testing and reporting.


#### 8.1 QA Terminology and Identifiers

| **Identifier** | **Full Name** | **Purpose** |
|---|---|---|
| **US** | User Story | Describes a need from the user's perspective. |
| **AC** | Acceptance Criterion | Defines an observable condition that must be met. |
| **TC** | Test Case | Describes preconditions, inputs, steps and expected results. |
| **RT** | Regression Test | Checks for unwanted effects after a change. |
| **BUG** | Defect | Identifies an observed problem for investigation and follow-up. |
| **AVR** | Avvikelse (Deviation) | Terminology used for deviations in Basic QA. In this module BUG is used for defect records. |
| **RTM** | Requirements Traceability Matrix | Connects requirements with relevant verification and evidence. |

| **Document Prefix** | **English Name** | **Basic QA Term** |
|---|---|---|
| **STP** | Software Test Plan | Testplan |
| **STD** | Test Specification / Design | Testspecifikation |
| **STC** | Software Test Cases | Testfall |
| **STCR** | Test Case Results / Report | Testfallsrapport / Testresultat |
| **STR** | Test Summary Report | Testrapport |

New user stories and acceptance criteria will use module-specific references, for example `US-IH-01` and `AC-IH-01-01`. The first number in the acceptance criterion identifies its user story, and the second identifies the criterion within that story.

Existing test and defect references such as `TC-07`, `RT-01` and `BUG-001` will be retained in the indoor humidity records. The module name or document path provides the context when combining reports with other measurement areas. Jira issue keys will be recorded separately and linked to these references when available.


#### 8.2 Example of a Traceability Chain

The following example illustrates how requirements, user stories, acceptance criteria and tests are connected.

The associated user story is represented by Jira work item [MD-2](https://yh-team-otcu20z5.atlassian.net/browse/MD-2).

| **Item** | **Reference** | **Description** |
|---|---|---|
| **Requirement** | **FR-IH-06** | Reject humidity outside the permitted range. |
| **User Story** | **US-IH-01** | As a dashboard user, I want only valid humidity readings to be accepted so that I can rely on the displayed data. |
| **Acceptance Criterion** | **AC-IH-01-01** | Given that a valid measurement is stored, when a measurement above 100% is submitted, then the API returns HTTP 400 and the stored measurement remains unchanged. |
| **Test Case** | **TC-07** | Submit 100.1% and retrieve the latest measurement. |
| **Actual Result** | **PASS** | POST returned 400; GET returned 200 and the previously stored 100% measurement and timestamp remained unchanged. |

This test also provides evidence for FR-IH-11 and FR-IH-12. One test can verify several requirements, and a requirement may need more than one test to establish adequate coverage.

Acceptance criteria will describe observable outcomes, rather than prescribing internal code. Test cases will record specific test data, steps, expected results and actual results. Project and architecture requirements will be linked to suitable evidence, such as code inspection, Git history, Jira records or demonstrations.

A test marked **PASS** means that the actual result matched the expected result for that test. **FAIL** means that it did not. Tests not yet executed or blocked by dependencies must not be reported as passed.




### 9. References

#### 9.1 Primary Source

Nackademin – Backend for Test Developers.

Gruppbaserad inlämningsuppgift:
Backend för ett klimatmätningssystem (IG/G).


#### 9.2 QA Methodology

The documentation follows the terminology, principles
and testing methodology introduced during Basic QA,
adapted to the requirements of the Backend examination.

- Nackademin – Basic QA course material.
- Test documentation templates provided during Basic QA.
- [ISTQB Certified Tester Foundation Level Syllabus v4.0.1 (PDF)](https://istqb.org/wp-content/uploads/2024/11/ISTQB_CTFL_Syllabus_v4.0.1.pdf)


#### 9.3 Relevant ISTQB Sections

| **Section** | **Subject** |
|---|---|
| **1.4.4** | Traceability between the Test Basis and Testware |
| **4.2.1** | Equivalence Partitioning |
| **4.2.2** | Boundary Value Analysis |
| **4.5.1** | Collaborative User Story Writing |
| **4.5.2** | Acceptance Criteria |

These references support the testing and documentation
methodology used throughout the project. They do not
introduce additional examination requirements.

### Approval and Sign-Off

| **Name** | **Role** | **Date** | **Signature** |
|---|---|---|---|
| Ricardo Fernandez | Author / Module Responsible | 2026-12-11 | RFDL |
| Pending | Peer Reviewer | Pending | Pending |


Documented: 2026-12-11.
Updated: 2026-12-20 (v1.2).
*//RFDL*
