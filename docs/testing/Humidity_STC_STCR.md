# Software Test Cases and Results (STC/STCR) by (RFDL)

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
| **Status** | Local testing completed – Integration pending |
| **Jira Reference** | [MD-22 – Formal QA Documentation](https://yh-team-otcu20z5.atlassian.net/browse/MD-22) |

### 2. Purpose

This document defines the test cases and records the actual execution results for the indoor humidity module.

Testing verifies the functional requirements and acceptance criteria associated with measurement reception, validation, storage, retrieval and presentation.

Initial local functional testing was performed on 2026-12-10 using Postman. The results are documented retrospectively on 2026-12-11.

Pending integration tests are included separately and must not be interpreted as completed verification.

### 3. Test Environment

| **Component** | **Configuration** |
|---|---|
| **Operating System** | Windows |
| **Framework** | ASP.NET Core / .NET 11 |
| **SDK** | 11.0.101 |
| **Test Tool** | Postman |
| **Base URL** | `https://localhost:8000` |
| **Endpoint** | `/api/measurements/indoor/humidity` |
| **HTTP Methods** | POST and GET |
| **Storage** | In-memory repository |
| **Correction Commit** | `795711d` |

The environment represents the locally tested configuration before integration with the shared backend.

### 4. Test Design

#### 4.1 Equivalence Partitioning

Equivalence partitioning is used to identify representative groups of valid and invalid input.

| **Input** | **Valid Partition** | **Invalid Partition** |
|---|---|---|
| **Device ID** | Non-empty identifier | Missing, empty or whitespace-only |
| **Measurement Type** | `humidity` | Incorrect or missing type |
| **Location** | `inside` | Incorrect or missing location |
| **Value** | Finite JSON number within 0–100 | Missing, null, non-numeric or out-of-range value |
| **Unit** | `%` | Incorrect or missing unit |
| **Timestamp** | Valid date and time with timezone | Missing, invalid or timezone-free timestamp |
| **Request Body** | Valid JSON measurement object | Malformed, empty or null body |

#### 4.2 Boundary Value Analysis

The permitted humidity interval is 0–100%, including both boundaries.

| **Test Value** | **Classification** | **Expected Result** |
|---|---|---|
| -0.1 | Immediately below lower boundary | Rejected |
| 0 | Lower boundary | Accepted |
| 55.5 | Representative valid value | Accepted |
| 100 | Upper boundary | Accepted |
| 100.1 | Immediately above upper boundary | Rejected |

The selected values verify both boundaries and representative values immediately outside the permitted interval.

#### 4.3 Additional Test Conditions

Additional tests verify:

- Malformed JSON and missing request bodies.
- Numerical strings and non-finite numerical values.
- Preservation of the latest valid measurement.
- Retrieval when no measurement has been stored.
- Confirmation and regression testing following defect correction.

### 5. Common Test Preconditions and Procedures

#### 5.1 Standard Test Data

Unless otherwise specified, tests use the following representative valid measurement:

| **Field** | **Value** |
|---|---|
| **deviceId** | `humidity-inside-01` |
| **type** | `humidity` |
| **location** | `inside` |
| **value** | `55.5` |
| **unit** | `%` |
| **timestamp** | `2026-12-10 18:30 +01:00` |

Individual test cases specify deviations from this payload.

The timestamp may vary between executions. Returned timestamps are compared according to the represented date, time and timezone rather than identical formatting.

#### 5.2 General Preconditions

- The backend application is running locally.
- Postman is available.
- Requests target the documented indoor humidity endpoint.
- JSON requests use the appropriate content type.
- The application state is known before execution.

#### 5.3 Procedure A – Valid Measurement

1. Prepare an otherwise valid measurement using the specified test data.
2. Submit the measurement through POST.
3. Verify the HTTP status code and response.
4. Submit a GET request to the same endpoint.
5. Verify that the retrieved measurement corresponds to the accepted data.

**Expected result:** POST returns HTTP 200. GET returns HTTP 200 and the accepted measurement.

#### 5.4 Procedure B – Invalid Measurement

1. Establish or identify the latest stored valid measurement.
2. Submit a GET request to confirm the baseline where necessary.
3. Prepare the invalid measurement specified by the test case.
4. Submit the measurement through POST.
5. Verify the HTTP status code and error response.
6. Submit a GET request.
7. Verify that the previously stored valid measurement remains unchanged.

**Expected result:** POST returns HTTP 400 with an understandable error response. GET returns HTTP 200 and the previously stored valid measurement.

#### 5.5 Procedure C – Empty Storage

1. Restart the backend application.
2. Ensure that no new measurement has been submitted.
3. Submit a GET request.
4. Verify the HTTP status code and response.

**Expected result:** HTTP 404 with an understandable message and no internal server error.

#### 5.6 Procedure D – Measurement Retrieval

1. Submit a valid measurement through POST.
2. Verify that the measurement has been accepted.
3. Submit a GET request.
4. Compare all returned measurement fields with the submitted data.

**Expected result:** HTTP 200 and the correct device ID, measurement type, location, value, unit and timestamp.

### 6. Functional Test Cases and Execution Results

All executed tests in this section were performed locally on 2026-12-10.

#### 6.1 Measurement Reception and Retrieval

| **ID** | **Test Case / Purpose** | **Test Data / Procedure** | **Expected Result** | **Actual Result** | **Verdict** |
|---|---|---|---|---|---|
| **TC-01** | Retrieve measurement from empty storage. | Procedure C | GET 404; understandable message. | GET 404. No indoor humidity measurement found. | **PASS** |
| **TC-02** | Accept a valid humidity measurement. | Procedure A; value `55.5` | POST 200; measurement accepted. | POST 200; measurement accepted. | **PASS** |
| **TC-03** | Retrieve the accepted measurement. | Procedure D; measurement from TC-02 | GET 200; all measurement fields correct. | GET 200; submitted measurement retrieved correctly. | **PASS** |

**Associated user story:** US-IH-02 – Measurement Retrieval.

**Jira reference:** MD-3.

#### 6.2 Humidity Boundary Validation

| **ID** | **Test Case / Purpose** | **Test Data / Procedure** | **Expected Result** | **Actual Result** | **Verdict** |
|---|---|---|---|---|---|
| **TC-04** | Accept the lower boundary. | Procedure A; value `0` | POST 200; value accepted and retrievable. | POST 200; retrieval of zero also verified during regression testing. | **PASS** |
| **TC-05** | Accept the upper boundary. | Procedure A; value `100` | POST 200; GET returns 100%. | POST 200; GET returned 100%. | **PASS** |
| **TC-06** | Reject values below the permitted interval. | Procedure B; value `-0.1` | POST 400; stored data unchanged. | POST 400; previously stored measurement preserved during final retest. | **PASS** |
| **TC-07** | Reject values above the permitted interval. | Procedure B; value `100.1` | POST 400; stored data unchanged. | POST 400; GET 200 returned the previous value of 100%. | **PASS** |

Expected validation message for values outside the permitted interval:

> Humidity must be between 0 and 100 percent.

**Associated requirements:** FR-IH-05 and FR-IH-06.

**Associated user story:** US-IH-01 – Measurement Validation.

#### 6.3 Value, Timestamp and Unit Validation

| **ID** | **Test Case / Purpose** | **Test Data / Procedure** | **Expected Result** | **Actual Result** | **Verdict** |
|---|---|---|---|---|---|
| **TC-08** | Reject missing measurement value. | Procedure B; omit `value` | POST 400; stored data unchanged. | POST 400; GET 200 returned previous measurement. | **PASS** |
| **TC-09** | Reject timestamp without timezone. | Procedure B; `2026-12-10 19:00` | POST 400; stored data unchanged. | POST 400; GET 200 returned previous measurement. | **PASS** |
| **TC-10** | Reject an invalid calendar date. | Procedure B; `2026-02-30 19:05 +01:00` | POST 400; stored data unchanged. | POST 400; GET 200 returned previous measurement. | **PASS** |
| **TC-11** | Reject an incorrect measurement unit. | Procedure B; unit `°C` | POST 400; stored data unchanged. | POST 400; GET 200 returned previous measurement. | **PASS** |

**Associated requirements:** FR-IH-04, FR-IH-07, FR-IH-08 and FR-IH-09.

#### 6.4 Device Identification Validation

| **ID** | **Test Case / Purpose** | **Test Data / Procedure** | **Expected Result** | **Actual Result** | **Verdict** |
|---|---|---|---|---|---|
| **TC-12A** | Reject an empty device ID. | Procedure B; empty string | POST 400; stored data unchanged. | POST 400; GET 200 returned previous measurement. | **PASS** |
| **TC-12B** | Reject a whitespace-only device ID. | Procedure B; spaces only | POST 400; stored data unchanged. | POST 400; GET 200 returned previous measurement. | **PASS** |
| **TC-12C** | Reject a missing device ID. | Procedure B; omit `deviceId` | POST 400; stored data unchanged. | POST 400; GET 200 returned previous measurement. | **PASS** |

Expected validation message:

> Device ID is required.

**Associated requirements:** FR-IH-02 and FR-IH-03.

#### 6.5 Measurement Identification Validation

| **ID** | **Test Case / Purpose** | **Test Data / Procedure** | **Expected Result** | **Actual Result** | **Verdict** |
|---|---|---|---|---|---|
| **TC-13A** | Reject incorrect measurement type. | Procedure B; type `temperature` | POST 400; stored data unchanged. | POST 400; GET 200 returned previous measurement. | **PASS** |
| **TC-13B** | Reject incorrect measurement location. | Procedure B; location `outside` | POST 400; stored data unchanged. | POST 400; GET 200 returned previous measurement. | **PASS** |

**Associated requirements:** FR-IH-17 and FR-IH-18.

#### 6.6 Numerical Data Type Validation

| **ID** | **Test Case / Purpose** | **Test Data / Procedure** | **Expected Result** | **Actual Result** | **Verdict** |
|---|---|---|---|---|---|
| **TC-14A** | Reject non-numeric text. | Procedure B; value `"hello"` | POST 400; stored data unchanged. | POST 400; GET 200 returned previous measurement. | **PASS** |
| **TC-14B** | Reject a numerical string. | Procedure B; value `"65.5"` | POST 400; stored data unchanged. | POST 200; GET returned 65.5%, replacing the previous measurement. | **FAIL** |

TC-14B identified a defect in the default JSON deserialization behaviour.

The defect was registered as BUG-001 and corrected in commit `795711d`.

The original failed execution is retained to preserve the test history. Confirmation testing is documented in Section 7.

**Associated requirements:** FR-IH-04, FR-IH-12 and FR-IH-19.

#### 6.7 Malformed Requests and Data Preservation

| **ID** | **Test Case / Purpose** | **Test Data / Procedure** | **Expected Result** | **Actual Result** | **Verdict** |
|---|---|---|---|---|---|
| **TC-15** | Reject malformed JSON. | Procedure B; missing comma after `value` | POST 400; stored data unchanged. | POST 400; GET 200 returned previous value of 0%. | **PASS** |
| **TC-16** | Verify preservation of valid measurements. | GET checks performed after invalid POST requests | Previously accepted measurement remains unchanged. | Preservation verified through associated negative tests after BUG-001 correction. | **PASS** |

TC-16 represents a cross-cutting verification condition rather than an independently executed test request.

**Associated requirements:** FR-IH-11, FR-IH-12 and FR-IH-20.

#### 6.8 Mandatory Field Validation

| **ID** | **Test Case / Purpose** | **Test Data / Procedure** | **Expected Result** | **Actual Result** | **Verdict** |
|---|---|---|---|---|---|
| **TC-17A** | Reject missing measurement type. | Procedure B; omit `type` | POST 400; stored data unchanged. | POST 400; previous measurement preserved. | **PASS** |
| **TC-17B** | Reject missing measurement location. | Procedure B; omit `location` | POST 400; stored data unchanged. | POST 400; previous measurement preserved. | **PASS** |
| **TC-17C** | Reject missing measurement unit. | Procedure B; omit `unit` | POST 400; stored data unchanged. | POST 400; previous measurement preserved. | **PASS** |
| **TC-17D** | Reject missing timestamp. | Procedure B; omit `timestamp` | POST 400; stored data unchanged. | POST 400; previous measurement preserved. | **PASS** |

The final execution of TC-17A–TC-17D used an established baseline of 65.5%.

Missing device ID and missing measurement value are covered by TC-12C and TC-08 respectively.

**Associated requirement:** FR-IH-02.

#### 6.9 Non-Finite Numerical Values

| **ID** | **Test Case / Purpose** | **Test Data / Procedure** | **Expected Result** | **Actual Result** | **Verdict** |
|---|---|---|---|---|---|
| **TC-18A** | Reject positive numerical overflow. | Procedure B; value `1e309` | POST 400; stored data unchanged. | POST 400; previous measurement preserved. | **PASS** |
| **TC-18B** | Reject negative numerical overflow. | Procedure B; value `-1e309` | POST 400; stored data unchanged. | POST 400; previous measurement preserved. | **PASS** |
| **TC-18C** | Reject a non-finite value represented as text. | Procedure B; value `"NaN"` | POST 400; stored data unchanged. | POST 400; previous measurement preserved. | **PASS** |

**Associated requirements:** FR-IH-04 and FR-IH-19.

#### 6.10 Missing and Empty Request Bodies

| **ID** | **Test Case / Purpose** | **Test Data / Procedure** | **Expected Result** | **Actual Result** | **Verdict** |
|---|---|---|---|---|---|
| **TC-19A** | Reject a null measurement object. | Procedure B; body `null` | POST 400; stored data unchanged. | POST 400; measurement data is missing. Previous measurement preserved. | **PASS** |
| **TC-19B** | Reject an empty JSON object. | Procedure B; body `{}` | POST 400; stored data unchanged. | POST 400; required device ID missing. Previous measurement preserved. | **PASS** |
| **TC-19C** | Reject an empty request body. | Procedure B; no body | POST 400; stored data unchanged. | POST 400; JSON measurement data required. Previous measurement preserved. | **PASS** |

**Associated requirements:** FR-IH-02 and FR-IH-20.

### 7. Confirmation Testing

#### 7.1 BUG-001 – Numerical String Validation

| **Field** | **Information** |
|---|---|
| **Defect ID** | BUG-001 |
| **Jira Reference** | [MD-30](https://yh-team-otcu20z5.atlassian.net/browse/MD-30) |
| **Original Test Case** | TC-14B |
| **Detected** | 2026-12-10 |
| **Correction Commit** | `795711d` |
| **Root Cause** | Default JSON deserialization accepted numerical strings. |
| **Correction** | Strict JSON number handling applied to the measurement value property. |

#### 7.2 Confirmation Test Execution

**Precondition:** A valid measurement of 100% is stored.

**Baseline timestamp:** `2026-12-10 19:50 +01:00`.

**Test data:** Numerical string `"65.5"` with timestamp `2026-12-10 19:55 +01:00`.

| **Step** | **Expected Result** | **Actual Result** |
|---|---|---|
| Establish valid baseline. | POST 200; value 100% accepted. | POST 200; baseline established. |
| Retrieve baseline. | GET 200; value 100%. | GET 200; value 100%. |
| Submit numerical string. | POST 400; invalid input rejected. | POST 400; invalid input rejected. |
| Retrieve latest measurement. | GET 200; original baseline unchanged. | GET 200; original baseline unchanged. |

**Confirmation Test Verdict:** PASS.

**Defect Status:** Corrected and verified locally.

The original TC-14B failure remains documented in Section 6.6.

### 8. Regression Testing

Regression testing was performed following the correction of BUG-001 to verify that strict JSON number handling did not negatively affect related measurement validation functionality.

| **ID** | **Test Case / Purpose** | **Test Data / Procedure** | **Expected Result** | **Actual Result** | **Verdict** |
|---|---|---|---|---|---|
| **RT-01** | Verify valid decimal acceptance. | Procedure A; value `55.5` | POST 200; GET returns 55.5%. | POST 200; GET 200 returned accepted measurement. | **PASS** |
| **RT-02** | Verify lower boundary acceptance. | Procedure A; value `0` | POST 200; GET returns 0%. | POST 200; GET 200 returned 0%. | **PASS** |
| **RT-03** | Verify null measurement value rejection. | Procedure B; value `null` | POST 400; stored data unchanged. | POST 400; GET returned previous value of 0%. | **PASS** |
| **RT-04** | Verify missing measurement value rejection. | Procedure B; omit `value` | POST 400; stored data unchanged. | POST 400; GET returned previous value of 0%. | **PASS** |
| **RT-05** | Verify non-numeric text rejection. | Procedure B; value `"hello"` | POST 400; stored data unchanged. | POST 400; GET returned previous value of 0%. | **PASS** |

All five regression tests passed locally.

### 9. Pending Integration Test Cases

The following test cases are planned but have not yet been executed.

#### 9.1 Relay Integration

| **Field** | **Information** |
|---|---|
| **Test Case ID** | TC-20 |
| **Purpose** | Verify reception of actual indoor humidity data. |
| **Preconditions** | Backend and supplied relay application running with compatible configuration. |
| **Test Data** | Actual indoor humidity measurement forwarded by the relay. |
| **Procedure** | Configure the relay endpoint, receive a measurement and retrieve it through GET. |
| **Expected Result** | Measurement accepted and retrieved with correct value, unit and timestamp. |
| **Actual Result** | Not available. |
| **Verdict** | NOT RUN |
| **Jira Reference** | MD-25 |

#### 9.2 Dashboard Presentation

| **Field** | **Information** |
|---|---|
| **Test Case ID** | TC-21 |
| **Purpose** | Verify accurate indoor humidity presentation. |
| **Preconditions** | Shared backend and dashboard running with a valid stored humidity measurement. |
| **Test Data** | Known valid humidity measurement. |
| **Procedure** | Retrieve the measurement through GET and compare it with the dashboard presentation. |
| **Expected Result** | Correct measurement area, value, unit and timestamp displayed. |
| **Actual Result** | Not available. |
| **Verdict** | NOT RUN |
| **Jira Reference** | MD-16, MD-18 |

#### 9.3 Automatic Dashboard Refresh

| **Field** | **Information** |
|---|---|
| **Test Case ID** | TC-22 |
| **Purpose** | Verify automatic measurement updates. |
| **Preconditions** | Integrated dashboard running with an agreed refresh interval. |
| **Test Data** | Two successive valid measurements with different values. |
| **Procedure** | Establish the initial measurement, submit the second measurement and observe the next scheduled refresh. |
| **Expected Result** | Dashboard displays the latest accepted measurement without manual refresh. |
| **Actual Result** | Not available. |
| **Verdict** | NOT RUN |
| **Jira Reference** | MD-17, MD-18 |

#### 9.4 Dashboard Missing Measurement Handling

| **Field** | **Information** |
|---|---|
| **Test Case ID** | TC-23 |
| **Purpose** | Verify presentation when no humidity measurement exists. |
| **Preconditions** | Dashboard running; backend storage empty; relay temporarily prevented from submitting measurements. |
| **Test Data** | No stored measurement. |
| **Procedure** | Load or refresh the dashboard and observe the humidity measurement area. |
| **Expected Result** | An understandable unavailable-data indication without invented measurement values. |
| **Actual Result** | Not available. |
| **Verdict** | NOT RUN |
| **Jira Reference** | MD-15, MD-18 |

#### 9.5 Dashboard API Failure Handling

| **Field** | **Information** |
|---|---|
| **Test Case ID** | TC-24 |
| **Purpose** | Verify presentation when an API request fails. |
| **Preconditions** | Integrated dashboard available; controlled API failure can be reproduced. |
| **Test Data** | Unavailable API or failed HTTP request. |
| **Procedure** | Simulate an API failure and observe the dashboard during a measurement refresh. |
| **Expected Result** | Understandable error indication without invented or stale values presented as current. |
| **Actual Result** | Not available. |
| **Verdict** | NOT RUN |
| **Jira Reference** | MD-15, MD-18 |

#### 9.6 Shared System Verification

| **Field** | **Information** |
|---|---|
| **Test Case ID** | TC-25 |
| **Purpose** | Verify the complete shared climate measurement system. |
| **Preconditions** | Group modules, relay applications and shared dashboard integrated. |
| **Test Data** | Actual or controlled measurements for all agreed measurement areas. |
| **Procedure** | Verify reception, retrieval, dashboard presentation, automatic updates and missing measurement handling across the shared system. |
| **Expected Result** | All agreed measurement areas operate together according to the examination requirements. |
| **Actual Result** | Not available. |
| **Verdict** | NOT RUN |
| **Jira Reference** | MD-28 |

### 10. Execution Summary

| **Test Activity** | **Status** |
|---|---|
| **Local Functional Testing** | Completed |
| **Boundary Value Testing** | Completed |
| **Negative Input Testing** | Completed |
| **Data Preservation Verification** | Completed locally |
| **Identified Defects** | 1 |
| **Confirmation Testing** | Passed |
| **Regression Testing** | 5 passed |
| **Relay Integration** | Pending |
| **Dashboard Integration** | Pending |
| **Shared System Verification** | Pending |

The original numerical string validation failure was corrected and successfully retested.

No unresolved defects were identified in the final local functional verification.

This conclusion applies only to the functionality and environment tested locally. It does not establish that the integrated climate measurement system has been fully verified.

### 11. Limitations and Outstanding Activities

- Local test results are documented retrospectively from the recorded execution outcomes.
- The detailed execution history retains the original TC-14B failure.
- Response times are not used as acceptance criteria because performance testing was outside the defined scope.
- In-memory storage is cleared when the application restarts.
- Repository write permissions remain unavailable at the time of documentation.
- Peer review and integrated verification remain outstanding.
- Final shared configuration and measurement-area coverage require group coordination.

### 12. References

- Examination 1 – Backend for a Climate Measurement System, Nackademin, Hans, Section 7.
- [Humidity Requirements](../requirements/Humidity_Requirements.md)
- [Humidity Features and User Stories](../planning/Humidity_Features_User_Stories.md)
- [Humidity Software Test Plan](Humidity_STP.md)
- [ISTQB CTFL Syllabus v4.0.1](https://istqb.org/wp-content/uploads/2024/11/ISTQB_CTFL_Syllabus_v4.0.1.pdf)
- [Jira – Indoor Humidity Monitoring](https://yh-team-otcu20z5.atlassian.net/browse/MD-1)
- [Jira – BUG-001](https://yh-team-otcu20z5.atlassian.net/browse/MD-30)

### 13. Approval and Sign-Off

By signing this document, the responsible tester confirms that the recorded test results accurately reflect the performed verification activities.

The approval covers completed local functional testing, confirmation testing and regression testing. Pending integration tests are excluded from this approval.

| **Name** | **Role** | **Date** | **Signature** |
|---|---|---|---|
| Ricardo Fernandez | Author / Tester | 2026-12-11 | RFDL |
| Pending | Peer Reviewer | Pending | Pending |

---

**MeasurementDevice – Group F | STC/STCR | RFDL | v1.0 | 2026-12-11**