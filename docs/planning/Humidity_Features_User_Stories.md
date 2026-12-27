
# Examination 1 – Indoor Humidity (RFDL)
## Features, User Stories and Acceptance Criteria

### 1. Introduction

The purpose of this document is to describe the
functionality of the indoor humidity module from
the user's perspective.

The features, user stories and acceptance criteria
are based on the examination requirements and the
requirements specification for indoor humidity.

This document provides a connection between the
requirements, agile planning and test documentation.

It also serves as the basis for registering and
maintaining the corresponding work items in Jira.

The planning has been formalized following the initial
backend implementation and local functional testing.


#### 1.1 Definitions

| **Term** | **Description** |
|---|---|
| **Feature** | A higher-level description of functionality that provides value to the user. |
| **User Story** | A description of a need or functionality from the user's perspective. |
| **Acceptance Criterion** | An observable condition that must be fulfilled for a user story to be accepted. |
| **Task** | An activity that needs to be completed to implement, verify or document the functionality. |
| **Traceability** | The ability to follow a requirement through planning, implementation and verification. |

A feature can contain several user stories. Each user
story can contain several acceptance criteria and
can be associated with multiple tasks and test cases.


#### 1.2 Identifier Conventions

The identifiers follow the naming conventions established
in the indoor humidity requirements specification.

| **Prefix** | **Meaning** |
|---|---|
| **F** | Feature |
| **US** | User Story |
| **AC** | Acceptance Criterion |
| **FR** | Functional Requirement |
| **TC** | Test Case |
| **IH** | Inside Humidity |

For example, `US-IH-01` identifies the first user
story belonging to the indoor humidity module.

An acceptance criterion contains an additional number
to identify the user story to which it belongs.

The identifier `AC-IH-01-02` is interpreted as follows:

| **Part** | **Meaning** |
|---|---|
| **AC** | Acceptance Criterion |
| **IH** | Inside Humidity |
| **01** | User Story 01 |
| **02** | Acceptance Criterion 02 within that user story |

These identifiers are internal references used to
maintain traceability between documents.

Jira generates its own issue identifiers. The internal
references will be included in the corresponding Jira
work items.


#### 1.3 User Story Format

The user stories follow the commonly used format:

**As a** [type of user],

**I want** [functionality or capability],

**So that** [reason or expected benefit].

This format helps establish who needs the functionality,
what they need and why it provides value.


#### 1.4 Acceptance Criteria Format

Acceptance criteria describe the conditions under
which a user story can be considered fulfilled.

Where appropriate, the criteria follow the scenario-oriented
Given / When / Then format.

| **Keyword** | **Purpose** |
|---|---|
| **Given** | Describes the initial state or preconditions. |
| **When** | Describes an action or event. |
| **Then** | Describes the expected observable outcome. |

Each acceptance criterion should be sufficiently
clear to allow relevant test cases to be derived.


### 2. Feature

#### 2.1 F-IH-01 – Indoor Humidity Monitoring

**Description**

The climate measurement system shall allow users to
monitor indoor humidity through reliable measurement
data received from the provided relay application.

The functionality includes receiving, validating,
storing, retrieving and presenting indoor humidity
measurements.

**Business Value**

Users should be able to monitor indoor humidity
and determine how recent the available measurement is.

Invalid or missing measurements should not be
presented as reliable measurement data.

**Associated User Stories**

| **ID** | **User Story** |
|---|---|
| **US-IH-01** | Measurement Validation |
| **US-IH-02** | Measurement Retrieval |
| **US-IH-03** | Missing Measurement Handling |
| **US-IH-04** | Dashboard Monitoring |

**Responsible:** Ricardo Fernandez (RFDL).

**Status:** In Progress.

The backend implementation, local functional verification, controlled dashboard integration testing and live indoor humidity relay integration have been completed.

Live integration of the three implemented measurement areas was successfully verified on 2026-12-20.

On 2026-12-27 the three implemented areas passed post-merge verification on `cbc36af`. Pre-merge peer approval and indoor pressure integration remain outstanding.


### 3. User Stories and Acceptance Criteria

#### 3.1 US-IH-01 – Measurement Validation

**As a** user of the climate measurement system,

**I want** only valid indoor humidity measurements to
be accepted,

