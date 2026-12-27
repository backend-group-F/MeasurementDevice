# Software Test Summary Report (STR) by (RFDL)

## Examination 1 – MeasurementDevice – Inside Humidity

### 1. Document Information

| **Field** | **Information** |
|---|---|
| **Project** | MeasurementDevice – Group F |
| **Measurement Area** | Inside Humidity |
| **Version** | 1.3 |
| **Date** | 2026-12-27 |
| **Author** | Ricardo Fernandez (RFDL) |
| **Test Execution Dates** | 2026-12-10, 2026-12-18, 2026-12-20 and 2026-12-27 |
| **Branch** | `main` (tested revision `cbc36af`) |
| **Status** | Post-merge verification completed within the three implemented measurement areas; peer approval and full system acceptance outstanding |

### 2. Purpose

This report summarizes the testing activities, verification results,
identified defects and outstanding risks associated with the indoor
humidity module.

The report consolidates the initial functional verification and
subsequent integration, confirmation and regression testing.

Detailed execution results and requirement traceability are maintained
in the associated STC/STCR and RTM documents.

### 3. Testing Summary

Initial local functional testing was performed manually using Postman on 2026-12-10.

Additional integration, confirmation and regression testing was performed on 2026-12-20 using Postman, Google Chrome, Climate Relay and the shared backend and dashboard.

Testing covered:

- Measurement reception and input validation.
- Equivalence partitioning and boundary value analysis.
- Measurement storage and retrieval.
- Preservation of valid measurement data.
- Chronological measurement ordering.
- Missing measurement handling.
- Dashboard presentation and automatic refresh.
- Connection failure handling and recovery.
- Live indoor humidity relay integration.
- Simultaneous operation of three implemented measurement areas using actual sensor data.

Confirmation and regression testing were performed following the implementation of defect corrections on their respective development branches.

Live integration testing was performed on the synchronized main branch at commit `20d624a`.

Detailed execution results are documented in the STC/STCR.
### 4. Verification Results

#### 4.1 Functional Requirements

| **Status** | **Requirements** |
|---|:---:|
| PASS | 14 |
| PASS – Retested | 6 |
| Partial | 0 |
| NOT RUN | 0 |
| **Total** | **20** |

According to RTM v1.2, all twenty functional requirements have been successfully verified across the documented local and live integration configurations.

**Functional requirement verification: 100% (20/20).**

Complete indoor humidity relay reception, retrieval and dashboard presentation were verified on 2026-12-20.

The results represent cumulative verification evidence across the tested implementation revisions.

The latest corrections passed post-merge verification on 2026-12-27. Missing pre-merge peer approval and indoor pressure integration prevent full acceptance from being established.

#### 4.2 Requirements Traceability

| **Category** | **Identified** | **Mapped** |
|---|:---:|:---:|
| Functional Requirements | 20 | 20 |
| Technical Requirements | 9 | 9 |
| Project Requirements | 14 | 14 |
| **Total** | **43** | **43** |

All identified requirements have been mapped to applicable
verification activities or supporting evidence.

Requirements traceability coverage is 100%.

Traceability coverage does not constitute successful verification
of all requirements.

#### 4.3 Regression Testing

| **Defect** | **Passed** | **Failed** |
|---|:---:|:---:|
| BUG-001 | 5 | 0 |
| BUG-002 | 8 | 0 |
| BUG-003 | 6 | 0 |
| **Total** | **19** | **0** |

The documented regression results cover three separate correction
activities.

These results apply to the respective tested configurations and do
not replace final regression testing after integration.

#### 4.4 Integration Testing

| **Test Case** | **Description** | **Verdict** |
|---|---|---|
| **TC-20** | Relay integration | PASS |
| **TC-21** | Dashboard presentation | PASS |
| **TC-22** | Automatic dashboard refresh | PASS |
| **TC-23** | Missing measurement handling | PASS |
| **TC-24** | Dashboard API failure handling | PASS – RETESTED |
| **TC-25** | Shared system verification | PARTIAL |

Controlled local integration testing demonstrated successful operation of indoor humidity, indoor temperature and outdoor temperature.

Subsequent live integration testing on 2026-12-20 confirmed successful measurement reception, API retrieval and dashboard presentation using actual sensor data forwarded by Climate Relay.

