# Software Test Summary Report (STR) by (RFDL)

## Examination 1 – MeasurementDevice – Inside Humidity

### 1. Document Information

| **Field** | **Information** |
|---|---|
| **Project** | MeasurementDevice – Group F |
| **Measurement Area** | Inside Humidity |
| **Version** | 1.1 |
| **Date** | 2026-12-20 |
| **Author** | Ricardo Fernandez (RFDL) |
| **Test Execution Dates** | 2026-12-10 and 2026-12-20 |
| **Branch** | `docs/final-verification` |
| **Status** | Local verification completed – Partial system verification |

### 2. Purpose

This report summarizes the testing activities, verification results,
identified defects and outstanding risks associated with the indoor
humidity module.

The report consolidates the initial functional verification and
subsequent integration, confirmation and regression testing.

Detailed execution results and requirement traceability are maintained
in the associated STC/STCR and RTM documents.

### 3. Testing Summary

Initial local functional testing was performed manually using Postman
on 2026-12-10.

Additional integration testing was performed on 2026-12-20 using
Postman, Google Chrome and the shared backend and dashboard.

Testing covered:

- Measurement reception and input validation.
- Equivalence partitioning and boundary value analysis.
- Measurement storage and retrieval.
- Preservation of valid measurement data.
- Chronological measurement ordering.
- Missing measurement handling.
- Dashboard presentation and automatic refresh.
- Connection failure handling and recovery.
- Shared operation of three implemented measurement areas.

Confirmation and regression testing were performed following the
implementation of defect corrections.

Detailed execution results are documented in the STC/STCR.

### 4. Verification Results

#### 4.1 Functional Requirements

| **Status** | **Requirements** |
|---|:---:|
| PASS | 13 |
| PASS – Retested | 6 |
| Partial | 1 |
| NOT RUN | 0 |
| **Total** | **20** |

According to the updated RTM, nineteen of the twenty functional
requirements have been successfully verified in the tested local
configurations.

Functional verification coverage is 95%.

Complete relay reception and retrieval verification remains outstanding.

The latest corrections require peer review and post-merge verification.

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
| **TC-20** | Relay integration | PARTIAL |
| **TC-21** | Dashboard presentation | PASS |
| **TC-22** | Automatic dashboard refresh | PASS |
| **TC-23** | Missing measurement handling | PASS |
| **TC-24** | Dashboard API failure handling | PASS – RETESTED |
| **TC-25** | Shared system verification | PARTIAL |

Controlled local integration testing demonstrated successful
operation of indoor humidity, indoor temperature and outdoor
temperature.

Complete system verification remains outstanding.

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
| Corrections awaiting final peer review and integration | 2 |

The original failed executions remain documented in the STC/STCR
to preserve defect traceability.

Successful local confirmation testing does not constitute formal
defect closure or final acceptance of the integrated system.

### 6. Outstanding Verification and Risks

| **Activity / Risk** | **Reference** | **Status** |
|---|---|---|
| Complete relay integration verification | **TC-20 / MD-25** | Partial |
| Dashboard post-merge verification | **TC-21–24 / MD-15–18** | Pending |
| Shared system verification | **TC-25 / MD-28** | Partial |
| Repository write permissions | **MD-26** | Resolved |
| Peer review of latest corrections | **MD-26 / MD-27** | Pending |
| Final post-merge regression testing | **STC/STCR** | Pending |
| Indoor pressure verification | **TC-25** | Not verified |

#### 6.1 Testing Limitations

- Measurement storage is maintained in memory and cleared when
  the application restarts.
- Performance and load testing were outside the defined scope.
- Concurrent repository access was not independently stress-tested.
- Dashboard failure handling was tested through HTTP 404 responses
  and controlled API disconnection.
- Other HTTP error responses were not independently tested.
- The latest corrections were verified in their respective local
  branch configurations.
- Complete relay-to-dashboard verification across all agreed
  measurement areas remains outstanding.

### 7. Exit Criteria Assessment

| **Criterion** | **Status** |
|---|---|
| Local functional testing completed. | Fulfilled |
| Valid and invalid measurements verified locally. | Fulfilled |
| Data preservation verified locally. | Fulfilled |
| Identified local defects corrected and retested. | Fulfilled |
| Requirements mapped to verification evidence. | Fulfilled |
| Relay and dashboard integration verified. | Partially Fulfilled |
| All mandatory functional requirements verified. | Not Fulfilled |
| Final integrated test results documented. | Partially Fulfilled |

The exit criteria defined in the Software Test Plan have been
partially satisfied.

The remaining criteria require completion of outstanding
integration and post-merge verification activities.

### 8. Conclusion

The indoor humidity module has successfully completed its initial
local functional verification and subsequent controlled integration
testing.

The API accepts valid measurements, rejects tested invalid input,
preserves valid measurement data and handles empty storage according
to the defined requirements.

The chronological ordering correction ensures that older measurements
do not replace newer stored measurements.

The dashboard successfully displayed measurements from three
implemented measurement areas during controlled local testing.

Missing measurements, connection failures and subsequent recovery
were verified in the tested dashboard configuration.

All three identified defects have implemented corrections and
documented local verification results.

Based on the available evidence, the indoor humidity module is
considered ready for final peer review and post-merge verification.

Final system acceptance remains dependent on the completion of
outstanding integration activities and examination requirements.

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

### 10. Approval and Sign-Off

The author confirms that this report accurately summarizes the
documented verification results, identified defects and known
outstanding activities.

This approval covers the documented local verification results
and does not constitute final system acceptance.

| **Name** | **Role** | **Date** | **Signature** |
|---|---|---|---|
| Ricardo Fernandez | Author / Tester | 2026-12-20 | RFDL |
| Pending | Peer Reviewer | Pending | Pending |

---

**MeasurementDevice – Group F | STR | RFDL | v1.1 | 2026-12-20**