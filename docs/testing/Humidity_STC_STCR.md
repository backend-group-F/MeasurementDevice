# Software Test Cases and Results (STC/STCR) by (RFDL)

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
| **Status** | Post-merge verification completed within the three implemented measurement areas; peer approval and full system acceptance outstanding |
| **Jira Reference** | [MD-22 – Formal QA Documentation](https://yh-team-otcu20z5.atlassian.net/browse/MD-22) |

### 2. Purpose

This document defines the test cases and records the actual execution results for the indoor humidity module.

Testing verifies the functional requirements and acceptance criteria associated with measurement reception, validation, storage, retrieval and presentation.

Initial local functional testing was performed on 2026-12-10 using Postman. The results are documented retrospectively on 2026-12-11.

Additional integration, confirmation and regression testing was performed on 2026-12-20 using the shared backend and dashboard.

The original local execution results are retained to preserve the test history. Subsequent verification results are documented separately, distinguishing completed testing from outstanding integration activities.

**Execution history:** Sections 3–10.1 retain the evidence and status as recorded before the final merge on 2026-12-27. Section 10.2 records the separate final merged-revision verification. Earlier pending statuses are historical, not current.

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

#### 3.1 Integrated Test Environment

| **Component** | **Configuration** |
|---|---|
| **Test Execution Date** | 2026-12-20 |
| **Operating System** | Windows |
| **Framework** | ASP.NET Core / .NET 11 |
| **Test Tools** | Postman, Google Chrome and Climate Relay |
| **Base URL** | `https://localhost:8001` |
| **Dashboard Refresh Interval** | 30 seconds |
| **Storage** | In-memory repository |
| **Shared Integration Branch** | `main` |
| **Shared Integration Commit** | `20d624a` |
| **Timestamp Ordering Correction** | `e2ff6fd` |
| **Dashboard Error Handling Correction** | `c920938` |

Verification was performed using two distinct configurations:

- Local confirmation and regression testing on the respective correction branches.
- Live relay integration and shared system verification on the main branch.

The main branch was synchronized with the remote repository before integration testing. The application was successfully built and started using the shared HTTPS configuration.

Successful integration testing on the main branch does not establish that the separately submitted corrections have been peer-reviewed, merged or verified after merging.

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

**Expected result:** POST returns HTTP 200. GET returns HTTP 200 and the accepted measurement when storage is empty or the submitted timestamp is newer than the stored timestamp. Historical executions retain the expected behaviour applicable to the tested implementation revision.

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

#### 7.3 BUG-002 – Dashboard Error Handling

| **Field** | **Information** |
|---|---|
| **Defect ID** | BUG-002 |
| **Jira Reference** | [MD-31](https://yh-team-otcu20z5.atlassian.net/browse/MD-31) |
| **Associated Test Case** | TC-24 |
| **Correction Date** | 2026-12-20 |
| **Correction Commit** | `c920938` |
| **Branch** | `fix/dashboard-error-handling` |
| **Root Cause** | Unsuccessful API requests were handled identically, regardless of the cause of failure. Previously displayed measurements were not cleared. |
| **Correction** | Added shared error handling to distinguish missing measurements from connection failures and clear outdated measurement information. |

**Preconditions:**

- Shared backend and dashboard running locally.
- All three implemented measurement areas contain valid measurements.
- Automatic dashboard refresh enabled.
- Relay application stopped.

**Baseline measurements:**

| **Measurement Area** | **Value** |
|---|---:|
| Indoor humidity | 55.5% |
| Indoor temperature | 21.5 °C |
| Outdoor temperature | -5.5 °C |

| **Step** | **Expected Result** | **Actual Result** |
|---|---|---|
| Verify initial dashboard state. | All three measurements displayed correctly. | All three measurements displayed with Connected status. |
| Stop the backend application. | API becomes unavailable. | Backend stopped successfully. |
| Wait for automatic refresh. | Dashboard detects connection failure. | Connection error displayed within 30 seconds. |
| Inspect measurement values. | Previously displayed values cleared. | All three measurement values cleared. |
| Inspect measurement metadata. | Previously displayed metadata cleared. | Device ID, type, location and timestamp replaced with placeholders. |

**Confirmation Test Verdict:** PASS.

**Defect Status:** Corrected and verified locally. Peer review and post-merge verification pending.

#### 7.4 BUG-003 – Measurement Timestamp Ordering

| **Field** | **Information** |
|---|---|
| **Defect ID** | BUG-003 |
| **Jira Reference** | [MD-32](https://yh-team-otcu20z5.atlassian.net/browse/MD-32) |
| **Associated Requirement** | FR-IH-10 |
| **Correction Date** | 2026-12-20 |
| **Correction Commit** | `e2ff6fd` |
| **Branch** | `fix/indoor-humidity-timestamp-ordering` |
| **Pull Request** | [PR #5](https://github.com/backend-group-F/MeasurementDevice/pull/5) |
| **Root Cause** | The repository replaced the stored measurement without comparing timestamps. |
| **Correction** | Added chronological timestamp comparison and synchronized repository access. |

**Precondition:** A valid indoor humidity measurement of 55.5% is stored.

**Baseline timestamp:** `2026-12-20 08:00 +01:00`.

**Test data:** Valid humidity measurement of 40.5% with timestamp `2026-12-20 07:30 +01:00`.

| **Step** | **Expected Result** | **Actual Result** |
|---|---|---|
| Retrieve baseline measurement. | GET 200; value 55.5%. | GET 200; value 55.5%. |
| Submit older measurement. | Valid request accepted without replacing the latest measurement. | Older measurement submitted; POST status not independently recorded. |
| Retrieve latest measurement. | GET 200; original value and timestamp preserved. | GET 200; 55.5% at 08:00 +01:00 preserved. |

**Confirmation Test Verdict:** PASS for chronological data preservation.

**Defect Status:** Corrected and verified locally. Peer review and post-merge verification pending.

Measurements with identical timestamps preserve the existing measurement. This is a technical design decision rather than an explicitly stated examination requirement.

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

#### 8.1 Regression Testing – BUG-002

Regression testing was performed on 2026-12-20 to verify that the dashboard correction did not negatively affect existing measurement presentation and automatic refresh functionality.

| **ID** | **Test Case / Purpose** | **Expected Result** | **Actual Result** | **Verdict** |
|---|---|---|---|---|
| **RT-06** | Verify missing measurement handling. | Waiting for sensor data; no measurement displayed. | All three implemented cards displayed the expected waiting status and placeholders. | **PASS** |
| **RT-07** | Verify indoor humidity presentation. | Display 55.5% with correct metadata. | Correct value, metadata and Connected status displayed. | **PASS** |
| **RT-08** | Verify outdoor temperature presentation. | Display -5.5 °C with correct metadata. | Correct negative temperature, metadata and Connected status displayed. | **PASS** |
| **RT-09** | Verify indoor temperature presentation. | Display 21.5 °C with correct metadata. | Correct value, metadata and Connected status displayed. | **PASS** |
| **RT-10** | Verify automatic dashboard refresh. | Measurements update without manual intervention. | Measurements updated automatically. | **PASS** |
| **RT-11** | Verify recovery after backend restart. | Connection error changes to Waiting for sensor data. | All three implemented cards recovered to the expected waiting status. | **PASS** |
| **RT-12** | Verify recovery after receiving new data. | Display 67.5% and Connected status. | Correct humidity measurement and metadata displayed. | **PASS** |
| **RT-13** | Verify unaffected dashboard components. | Existing layout and indoor pressure placeholder remain unchanged. | No unintended visual or functional changes observed. | **PASS** |

All eight regression tests passed for the observed dashboard behaviour.

#### 8.2 Regression Testing – BUG-003

Regression testing was performed on 2026-12-20 to verify that chronological timestamp comparison did not negatively affect existing indoor humidity storage, retrieval and validation functionality.

All timestamps below refer to 2026-12-20.

| Test ID | Test objective | Expected result | Actual result | Verdict |
|---|---|---|---|---|
| **RT-14** | Empty repository | GET returns HTTP 404. | GET returned HTTP 404 with the expected missing measurement message. | PASS |
| **RT-15** | Initial valid measurement | POST returns HTTP 200 and GET retrieves 55.5%. | POST returned HTTP 200 and GET returned HTTP 200 with all submitted fields. | PASS |
| **RT-16** | Newer valid measurement | POST returns HTTP 200 and GET retrieves 65.5%. | POST returned HTTP 200 and GET returned 65.5% with the timestamp 08:15:00+01:00. | PASS |
| **RT-17** | Timezone-aware ordering | An older chronological measurement does not replace the stored measurement. | POST returned HTTP 200. GET returned the previously stored 65.5% measurement. | PASS |
| **RT-18** | Invalid newer measurement | POST returns HTTP 400 and preserves the stored measurement. | POST returned HTTP 400 with the expected humidity range error. GET returned 65.5%. | PASS |
| **RT-19** | Identical timestamp | POST returns HTTP 200 without replacing the stored measurement. | POST returned HTTP 200. GET returned the previously stored 65.5% measurement. | PASS |

All six regression tests were re-executed on 2026-12-20 against commit `e2ff6fd` using Postman and the local API at `https://localhost:8001`.

HTTP response statuses and retrieved measurement data were verified using screenshots. Previously unrecorded POST statuses were verified through repeat submissions.

The separate confirmation test for BUG-003 also passed. Repeated execution did not increase the number of unique regression test cases.

Peer review and post-merge verification remain outstanding.

#### 8.3 Regression Testing Summary

| **Defect** | **Executed Tests** | **Passed** | **Failed** |
|---|:---:|:---:|:---:|
| **BUG-001** | 5 | 5 | 0 |
| **BUG-002** | 8 | 8 | 0 |
| **BUG-003** | 6 | 6 | 0 |
| **Total** | **19** | **19** | **0** |

The results represent targeted regression testing of the corrected functionality and do not constitute a complete re-execution of the original functional test suite.

Post-merge verification remains outstanding.

### 9. Integration Test Cases and Execution Results

Integration testing was performed using the shared backend and dashboard. Additional confirmation and regression testing was performed on 2026-12-20 using the respective correction branches.

#### 9.1 Relay Integration

| **Field** | **Information** |
|---|---|
| **Test Case ID** | TC-20 |
| **Purpose** | Verify reception, storage, retrieval and presentation of actual indoor humidity data. |
| **Preconditions** | Shared backend, dashboard and supplied Climate Relay application running with compatible configuration. |
| **Test Data** | Actual indoor humidity measurements forwarded by the relay. |
| **Procedure** | Configure the relay endpoint, receive a measurement, verify the POST response, retrieve the measurement through GET and compare it with the dashboard presentation. |
| **Expected Result** | Measurement accepted, retrieved and displayed with the correct value, unit, timestamp and measurement metadata. |
| **Initial Execution** | On 2026-12-18, the relay forwarded a humidity measurement of 29.0% from device `inside-humi-dht11` with timestamp `2026-12-18T16:06:20+01:00`. The API returned HTTP 200. |
| **Initial Verdict** | PARTIAL – Complete retrieval verification was not recorded. |
| **Final Execution Date** | 2026-12-20 |
| **Branch** | `main` |
| **Commit** | `20d624a` |
| **Verdict** | **PASS** |
| **Jira Reference** | MD-25 |

**Verified relay command:**

`.\ClimateRelay.exe -type inside-humidity -url https://localhost:8001/api/measurements/indoor/humidity`

**Recorded measurement:**

| **Field** | **Actual Value** |
|---|---|
| **deviceId** | `inside-humi-dht11` |
| **type** | `humidity` |
| **location** | `inside` |
| **value** | 30 |
| **unit** | `%` |
| **timestamp** | `2026-12-20T11:45:23+01:00` |

**Execution results:**

| **Verification Step** | **Actual Result** | **Verdict** |
|---|---|---|
| Relay measurement reception | Actual humidity measurement received. | **PASS** |
| Measurement forwarding | API returned HTTP 200. | **PASS** |
| Measurement retrieval | GET returned HTTP 200 with all six measurement fields matching the relay payload. | **PASS** |
| Dashboard presentation | Dashboard displayed 30% with correct metadata and Connected status. | **PASS** |
| Automatic measurement update | Subsequent measurement with timestamp `2026-12-20T11:48:23+01:00` was retrieved and displayed. | **PASS** |

The complete indoor humidity data flow from Climate Relay through the backend API and repository to the dashboard was successfully verified.

The initial partial result is retained to preserve the execution history.

#### 9.2 Dashboard Presentation

| **Field** | **Information** |
|---|---|
| **Test Case ID** | TC-21 |
| **Purpose** | Verify accurate indoor humidity presentation. |
| **Preconditions** | Shared backend and dashboard running with a valid stored humidity measurement. |
| **Test Data** | Indoor humidity measurement of 55.5%. |
| **Procedure** | Submit a valid measurement, retrieve it through GET and compare it with the dashboard presentation. |
| **Expected Result** | Correct measurement area, value, unit and timestamp displayed. |
| **Actual Result** | Dashboard displayed 55.5% with correct measurement metadata and Connected status. |
| **Execution Date** | 2026-12-20 |
| **Verdict** | PASS |
| **Jira Reference** | MD-16, MD-18 |

#### 9.3 Automatic Dashboard Refresh

| **Field** | **Information** |
|---|---|
| **Test Case ID** | TC-22 |
| **Purpose** | Verify automatic measurement updates. |
| **Preconditions** | Integrated dashboard running with a 30-second refresh interval. |
| **Test Data** | Controlled valid measurements submitted through Postman. |
| **Procedure** | Submit measurements while the dashboard remains open and observe scheduled refreshes. |
| **Expected Result** | Dashboard displays accepted measurements without manual refresh. |
| **Actual Result** | Measurement values and connection statuses updated automatically during testing. |
| **Execution Date** | 2026-12-20 |
| **Verdict** | PASS |
| **Jira Reference** | MD-17, MD-18 |

#### 9.4 Dashboard Missing Measurement Handling

| **Field** | **Information** |
|---|---|
| **Test Case ID** | TC-23 |
| **Purpose** | Verify presentation when no humidity measurement exists. |
| **Preconditions** | Dashboard running; backend storage empty; relay stopped. |
| **Test Data** | No stored measurement. |
| **Procedure** | Start the backend and observe the dashboard. |
| **Expected Result** | Understandable unavailable-data indication without invented measurement values. |
| **Actual Result** | HTTP 404 handled correctly. Dashboard displayed Waiting for sensor data with placeholders instead of measurement values. |
| **Execution Date** | 2026-12-20 |
| **Verdict** | PASS |
| **Jira Reference** | MD-15, MD-18 |

#### 9.5 Dashboard API Failure Handling

| **Field** | **Information** |
|---|---|
| **Test Case ID** | TC-24 |
| **Purpose** | Verify presentation when an API request fails. |
| **Preconditions** | Dashboard displaying valid measurements from all three implemented measurement areas. |
| **Test Data** | Controlled API disconnection. |
| **Procedure** | Stop the backend and observe the next scheduled dashboard refresh. |
| **Expected Result** | Understandable error indication without invented or stale values presented as current. |
| **Original Result** | Dashboard displayed Waiting for sensor data during connection failure and retained previously displayed measurement information. |
| **Original Verdict** | FAIL – BUG-002 |
| **Correction** | Commit `c920938` |
| **Confirmation Result** | All three implemented cards displayed Connection error and cleared previously displayed measurement values and metadata. |
| **Confirmation Date** | 2026-12-20 |
| **Verdict** | PASS – RETESTED |
| **Jira Reference** | MD-15, MD-18, MD-31 |

Post-merge verification remains pending.

#### 9.6 Shared System Verification

| **Field** | **Information** |
|---|---|
| **Test Case ID** | TC-25 |
| **Purpose** | Verify that the implemented measurement modules operate together within the shared climate measurement system. |
| **Preconditions** | Shared backend, dashboard and Climate Relay applications running. |
| **Expected Result** | All implemented measurement areas receive, store, retrieve and display valid measurements independently. |
| **Execution Date** | 2026-12-20 |
| **Branch** | `main` |
| **Commit** | `20d624a` |
| **Verdict** | PARTIAL – Three implemented measurement areas successfully verified. |
| **Jira Reference** | MD-28 |

##### Controlled Integration Testing

Controlled measurements were submitted through Postman to verify simultaneous operation of the three implemented measurement modules.

| **Measurement Area** | **Test Value** | **Verdict** |
|---|---:|---|
| Indoor humidity | 55.5% | **PASS** |
| Indoor temperature | 21.5 °C | **PASS** |
| Outdoor temperature | -5.5 °C | **PASS** |

Dashboard presentation, automatic refresh, connection failure handling and recovery were verified on the dashboard correction branch.

##### Live Relay Integration Testing

Additional integration testing was performed on the synchronized main branch using actual sensor measurements forwarded by Climate Relay.

| **Measurement Area** | **Device ID** | **Retrieved Value** | **HTTP GET Status** | **Verdict** |
|---|---|---:|---|---|
| Outdoor temperature | `outside-temp-ds18b20` | 4 °C | 200 | **PASS** |
| Indoor temperature | `inside-temp-bmp180` | 23.5 °C | 200 | **PASS** |
| Indoor humidity | `inside-humi-dht11` | 30% | 200 | **PASS** |

**Recorded measurement timestamps:**

| **Measurement Area** | **Timestamp** |
|---|---|
| Outdoor temperature | `2026-12-20T11:50:27+01:00` |
| Indoor temperature | `2026-12-20T11:51:09+01:00` |
| Indoor humidity | `2026-12-20T11:48:23+01:00` |

All three implemented measurement areas successfully received and exposed actual sensor measurements through the shared backend.

Dashboard integration was also verified during live relay testing.

##### Integration Conclusion

The three implemented measurement modules operated successfully within the shared system during controlled and live integration testing.

The overall test case retains a PARTIAL verdict because indoor pressure remains unverified and the latest timestamp ordering and dashboard error handling corrections require post-merge verification.

The partial verdict reflects the outstanding system scope rather than a failure of the three verified measurement modules.

### 10. Test Execution Summary

Functional testing, confirmation testing, regression testing and live integration testing were performed to verify the indoor humidity module and its integration within the shared climate measurement system.

| **Verification Area** | **Result** |
|---|---|
| Functional requirements verified across tested revisions | 20/20 |
| Functional requirement verification | 100% |
| Regression testing | 19/19 passed |
| Identified defects | 3 |
| Locally corrected defects | 3 |
| Indoor humidity relay integration | PASS |
| Dashboard presentation and refresh | PASS |
| Dashboard error handling | Locally verified |
| Shared system integration | PARTIAL |
| Peer review of teammate contribution | Completed retrospectively |
| Final post-merge verification | Pending |

Live integration testing performed on 2026-12-20 confirmed successful communication between Climate Relay, the shared backend and the dashboard for indoor humidity, indoor temperature and outdoor temperature.

The indoor humidity measurement was successfully received, stored, retrieved through the API and displayed on the dashboard.

All three identified defects were corrected and verified locally through confirmation and regression testing.

The overall system verification remains partial because indoor pressure has not been verified and the latest corrective changes require peer review and post-merge verification.

The indoor humidity module has successfully completed its planned functional and live relay integration testing within the verified scope.

#### 10.1 Defect Summary

| **Defect ID** | **Description** | **Correction Commit** | **Status** |
|---|---|---|---|
| **BUG-001** | Numerical strings accepted as humidity values. | `795711d` | Corrected and verified locally |
| **BUG-002** | Incorrect dashboard error indication and stale measurement display. | `c920938` | Corrected and verified locally; review pending |
| **BUG-003** | Older measurements overwrite newer measurements. | `e2ff6fd` | Corrected and verified locally; review pending |

All three identified defects have implemented corrections and successful local verification of their expected corrected behaviour.

This conclusion applies to the tested configurations and scenarios. It does not establish that the latest corrections have been merged or that the complete shared climate measurement system has been fully verified.

#### 10.2 Final Post-Merge Verification – 2026-12-27

**Execution date:** 2026-12-27

**Tested revision:** [`cbc36af`](https://github.com/backend-group-F/MeasurementDevice/commit/cbc36af3fc84b90256e028772ce3807d369a40b6) (merged `main`)

**Environment:** Windows, VS Code, .NET 11, Chrome, local HTTPS on port 8001. Climate Relay was stopped during the controlled HTTP checks.

| **Verification group** | **Expected and observed result** | **Verdict** |
|---|---|---|
| 1. Empty storage | GET returns HTTP 404 in all three implemented modules. | PASS |
| 2. Valid humidity measurement | HTTP 200 on POST and GET; returned measurement matches submitted data. | PASS |
| 3. Mandatory fields | Each of the six missing fields is rejected. | PASS |
| 4. Device identification | Empty, whitespace-only and null identifiers are rejected. | PASS |
| 5. Numerical validation | Out-of-range, non-numeric, non-finite, null and Boolean values are rejected. | PASS |
| 6. Measurement identification | Incorrect unit, type or location is rejected. | PASS |
| 7. Timestamp validation | Invalid timestamps and timestamps without a timezone are rejected. | PASS |
| 8. Data preservation | Invalid and malformed requests do not replace the valid measurement. | PASS |
| 9. Boundaries | Both 0% and 100% are accepted. | PASS |
| 10. Timestamp ordering | Older and equal instants preserve the stored value; a newer instant replaces it (60%). | PASS |
| 11. Module independence | Indoor 23.5 °C and outdoor −5.5 °C are accepted; negative indoor temperature and incorrect outdoor unit are rejected. Humidity remains unchanged. | PASS |

The API build succeeded. The existing xUnit suite ran separately: **2 passed, 0 failed, 0 skipped**. The scripted HTTP verification reported **11/11 groups passed**. These groups are a separate final execution, not additional entries in the historical 19/19 regression total.

Dashboard verification (TC-21–24): controlled values of −5.5 °C, 23.5 °C and 60% appeared in the three cards. After stopping the API, all three cards cleared values and metadata and showed “Connection error”. After restart, they showed “Waiting for sensor data”. After Climate Relay was started, all three displayed values again and showed “Connected”.

| **Measurement Area** | **Relay-supplied value** | **Device ID** | **Timestamp (UTC+01:00)** | **GET / Dashboard** |
|---|---:|---|---|---|
| Indoor humidity | 37% | `inside-humi-dht11` | 2026-12-27 14:30:37 | HTTP 200 / PASS |
| Indoor temperature | 23.5 °C | `inside-temp-bmp180` | 2026-12-27 14:33:21 | HTTP 200 / PASS |
| Outdoor temperature | 5.5 °C | `outside-temp-ds18b20` | 2026-12-27 14:32:37 | HTTP 200 / PASS |
| Indoor pressure | Not available | — | — | NOT RUN |

**Result:** PASS within the three implemented measurement areas; complete shared system verification remains PARTIAL (3/4). The relay-to-API-to-dashboard flow was verified, not the physical sensors independently. PR #5 (timestamp ordering), PR #6 (dashboard error handling) and PR #7 (documentation) were merged on 2026-12-27 without recorded pre-merge peer approval. The earlier retrospective review of PR #4 is not pre-merge approval. Full examination acceptance, group-wide review and the oral requirement are not certified by these test results.

The evidence consists of the local build/test terminal output, HTTP verification output, GET response output and dashboard screenshots reviewed on 2026-12-27. The existing historical test cases and original failures remain unchanged.

### 11. Limitations and Outstanding Verification

#### 11.1 Testing Limitations

- Initial functional testing was performed before the formal test documentation was completed. Actual execution dates and original results have been retained.
- Original failed test results were preserved to maintain traceability between defect identification, correction and confirmation testing.
- Measurement storage is in-memory. Stored measurements are lost when the backend restarts.
- Performance, load, security and concurrent access stress testing were outside the verified scope.
- Dashboard error handling verification covered missing measurements and connection failures. Other unsuccessful HTTP responses were not independently tested.
- Corrective changes were verified locally on their respective development branches.

#### 11.2 Outstanding Verification

| **Verification Area** | **Status** |
|---|---|
| Indoor humidity functional testing | Completed |
| Indoor humidity live relay integration | Completed |
| Shared integration of three implemented modules | Completed within verified scope |
| Review of teammate pull request | Completed retrospectively |
| Timestamp ordering correction | Merged; final verification PASS; no recorded pre-merge peer approval |
| Dashboard error handling correction | Merged; final verification PASS; no recorded pre-merge peer approval |
| Indoor pressure integration | Not verified |
| Final system acceptance | Pending |

#### 11.3 Scope Clarification

Live relay integration testing performed on 2026-12-20 confirmed successful operation of indoor humidity, indoor temperature and outdoor temperature on the shared main branch.

Indoor pressure remains outside the author's assigned implementation responsibility and was not included in the completed integration verification.

The remaining verification activities do not invalidate the successful test results recorded within the verified scope.

Final system acceptance remains dependent on the outstanding peer-review and group-wide integration requirements; the three implemented areas passed post-merge verification.

### 12. References

- Examination 1 – Backend for a Climate Measurement System, Nackademin, Hans, Section 7.
- [Humidity Requirements](../requirements/Humidity_Requirements.md)
- [Humidity Features and User Stories](../planning/Humidity_Features_User_Stories.md)
- [Humidity Software Test Plan](Humidity_STP.md)
- [ISTQB CTFL Syllabus v4.0.1](https://istqb.org/wp-content/uploads/2024/11/ISTQB_CTFL_Syllabus_v4.0.1.pdf)
- [Jira – Indoor Humidity Monitoring](https://yh-team-otcu20z5.atlassian.net/browse/MD-1)
- [Jira – BUG-001](https://yh-team-otcu20z5.atlassian.net/browse/MD-30)

- [Jira – BUG-002: Dashboard Error Handling](https://yh-team-otcu20z5.atlassian.net/browse/MD-31)
- [Jira – BUG-003: Measurement Timestamp Ordering](https://yh-team-otcu20z5.atlassian.net/browse/MD-32)
- [GitHub – Timestamp Ordering Correction, PR #5](https://github.com/backend-group-F/MeasurementDevice/pull/5)
- [GitHub – MeasurementDevice Repository](https://github.com/backend-group-F/MeasurementDevice)
- [Jira – Climate Relay Integration (MD-25)](https://yh-team-otcu20z5.atlassian.net/browse/MD-25)
- [Jira – Peer Review (MD-27)](https://yh-team-otcu20z5.atlassian.net/browse/MD-27)
- [Jira – Integrated System Verification (MD-28)](https://yh-team-otcu20z5.atlassian.net/browse/MD-28)
- [GitHub – Retrospective Peer Review, PR #4](https://github.com/backend-group-F/MeasurementDevice/pull/4)
- [GitHub – Dashboard Error Handling Correction, PR #6](https://github.com/backend-group-F/MeasurementDevice/pull/6)
- [Climate Relay – Nackademin](https://github.com/avanoria-nackademin-kvalit/backend-for-testdevelopers/tree/main/climate-relay)

### 13. Approval and Sign-Off

By signing this document, the responsible tester confirms that the recorded test results accurately reflect the performed verification activities.

The approval covers completed functional testing, confirmation testing, regression testing, live indoor humidity relay integration and shared integration verification of the three implemented measurement modules.

The approval applies exclusively to the documented test environments, implementation revisions and verified scenarios.

Pending peer reviews and indoor pressure integration are excluded from the historical author approval. The final merged-revision execution is recorded in Section 10.2.

| **Name** | **Role** | **Date** | **Signature** |
|---|---|---|---|
| Ricardo Fernandez | Author / Tester | 2026-12-20 | RFDL |
| Pending | Peer Reviewer | Pending | Pending |

---

**MeasurementDevice – Group F | STC/STCR | RFDL | v1.2 | 2026-12-20**