| **Measurement Area** | **Live Measurement** | **Verdict** |
|---|---:|---|
| Indoor humidity | 30% | PASS |
| Indoor temperature | 23.5 °C | PASS |
| Outdoor temperature | 4 °C | PASS |
| Indoor pressure | Not available during testing | NOT RUN |

All three implemented measurement areas operated successfully within the verified scope.

The three implemented areas passed final post-merge verification on 2026-12-27. Complete shared system verification remains partial because indoor pressure has not been verified.

Detailed integration evidence is maintained in STC/STCR Sections 9.1 and 9.6.

### 5. Defect Summary

| **Defect ID** | **Description** | **Correction Commit** | **Status** |
|---|---|---|---|
| **BUG-001** | Numerical strings incorrectly accepted as humidity values. | `795711d` | Corrected and verified locally |
| **BUG-002** | Incorrect dashboard error indication and stale measurement display. | `c920938` | Corrected and verified locally |
| **BUG-003** | Older measurements overwrite newer measurements. | `e2ff6fd` | Corrected and verified locally |

#### 5.1 Defect Statistics

| **Metric** | **Total** |
|---|:---:|
| Identified defects | 3 |
| Implemented corrections | 3 |
| Locally verified corrections | 3 |
| Corrections merged and verified on main (without recorded pre-merge peer approval) | 2 |

The original failed executions remain documented in the STC/STCR
to preserve defect traceability.

Successful local confirmation testing does not constitute formal
defect closure or final acceptance of the integrated system.

### 6. Outstanding Verification and Risks

| **Activity / Risk** | **Reference** | **Status** |
|---|---|---|
| Indoor humidity relay integration | **TC-20 / MD-25** | Completed |
| Dashboard post-merge verification | **TC-21–24 / MD-15–18** | PASS (2026-12-27) |
| Shared system verification | **TC-25 / MD-28** | Partial |
| Repository write permissions | **MD-26** | Resolved |
| Review of teammate pull request | **MD-27 / PR #4** | Completed retrospectively |
| Timestamp ordering correction review | **MD-32 / PR #5** | Merged; no recorded pre-merge approval |
| Dashboard error handling correction review | **MD-31 / PR #6** | Merged; no recorded pre-merge approval |
| Final documentation review | **MD-22–24 / PR #7** | Merged; no recorded pre-merge approval |
| Final post-merge regression testing | **STC/STCR / MD-28** | 11/11 HTTP verification groups; 2/2 xUnit tests passed |
| Indoor pressure verification | **TC-25** | Not verified |

#### 6.1 Testing Limitations

- Measurement storage is maintained in memory and cleared when the application restarts.
- Performance, load and security testing were outside the verified scope.
- Concurrent repository access was not independently stress-tested.
- Dashboard failure handling was tested through HTTP 404 responses and controlled API disconnection.
- Other HTTP error responses were not independently tested.
- The latest corrections were verified in their respective local branch configurations.
- Live relay integration was verified on the shared main branch at commit `20d624a`.
- Indoor pressure was not included in the completed integration verification.
- The final merged-revision verification tested three modules; it did not cover indoor pressure or rerun every historical test individually.

### 7. Exit Criteria Assessment

| **Criterion** | **Status** |
|---|---|
| Local functional testing completed. | Fulfilled |
| Valid and invalid measurements verified locally. | Fulfilled |
| Data preservation verified locally. | Fulfilled |
| Identified local defects corrected and retested. | Fulfilled |
| Requirements mapped to verification evidence. | Fulfilled |
| Relay and dashboard integration verified. | Partially Fulfilled |
| All mandatory functional requirements verified. | Fulfilled across tested revisions |
| Final integrated test results documented. | Partially Fulfilled |

All twenty indoor humidity functional requirements have been successfully verified across the documented test configurations.

Indoor humidity relay and dashboard integration have been successfully verified. Shared integration testing also confirmed successful operation of indoor temperature and outdoor temperature.

The overall exit criteria defined in the Software Test Plan remain partially satisfied.

The latest corrections are merged and verified within scope. The pre-merge peer-review requirement is not fulfilled by that verification.

Complete group-wide system acceptance also requires verification of indoor pressure.

### 8. Conclusion

The indoor humidity module has successfully completed its planned functional, confirmation, regression and live relay integration testing within the verified scope.

The API accepts valid measurements, rejects tested invalid input, preserves valid measurement data and handles empty storage according to the defined requirements.

The chronological ordering correction was successfully verified locally, confirming that older or equally timestamped measurements do not replace newer or previously stored measurements.

