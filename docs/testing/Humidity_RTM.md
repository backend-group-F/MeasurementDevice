# Requirements Traceability Matrix (RTM) by (RFDL)

## Examination 1 – MeasurementDevice – Inside Humidity

### 1. Document Information

| **Field** | **Information** |
|---|---|
| **Project** | MeasurementDevice – Group F |
| **Measurement Area** | Inside Humidity |
| **Version** | 1.3 |
| **Date** | 2026-12-27 |
| **Author** | Ricardo Fernandez (RFDL) |
| **Branch** | `main` (tested revision `cbc36af`) |
| **Status** | Post-merge verification completed within the three implemented measurement areas; peer approval and full system acceptance outstanding |
| **Jira Feature** | [MD-1 – F-IH-01](https://yh-team-otcu20z5.atlassian.net/browse/MD-1) |

### 2. Purpose

The purpose of this Requirements Traceability Matrix is to establish traceability between the requirements, user stories, acceptance criteria, verification activities and recorded test results for the indoor humidity module.

The matrix provides an overview of verified functionality, outstanding verification activities and identified deviations.

Detailed test procedures and execution results are maintained in the associated STC/STCR document.

### 3. Traceability Structure

The following structure is used to establish traceability:

**Requirement → User Story → Acceptance Criteria → Test Case → Test Result**

Technical and project requirements are traced to implementation evidence, documentation, Git commits or Jira work items where functional test cases are not applicable.

#### 3.1 Identifier Conventions

| **Identifier** | **Meaning** |
|---|---|
| **FR-IH** | Functional Requirement – Inside Humidity |
| **TR-IH** | Technical Requirement – Inside Humidity |
| **PR-IH** | Project Requirement – Inside Humidity |
| **US-IH** | User Story – Inside Humidity |
| **AC-IH** | Acceptance Criterion – Inside Humidity |
| **TC** | Test Case |
| **RT** | Regression Test |
| **BUG** | Identified Defect |
| **MD** | MeasurementDevice Jira Work Item |

#### 3.2 Verification Status

| **Status** | **Definition** |
|---|---|
| **PASS** | Requirement verified through successful testing. |
| **PASS – Retested** | Initial failure corrected and successfully retested. |
| **Verified Locally** | Implementation or supporting evidence established locally. |
| **Completed** | Applicable project activity completed. |
| **Partial** | Some verification activities completed; additional work remains. |
| **Pending** | Required implementation or verification remains outstanding. |
| **NOT RUN** | Planned test has not been executed. |
| **BLOCKED** | A dependency prevents completion of the activity. |

A local PASS does not establish successful integration with the complete climate measurement system.

### 4. User Story and Jira Mapping

| **User Story** | **Description** | **Jira Reference** |
|---|---|---|
| **US-IH-01** | Measurement Validation | [MD-2](https://yh-team-otcu20z5.atlassian.net/browse/MD-2) |
| **US-IH-02** | Measurement Retrieval | [MD-3](https://yh-team-otcu20z5.atlassian.net/browse/MD-3) |
| **US-IH-03** | Missing Measurement Handling | [MD-4](https://yh-team-otcu20z5.atlassian.net/browse/MD-4) |
| **US-IH-04** | Dashboard Monitoring | [MD-5](https://yh-team-otcu20z5.atlassian.net/browse/MD-5) |

All four user stories belong to feature F-IH-01, represented by Jira work item MD-1.

### 5. Functional Requirements Traceability

#### 5.1 Measurement Reception and Validation

| **Requirement** | **Description** | **Acceptance Criteria** | **Test Evidence** | **Status** |
|---|---|---|---|---|
| **FR-IH-01** | Receive measurements through POST. | AC-IH-01-03 | TC-02; TC-20 | PASS |
| **FR-IH-02** | Require all mandatory measurement fields. | AC-IH-01-04 | TC-08; TC-12C; TC-17A–D | PASS |
| **FR-IH-03** | Reject empty or whitespace-only device IDs. | AC-IH-01-05 | TC-12A–C | PASS |
| **FR-IH-04** | Require a valid, finite numerical value. | AC-IH-01-06 | TC-08; TC-14A–B; TC-18A–C; RT-01–05 | PASS – Retested |
| **FR-IH-05** | Accept humidity within 0–100%, including boundaries. | AC-IH-01-03 | TC-02; TC-04; TC-05 | PASS |
| **FR-IH-06** | Reject humidity outside the permitted interval. | AC-IH-01-01; AC-IH-01-02 | TC-06; TC-07 | PASS |
| **FR-IH-07** | Require the correct measurement unit. | AC-IH-01-07 | TC-11; TC-17C | PASS |
| **FR-IH-08** | Require a valid measurement timestamp. | AC-IH-01-08 | TC-10; TC-17D | PASS |
| **FR-IH-09** | Require explicit timezone information. | AC-IH-01-09 | TC-09 | PASS |
| **FR-IH-17** | Require measurement type humidity. | AC-IH-01-10 | TC-13A; TC-17A | PASS |
| **FR-IH-18** | Require measurement location inside. | AC-IH-01-11 | TC-13B; TC-17B | PASS |
| **FR-IH-19** | Require a JSON number rather than a numerical string. | AC-IH-01-06 | TC-14B; BUG-001 confirmation test; RT-01–05 | PASS – Retested |
| **FR-IH-20** | Reject malformed or missing measurement bodies. | AC-IH-01-12 | TC-15; TC-19A–C | PASS |

**Associated user story:** US-IH-01.

**Jira reference:** MD-2.

FR-IH-01 has been successfully verified through controlled POST requests and live Climate Relay integration.

Complete indoor humidity measurement reception, retrieval and dashboard presentation were verified on 2026-12-20 using the shared main branch at commit `20d624a`.

Detailed execution evidence is maintained in STC/STCR Section 9.1.

#### 5.2 Measurement Retrieval and Data Preservation

| **Requirement** | **Description** | **Acceptance Criteria** | **Test Evidence** | **Status** |
|---|---|---|---|---|
| **FR-IH-10** | Retrieve the latest valid measurement according to its timestamp. | AC-IH-02-01–03 | TC-02; TC-03; BUG-003 confirmation test; RT-14–19 | PASS – Retested |
| **FR-IH-11** | Return understandable errors for invalid input. | AC-IH-01-12; AC-IH-01-13 | TC-06–15; TC-17–19 | PASS – Retested |
| **FR-IH-12** | Preserve the latest valid measurement after rejection. | AC-IH-01-14; AC-IH-02-04 | TC-16; negative test GET checks; BUG-001 confirmation test; RT-18 | PASS – Retested |

**Associated user stories:** US-IH-01 and US-IH-02.

**Jira references:** MD-2 and MD-3.

TC-16 represents a cross-cutting verification condition supported by the GET requests performed after invalid measurement submissions.

Following the correction of BUG-003, measurement timestamps determine chronological ordering rather than request arrival order. The corrected behaviour was verified locally on the correction branch. The associated acceptance criteria must reflect this interpretation.

#### 5.3 Missing Measurement Handling

| **Requirement** | **Description** | **Acceptance Criteria** | **Test Evidence** | **Status** |
|---|---|---|---|---|
| **FR-IH-13** | Handle empty storage without an internal server error. | AC-IH-03-01; AC-IH-03-02 | TC-01 | PASS |

**Associated user story:** US-IH-03.

**Jira reference:** MD-4.

#### 5.4 Dashboard Integration

| **Requirement** | **Description** | **Acceptance Criteria** | **Test Evidence** | **Status** |
|---|---|---|---|---|
| **FR-IH-14** | Display measurement area, value, unit and timestamp. | AC-IH-04-01 | TC-20; TC-21; RT-07; TC-25 | PASS |
| **FR-IH-15** | Automatically refresh measurement data. | AC-IH-04-02; AC-IH-04-04 | TC-20; TC-22; RT-10; RT-12 | PASS |
| **FR-IH-16** | Handle missing measurements and failed requests without invented values. | AC-IH-03-03; AC-IH-03-04; AC-IH-04-03 | TC-23; TC-24; BUG-002 confirmation test; RT-06; RT-11 | PASS – Retested |

**Associated user stories:** US-IH-03 and US-IH-04.

**Jira references:** MD-4 and MD-5.

Dashboard functionality was verified through controlled local testing and live relay integration on 2026-12-20.

All three implemented measurement areas successfully displayed actual sensor measurements on the shared dashboard.

The dashboard correction passed post-merge verification on 2026-12-27. Pre-merge peer approval was not recorded. Complete shared system verification remains partial because indoor pressure has not been verified.

### 6. Technical Requirements Traceability

Technical requirements are verified through implementation inspection, successful local execution and applicable integration testing.

| **Requirement** | **Description** | **Verification Evidence** | **Status** |
|---|---|---|---|
| **TR-IH-01** | Implement using C# and ASP.NET Core. | Successful local build and execution. | Verified Locally |
| **TR-IH-02** | Follow a modular monolith architecture. | InsideHumidityModule structure; MD-23. | Partial |
| **TR-IH-03** | Separate request and response models. | Commits `14db8c3`, `795711d`; MD-6. | Verified Locally |
| **TR-IH-04** | Implement HTTP endpoints. | Commit `b89873c`; MD-8, MD-11; API tests. | Verified Locally |
| **TR-IH-05** | Implement service and validation logic. | Commit `011b3ab`; MD-7; validation tests. | Verified Locally |
| **TR-IH-06** | Implement repository and measurement storage. | Commits `b852c93`, `e2ff6fd`; MD-10; BUG-003 confirmation and regression tests. | Verified Locally |
| **TR-IH-07** | Register dependencies using dependency injection. | Commit `4a150ae`; successful local execution. | Verified Locally |
| **TR-IH-08** | Integrate the supplied relay application. | TC-20; TC-25; MD-25; live integration on commit `20d624a`. | Completed |
| **TR-IH-09** | Retrieve dashboard data from the group API. | TC-20–25; RT-06–13; MD-16–18. | Verified Locally |

The local implementation evidence is supplemented by final merged-scope verification on 2026-12-27. Peer review remains an outstanding process requirement.

### 7. Project Requirements Traceability

Project requirements are verified through repository history, Jira planning, documentation and examination activities.

| **Requirement** | **Description** | **Verification Evidence** | **Status** |
|---|---|---|---|
| **PR-IH-01** | Use the shared Git repository. | Shared MeasurementDevice repository; successful remote pushes. | Completed |
| **PR-IH-02** | Work in a dedicated feature branch. | `feature/indoor-humidity`; dedicated correction branches. | Completed |
| **PR-IH-03** | Maintain descriptive commits. | Local and remote Git commit history. | Completed |
| **PR-IH-04** | Create at least one pull request. | MD-26; correction pull requests. | Completed |
| **PR-IH-05** | Review another student's pull request. | MD-27; retrospective review and approval of PR #4. | Completed |
| **PR-IH-06** | Merge changes through peer-reviewed pull requests. | PRs #5–7 merged without recorded pre-merge peer approval; PR #4 reviewed retrospectively after merging. | Partial |
| **PR-IH-07** | Maintain agile planning and follow-up. | Jira project MD; MD-21. | Partial |
| **PR-IH-08** | Define verifiable acceptance criteria. | Four user stories and 26 acceptance criteria; MD-2–5. | Completed |
| **PR-IH-09** | Maintain assigned responsibilities and current status. | Indoor humidity Jira work items. | Completed |
| **PR-IH-10** | Document and execute required test cases. | STC/STCR v1.3; functional, confirmation, regression and final three-module integration tests. | Completed within assigned scope |
| **PR-IH-11** | Maintain documentation in the docs directory. | Requirements, planning and testing documents. | Completed |
| **PR-IH-12** | Maintain required README documentation. | MD-24; updated shared and module README; other members' AI disclosures not confirmed. | Partial |
| **PR-IH-13** | Explain and demonstrate the implemented functionality. | MD-29. | Pending |
| **PR-IH-14** | Submit the public group repository. | Examination submission. | Pending |

The project requirement statuses reflect the indoor humidity module's contribution to the shared examination.

Completion of individual activities does not establish completion of the corresponding group-wide requirements.

### 8. Defect Traceability

| **Field** | **Reference** |
|---|---|
| **Defect ID** | BUG-001 |
| **Jira Reference** | [MD-30](https://yh-team-otcu20z5.atlassian.net/browse/MD-30) |
| **Affected Requirements** | FR-IH-04; FR-IH-11; FR-IH-12; FR-IH-19 |
| **User Story** | US-IH-01 |
| **Acceptance Criteria** | AC-IH-01-06; AC-IH-01-14 |
| **Original Test Case** | TC-14B |
| **Original Verdict** | FAIL |
| **Correction Commit** | `795711d` |
| **Confirmation Test** | PASS |
| **Regression Tests** | RT-01–05 |
| **Regression Result** | 5 passed |
| **Current Status** | Corrected and verified locally |

The original failed execution remains documented in the STC/STCR.

The successful confirmation test does not replace or remove the original failure from the execution history.

#### 8.1 Additional Defect Traceability

| **Field** | **BUG-002** | **BUG-003** |
|---|---|---|
| **Description** | Dashboard error handling and stale measurement display. | Incorrect chronological measurement ordering. |
| **Affected Requirements** | FR-IH-16 | FR-IH-10 |
| **User Story** | US-IH-03 | US-IH-02 |
| **Acceptance Criteria** | AC-IH-03-04 | AC-IH-02-03 |
| **Verification Evidence** | TC-24; STC/STCR Section 7.3 | STC/STCR Section 7.4 |
| **Correction Commit** | `c920938` | `e2ff6fd` |
| **Confirmation Test** | PASS | PASS |
| **Regression Tests** | RT-06–13 | RT-14–19 |
| **Regression Result** | 8 passed | 6 passed |
| **Current Status** | Corrected and verified locally | Corrected and verified locally |

Both corrections were merged and passed final verification on 2026-12-27. Pre-merge peer approval was not recorded.

### 9. Traceability Summary

#### 9.1 Requirement Coverage

| **Requirement Category** | **Identified** | **Mapped** |
|---|---|---|
| **Functional Requirements** | 20 | 20 |
| **Technical Requirements** | 9 | 9 |
| **Project Requirements** | 14 | 14 |
| **Total** | **43** | **43** |

All identified requirements have been mapped to applicable verification activities or supporting evidence.

Traceability coverage is 100%. This indicates that every identified requirement has a corresponding verification reference, not that every requirement has been successfully verified.

#### 9.2 Functional Verification Status

| **Status** | **Requirements** |
|---|:---:|
| **PASS** | 14 |
| **PASS – Retested** | 6 |
| **Partial** | 0 |
| **NOT RUN** | 0 |
| **Total** | **20** |

All 20 identified functional requirements have been successfully verified across the documented local and live integration configurations.

**Functional requirement verification: 100% (20/20).**

Complete indoor humidity relay integration was verified on 2026-12-20 using the shared main branch at commit `20d624a`.

The verification results represent cumulative evidence obtained across the tested implementation revisions and correction branches.

This does not establish that all requirements have been verified against a single final merged revision.

On 2026-12-27, 11/11 final verification groups and 2/2 existing xUnit tests passed on merged main (`cbc36af`). This supplements the historical traceability totals without claiming every original test was rerun. See [STC/STCR Section 10.2](Humidity_STC_STCR.md#102-final-post-merge-verification--2026-12-27). Peer approval and full system acceptance remain outstanding.

#### 9.3 Outstanding Dependencies

| **Dependency** | **Reference** |
|---|---|
| Missing pre-merge peer approval for merged timestamp ordering correction | MD-32; PR #5 |
| Missing pre-merge peer approval for merged dashboard correction | MD-31; PR #6 |
| Missing pre-merge peer approval for merged documentation | MD-22–24; PR #7 |
| Indoor pressure integration and complete shared system verification | MD-28 |
| Final group README and AI disclosure confirmation | MD-24 |
| Examination presentation | MD-29 |
| Final examination submission | Group submission |

Indoor humidity relay integration and the retrospective review of a teammate's pull request have been completed.

These completed activities are no longer considered outstanding dependencies.

### 10. Maintenance

The Requirements Traceability Matrix must be updated when:

- Requirements or acceptance criteria change.
- Additional tests are designed or executed.
- Defects are identified, corrected or retested.
- Integration and peer review activities are completed.
- The final examination verification status is established.

Verification statuses must reflect actual evidence. Planned or blocked activities must not be reported as successfully completed.

### 11. References

- Examination 1 – Backend for a Climate Measurement System, Nackademin, Hans.
- Basic QA – Requirements Traceability, Nackademin, Jennifer Shen.
- [ISTQB CTFL Syllabus v4.0.1](https://istqb.org/wp-content/uploads/2024/11/ISTQB_CTFL_Syllabus_v4.0.1.pdf), Section 1.4.4 – Traceability between the Test Basis and Testware.
- [Humidity Requirements](../requirements/Humidity_Requirements.md)
- [Humidity Features and User Stories](../planning/Humidity_Features_User_Stories.md)
- [Humidity Software Test Plan](Humidity_STP.md)
- [Humidity Software Test Cases and Results](Humidity_STC_STCR.md)
- [Jira – Indoor Humidity Monitoring](https://yh-team-otcu20z5.atlassian.net/browse/MD-1)
- [Jira – Climate Relay Integration (MD-25)](https://yh-team-otcu20z5.atlassian.net/browse/MD-25)
- [Jira – Integrated System Verification (MD-28)](https://yh-team-otcu20z5.atlassian.net/browse/MD-28)
- [GitHub – Retrospective Peer Review, PR #4](https://github.com/backend-group-F/MeasurementDevice/pull/4)
- [GitHub – Timestamp Ordering Correction, PR #5](https://github.com/backend-group-F/MeasurementDevice/pull/5)
- [GitHub – Dashboard Error Handling Correction, PR #6](https://github.com/backend-group-F/MeasurementDevice/pull/6)
- [GitHub – Final Verification Documentation, PR #7](https://github.com/backend-group-F/MeasurementDevice/pull/7)

### 12. Approval and Sign-Off

The author confirms that the traceability references reflect the documented requirements, verification evidence and current project status.

This approval covers the documented traceability of all 43 identified requirements and the successful verification of all 20 functional requirements across the tested implementation revisions.

The approval includes completed local testing, confirmation testing, regression testing and live integration verification.

Outstanding peer reviews, indoor pressure integration and group-wide acceptance are excluded from the historical author approval.

| **Name** | **Role** | **Date** | **Signature** |
|---|---|---|---|
| Ricardo Fernandez | Author / Tester | 2026-12-20 | RFDL |
| Pending | Peer Reviewer | Pending | Pending |

---

**MeasurementDevice – Group F | RTM | RFDL | v1.2 | 2026-12-20**