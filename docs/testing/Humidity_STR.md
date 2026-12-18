# Software Test Summary Report (STR)

## Examination 1 – MeasurementDevice – Inside Humidity

### 1. Document Information

| **Field** | **Information** |
|---|---|
| **Project** | MeasurementDevice – Group F |
| **Measurement Area** | Inside Humidity |
| **Version** | 1.0 |
| **Date** | 2026-12-11 |
| **Author** | Ricardo Fernandez (RFDL) |
| **Test Execution Date** | 2026-12-10 |
| **Branch** | `feature/indoor-humidity` |
| **Status** | Interim report – Integration pending |

### 2. Purpose

This report summarizes the testing activities, verification results,
identified defects and outstanding risks associated with the indoor
humidity module.

The report represents the current verification status and will be
updated following integrated system testing.

### 3. Testing Summary

Local functional testing was performed manually using Postman.

Testing covered measurement reception, input validation, humidity
boundaries, storage, retrieval, error handling and preservation of
previously accepted measurements.

Confirmation and regression testing were performed following the
identification and correction of BUG-001.

Detailed execution results are documented in the STC/STCR.

### 4. Verification Results

#### 4.1 Functional Requirements

| **Status** | **Requirements** |
|---|:---:|
| PASS | 12 |
| PASS – Retested | 4 |
| Partial | 1 |
| NOT RUN | 3 |
| **Total** | **20** |

Sixteen of the twenty functional requirements have been verified
locally.

Local POST functionality has been verified. Actual relay reception
and the three dashboard-related requirements remain unverified.

#### 4.2 Requirements Traceability

| **Category** | **Identified** | **Mapped** |
|---|:---:|:---:|
| Functional Requirements | 20 | 20 |
| Technical Requirements | 9 | 9 |
| Project Requirements | 14 | 14 |
| **Total** | **43** | **43** |

All identified requirements have been mapped to applicable
verification activities or supporting evidence.

Traceability coverage does not constitute successful verification
of all requirements.

#### 4.3 Regression Testing

| **Result** | **Number of Tests** |
|---|:---:|
| Passed | 5 |
| Failed | 0 |
| **Total** | **5** |

All five local regression tests following the correction of
BUG-001 passed.

### 5. Defect Summary

| **Field** | **Information** |
|---|---|
| **Defect ID** | BUG-001 |
| **Jira Reference** | [MD-30](https://yh-team-otcu20z5.atlassian.net/browse/MD-30) |
| **Description** | Numerical strings incorrectly accepted as humidity values. |
| **Original Test Case** | TC-14B |
| **Original Verdict** | FAIL |
| **Correction Commit** | `795711d` |
| **Confirmation Test** | PASS |
| **Regression Testing** | 5 passed |
| **Status** | Corrected and verified locally |

No unresolved defects were identified during the final local
functional verification.

The original failure remains documented in the STC/STCR.

### 6. Outstanding Verification and Risks

| **Activity / Risk** | **Reference** | **Status** |
|---|---|---|
| Relay integration | **TC-20 / MD-25** | Pending |
| Dashboard presentation | **TC-21 / MD-16** | Pending |
| Automatic refresh | **TC-22 / MD-17** | Pending |
| Missing measurement handling | **TC-23 / MD-15** | Pending |
| Dashboard API failure handling | **TC-24 / MD-15** | Pending |
| Shared system verification | **TC-25 / MD-28** | Pending |
| Repository write permissions | **MD-26** | Blocked |
| Peer review | **MD-27** | Pending |

The outstanding integration activities prevent final acceptance
of the complete indoor humidity feature.

### 7. Exit Criteria Assessment

| **Criterion** | **Status** |
|---|---|
| Local functional testing completed. | Fulfilled |
| Valid and invalid measurements verified locally. | Fulfilled |
| Data preservation verified locally. | Fulfilled |
| Identified local defects corrected and retested. | Fulfilled |
| Requirements mapped to verification evidence. | Fulfilled |
| Relay and dashboard integration verified. | Not Fulfilled |
| All mandatory functional requirements verified. | Not Fulfilled |
| Final integrated test results documented. | Not Fulfilled |

The exit criteria defined in the Software Test Plan have not
yet been fully satisfied.

### 8. Conclusion

The indoor humidity module has successfully completed its initial
local functional verification.

The API accepts valid measurements, rejects tested invalid input,
preserves previously accepted measurement data and handles empty
storage according to the defined local requirements.

The identified numerical string validation defect has been
corrected and successfully retested.

Based on the available evidence, the module is considered ready
to proceed with integration and peer review.

Final acceptance remains dependent on successful relay integration,
dashboard verification, shared system testing and completion of
the outstanding examination requirements.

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

### 10. Approval and Sign-Off

The author confirms that this report accurately summarizes the
documented local verification results and known outstanding
activities.

This approval applies to the interim report and does not
constitute final system acceptance.

| **Name** | **Role** | **Date** | **Signature** |
|---|---|---|---|
| Ricardo Fernandez | Author / Tester | 2026-12-11 | RFDL |
| Pending | Peer Reviewer | Pending | Pending |

---

**MeasurementDevice – Group F | STR | RFDL | v1.0 | 2026-12-11**