**So that** I can rely on the measurement data provided
by the system.

**Associated Requirements**

FR-IH-01, FR-IH-02, FR-IH-03, FR-IH-04, FR-IH-05,
FR-IH-06, FR-IH-07, FR-IH-08, FR-IH-09, FR-IH-11,
FR-IH-12, FR-IH-17, FR-IH-18, FR-IH-19, FR-IH-20.

**Acceptance Criteria**

| **ID** | **Acceptance Criterion** |
|---|---|
| **AC-IH-01-01** | Given that a valid measurement is stored, when a measurement above 100% is submitted, then the API returns HTTP 400 and the stored measurement remains unchanged. |
| **AC-IH-01-02** | Given that a valid measurement is stored, when a measurement below 0% is submitted, then the API returns HTTP 400 and the stored measurement remains unchanged. |
| **AC-IH-01-03** | Given an otherwise valid measurement, when its humidity value is between 0 and 100 percent, including both boundaries, then the API accepts the measurement and returns HTTP 200. Storage follows the chronological ordering rules defined in FR-IH-10. |
| **AC-IH-01-04** | Given a measurement with a missing mandatory field, when the measurement is submitted, then the API returns HTTP 400 and does not store it. |
| **AC-IH-01-05** | Given a measurement with an empty or whitespace-only device ID, when the measurement is submitted, then the API returns HTTP 400 and does not store it. |
| **AC-IH-01-06** | Given a measurement with a value that is not a finite JSON number, when the measurement is submitted, then the API returns HTTP 400 and does not store it. |
| **AC-IH-01-07** | Given a measurement with an incorrect measurement unit, when the measurement is submitted, then the API returns HTTP 400 and does not store it. |
| **AC-IH-01-08** | Given a measurement with an invalid timestamp, when the measurement is submitted, then the API returns HTTP 400 and does not store it. |
| **AC-IH-01-09** | Given a measurement without timezone information in its timestamp, when the measurement is submitted, then the API returns HTTP 400 and does not store it. |
| **AC-IH-01-10** | Given a measurement whose type is not humidity, when the measurement is submitted, then the API returns HTTP 400 and does not store it. |
| **AC-IH-01-11** | Given a measurement whose location is not inside, when the measurement is submitted, then the API returns HTTP 400 and does not store it. |
| **AC-IH-01-12** | Given malformed JSON or a missing measurement body, when a POST request is submitted, then the API returns HTTP 400 instead of an internal server error. |
| **AC-IH-01-13** | Given invalid measurement data, when the API rejects the request, then the response contains an understandable error message. |
| **AC-IH-01-14** | Given that a valid measurement is stored, when any invalid measurement is submitted, then retrieving the latest measurement returns the previously stored valid measurement. |

**Implementation Status:** Implemented.

**Verification Status:** Local functional, confirmation and regression testing completed.

**Integration Status:** Live Climate Relay measurement reception and API retrieval successfully verified on 2026-12-20.

**Final verification (2026-12-27):** PASS on merged main (`cbc36af`) within the tested scope.


#### 3.2 US-IH-02 – Measurement Retrieval

**As a** user of the climate measurement system,

**I want** to retrieve the latest valid indoor humidity
measurement,

**So that** I can access the current available measurement
and its associated information.

**Associated Requirements**

FR-IH-10, FR-IH-12.

**Acceptance Criteria**

| **ID** | **Acceptance Criterion** |
|---|---|
| **AC-IH-02-01** | Given that a valid measurement has been accepted, when the latest measurement is requested through the GET endpoint, then the API returns HTTP 200 and the stored measurement. |
| **AC-IH-02-02** | Given that a valid measurement is stored, when it is retrieved, then its device ID, type, location, value, unit and timestamp correspond to the accepted measurement. |
| **AC-IH-02-03** | Given that a valid measurement is stored, when another valid measurement is accepted, then a subsequent GET request returns the measurement with the newest chronological timestamp. If both timestamps represent the same instant, the previously stored measurement remains unchanged. |
| **AC-IH-02-04** | Given that a valid measurement is stored, when a subsequent invalid measurement is rejected, then a GET request returns the previous valid measurement unchanged. |

The timestamp may be returned in a standardized format.
It must represent the accepted measurement time and
retain valid timezone information.