Live integration testing performed on 2026-12-20 confirmed successful communication between Climate Relay, the shared backend and the dashboard for three implemented measurement areas.

Missing measurements, connection failures and subsequent recovery were successfully verified in the dashboard correction branch.

The consolidated verification results are:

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

Based on the documented evidence, the indoor humidity module passed final verification within the implemented scope on merged main. Group-wide acceptance and required peer review remain outstanding.

Final system acceptance remains dependent on the completion of outstanding integration activities and examination requirements.

#### 8.1 Final Post-Merge Verification – 2026-12-27

The API build succeeded and **2/2 xUnit tests** passed (0 failed, 0 skipped). **11/11 separate HTTP verification groups** passed on merged main (`cbc36af`), including mandatory fields, humidity validation, data preservation, boundaries, chronological ordering and separate operation of the temperature modules. The dashboard changed from connected readings to Connection error during shutdown, Waiting for sensor data after restart, then Connected when relay data arrived. All three GET requests returned HTTP 200.

| **Measurement Area** | **Final relay-supplied value** | **Verdict** |
|---|---:|---|
| Indoor humidity | 37% | PASS |
| Indoor temperature | 23.5 °C | PASS |
| Outdoor temperature | 5.5 °C | PASS |
| Indoor pressure | Not available | NOT RUN |

See the [detailed execution results and evidence](Humidity_STC_STCR.md#102-final-post-merge-verification--2026-12-27). The historical 20/20 functional requirements, 43/43 traceability mappings and 19/19 regression cases are cumulative; the final 11 groups are a separate verification run. The verified scope passed; shared system verification remains PARTIAL (3/4). PRs #5–7 were merged without recorded pre-merge peer approval. No formal examination grade or oral presentation is certified by this report.

### 9. References

- Examination 1 – Backend for a Climate Measurement System,
  Nackademin, Hans.
- [Humidity Requirements](../requirements/Humidity_Requirements.md)
- [Humidity Features and User Stories](../planning/Humidity_Features_User_Stories.md)
- [Software Test Plan](Humidity_STP.md)
- [Software Test Cases and Results](Humidity_STC_STCR.md)
- [Requirements Traceability Matrix](Humidity_RTM.md)
- [Jira – Indoor Humidity Monitoring](https://yh-team-otcu20z5.atlassian.net/browse/MD-1)
- [Jira – BUG-001](https://yh-team-otcu20z5.atlassian.net/browse/MD-30)
- [GitHub – MeasurementDevice Repository](https://github.com/backend-group-F/MeasurementDevice)
- [Jira – Climate Relay Integration (MD-25)](https://yh-team-otcu20z5.atlassian.net/browse/MD-25)
- [Jira – Peer Review (MD-27)](https://yh-team-otcu20z5.atlassian.net/browse/MD-27)
- [Jira – Integrated System Verification (MD-28)](https://yh-team-otcu20z5.atlassian.net/browse/MD-28)
- [Jira – BUG-002 (MD-31)](https://yh-team-otcu20z5.atlassian.net/browse/MD-31)
- [Jira – BUG-003 (MD-32)](https://yh-team-otcu20z5.atlassian.net/browse/MD-32)
- [GitHub – Retrospective Peer Review, PR #4](https://github.com/backend-group-F/MeasurementDevice/pull/4)
- [GitHub – Timestamp Ordering Correction, PR #5](https://github.com/backend-group-F/MeasurementDevice/pull/5)
- [GitHub – Dashboard Error Handling Correction, PR #6](https://github.com/backend-group-F/MeasurementDevice/pull/6)
- [GitHub – Final Verification Documentation, PR #7](https://github.com/backend-group-F/MeasurementDevice/pull/7)

### 10. Approval and Sign-Off

The author confirms that this report accurately summarizes the documented verification results, identified defects, integration evidence and known outstanding activities.

This approval covers the completed functional, confirmation, regression and live integration testing within the documented scope and tested implementation revisions.

Outstanding peer reviews and indoor pressure integration are excluded from the historical author approval. Final merged-revision results are recorded separately in Section 8.1.

This approval does not constitute final system acceptance.

| **Name** | **Role** | **Date** | **Signature** |
|---|---|---|---|
| Ricardo Fernandez | Author / Tester | 2026-12-20 | RFDL |
| Pending | Peer Reviewer | Pending | Pending |

---

**MeasurementDevice – Group F | STR | RFDL | v1.2 | 2026-12-20**