The latest measurement is determined by chronological
timestamp rather than request arrival order.

Timestamp comparisons account for timezone offsets.

This behaviour was implemented following the identification
of BUG-003 in correction commit `e2ff6fd`.

**Implementation Status:** Implemented on the correction branch.

**Verification Status:** Local confirmation and regression testing documented.

**Final verification (2026-12-27):** PASS on merged main; pre-merge peer approval not recorded.


#### 3.3 US-IH-03 – Missing Measurement Handling

**As a** user of the climate measurement system,

**I want** the system to handle unavailable humidity
measurements correctly,

**So that** missing measurement data is not mistaken
for an actual humidity reading.

**Associated Requirements**

FR-IH-13, FR-IH-16.

**Acceptance Criteria**

| **ID** | **Acceptance Criterion** |
|---|---|
| **AC-IH-03-01** | Given that no measurement is stored, when the GET endpoint is requested, then the API returns HTTP 404 with an understandable message. |
| **AC-IH-03-02** | Given that no measurement is stored, when the GET endpoint is requested, then the request does not cause an internal server error. |
| **AC-IH-03-03** | Given that the API reports that no measurement exists, when the dashboard retrieves humidity data, then the dashboard indicates that the measurement is unavailable without presenting an invented value. |
| **AC-IH-03-04** | Given that the humidity API cannot be reached or returns an unexpected error, when the dashboard attempts to retrieve measurement data, then the dashboard indicates that the request failed without presenting invented or stale data as a current measurement. |

**Implementation Status:** Implemented.

The backend handles requests when no measurement is stored.

The dashboard distinguishes missing measurements from connection
failures and clears previously displayed measurement information
when a request fails.

**Verification Status:** Verified locally through functional and
controlled dashboard integration testing.

**Final verification (2026-12-27):** BUG-002 correction PASS on merged main; pre-merge peer approval not recorded.

#### 3.4 US-IH-04 – Dashboard Monitoring

**As a** user of the climate measurement system,

**I want** indoor humidity measurements to be displayed
and updated automatically in the dashboard,

**So that** I can monitor indoor humidity without
manually requesting new measurement data.


**Associated Requirements**

| **Requirement Area** | **References** |
|---|---|
| Dashboard measurement presentation | FR-IH-14 |
| Automatic measurement refresh | FR-IH-15 |
| Missing measurements and failed requests | FR-IH-16 |

The detailed requirements are defined in the
[Requirements Specification](../requirements/Humidity_Requirements.md).


**Acceptance Criteria**

| **ID** | **Acceptance Criterion** |
|---|---|
| **AC-IH-04-01** | Given that a valid humidity measurement exists, when the dashboard retrieves it from the API, then the indoor humidity measurement area, value, unit and timestamp are displayed correctly. |
| **AC-IH-04-02** | Given that a valid humidity measurement with a newer chronological timestamp has been accepted, when the dashboard performs its next scheduled refresh, then the displayed information corresponds to the latest stored measurement. |
| **AC-IH-04-03** | Given that no humidity measurement is available, when the dashboard retrieves measurement data, then the missing measurement is presented in an understandable manner. |
| **AC-IH-04-04** | Given that the dashboard is running, when the agreed refresh interval has elapsed, then it requests updated humidity data without requiring manual user interaction. |

The shared dashboard uses an automatic refresh interval
of 30 seconds.

**Implementation Status:** Implemented.

**Verification Status:** Controlled local dashboard integration testing and live relay-to-dashboard verification successfully completed on 2026-12-20 for all three implemented measurement areas.

**Final verification (2026-12-27):** PASS on merged main (`cbc36af`) within the tested scope.

### 4. Requirements Coverage

The following table provides an overview of the
functional requirements associated with each user story.

A requirement may be associated with more than one
user story when it supports multiple aspects of the
system.

| **User Story** | **Functional Requirements** |
|---|---|
| **US-IH-01** | FR-IH-01 to FR-IH-09, FR-IH-11, FR-IH-12, FR-IH-17 to FR-IH-20 |
| **US-IH-02** | FR-IH-10, FR-IH-12 |
| **US-IH-03** | FR-IH-13, FR-IH-16 |
| **US-IH-04** | FR-IH-14, FR-IH-15, FR-IH-16 |

All 20 functional requirements are represented
within the four user stories.

This indicates requirements coverage at the planning
level. It does not mean that all requirements have
been implemented or verified.

Technical and project requirements will be followed up
through the corresponding tasks, code inspection,
documentation and project records.

Detailed test case coverage will be documented in
the Requirements Traceability Matrix (RTM).


### 5. Agile Planning

The feature and user stories provide the foundation
for planning the remaining work in Jira.

Each work item will be associated with an appropriate
responsibility and status.

The planning will distinguish between completed
development, completed verification and outstanding
integration activities.


#### 5.1 Status Definitions

| **Status** | **Meaning** |
|---|---|
| **To Do** | Work has not started. |
| **In Progress** | Work is currently being performed. |
| **In Review** | Work is awaiting or undergoing review. |
| **Blocked** | Work cannot proceed because of an unresolved dependency. |
| **Done** | The applicable completion criteria have been fulfilled. |

These are proposed status definitions. They will be
adapted to the workflow agreed by the group in Jira.


#### 5.2 Current Work Overview

| **Activity** | **Status** |
|---|---|
| Requirements documentation | Updated |
| Backend architecture | Implemented |
| Backend implementation | Implemented |
| Local functional testing | Executed |
| Defect correction | Locally verified |
| Version control | Local and remote |
| Formal test documentation | Updated with final evidence; peer review outstanding |
| Jira planning | Indoor humidity tracked; group-wide follow-up not fully established |
| Relay integration | Successfully verified |
| Dashboard integration | Controlled and live integration verified |
| Pull requests | Created |
| Peer review | Retrospective review of PR #4 completed; PRs #5–7 merged without recorded pre-merge peer approval |
| Integrated system verification | Three implemented measurement areas verified on merged main; indoor pressure outstanding |
| Examination presentation | Preparation undertaken; individual oral presentation not verified |

Repository write access has been established.

Local implementation and verification do not constitute
final acceptance of the integrated system.

The latest corrections passed post-merge verification on 2026-12-27. The recorded peer-review limitation remains. See the [final test report](../testing/Humidity_STR.md#81-final-post-merge-verification--2026-12-27).


### 6. Definition of Done

The indoor humidity feature can be considered complete
when the applicable examination requirements and
acceptance criteria have been fulfilled.

The following conditions apply:

- The module is implemented within the modular monolith.
- Valid humidity measurements can be received through
  the provided relay application.
- Invalid measurements are rejected and do not replace
  valid stored data.
- The chronologically latest valid measurement can be retrieved,
  regardless of measurement arrival order.
- Missing measurements are handled correctly.
- The dashboard displays accurate humidity information
  and updates automatically.
- Applicable test cases have been executed and documented.
- Relevant defects have been corrected or documented.
- Outstanding work and known limitations are documented.
- The implementation and documentation have been reviewed
  through the agreed pull request workflow.
- The work has been integrated into the shared application.
- The responsible group member can explain and demonstrate
  the implemented functionality.

These conditions define completion of the indoor humidity
feature and its contribution to the group examination.


### 7. References

#### 7.1 Project Documentation

[Indoor Humidity – Requirements Specification](../requirements/Humidity_Requirements.md)

Nackademin – Backend for Test Developers.

Gruppbaserad inlämningsuppgift:
Backend för ett klimatmätningssystem (IG/G).

Section 5 – Planning and Agile Ways of Working.


#### 7.2 QA Methodology

- Nackademin – Basic QA course material.
- Test documentation templates provided during Basic QA.
- [ISTQB Certified Tester Foundation Level Syllabus v4.0.1 (PDF)](https://istqb.org/wp-content/uploads/2024/11/ISTQB_CTFL_Syllabus_v4.0.1.pdf)

| **Section** | **Subject** |
|---|---|
| **1.4.4** | Traceability between the Test Basis and Testware |
| **4.5.1** | Collaborative User Story Writing |
| **4.5.2** | Acceptance Criteria |


### Approval and Sign-Off

| **Name** | **Role** | **Date** | **Signature** |
|---|---|---|---|
| Ricardo Fernandez | Author / Module Responsible | 2026-12-11 | RFDL |
| Pending | Peer Reviewer | Pending | Pending |


Documented: 2026-12-11.
Updated: 2026-12-20 (v1.2).
*//RFDL*
