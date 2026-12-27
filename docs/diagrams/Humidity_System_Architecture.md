# System Architecture and UML Diagrams (RFDL)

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
| **Jira Reference** | [MD-23](https://yh-team-otcu20z5.atlassian.net/browse/MD-23) |

### 2. Purpose

This document describes the intended climate measurement system architecture and the implemented indoor humidity module.

The diagrams illustrate system boundaries, component responsibilities, dependencies and measurement processing.

They also support technical documentation and the oral examination.

The documented architecture includes the locally verified corrections submitted through PR #5 and PR #6. These corrections remain subject to peer review and final post-merge verification.

### 3. System Overview

The climate measurement system is designed as a modular monolith, implemented using C# and ASP.NET Core.

Measurement data originates from the supplied data sources and is forwarded through the MQTT broker and relay application to the backend.

The dashboard retrieves measurement data from the backend API.

```mermaid
flowchart TD
    A["Climate Measurement Sources"]
    B["MQTT Broker"]
    C["Climate Relay"]

    A --> B
    B --> C
    C -->|"HTTP POST / JSON"| E

    subgraph API["ASP.NET Core – Modular Monolith"]
        E["HTTP Endpoints"]

        OT["Outside Temperature"]
        IT["Inside Temperature"]
        IH["Inside Humidity"]
        IP["Inside Pressure – Unverified"]

        E --> OT
        E --> IT
        E --> IH
        E -.-> IP

        IH --> R[("In-Memory Repository")]
    end

    D["Shared Dashboard"]

    D -->|"HTTP GET"| E
    E -->|"Measurement Response"| D

    classDef humidity fill:#234235,stroke:#70b394,color:#ffffff
    class IH,R humidity
```

The highlighted components represent the indoor humidity module and its storage implementation.

The HTTP Endpoints component represents the conceptual communication layer through which requests are routed to their respective measurement modules. It does not represent a separate shared endpoint class.

#### 3.1 Component Responsibilities

| **Component** | **Responsibility** |
|---|---|
| **Data Sources** | Produce climate measurement data. |
| **MQTT Broker** | Distributes measurement messages. |
| **Climate Relay** | Receives and forwards measurement data to the API. |
| **HTTP Endpoints** | Provide access to the individual measurement modules. |
| **Measurement Modules** | Process and validate measurements within their respective measurement areas. |
| **Repository** | Stores the chronologically latest valid humidity measurement and preserves it when older or equal timestamps are received. |
| **Dashboard** | Retrieves and presents measurement data automatically every 30 seconds and handles missing measurements and failed requests. |

#### 3.2 Integration Status

The diagram represents the intended examination architecture, including the four measurement areas described in the assignment.

The indoor humidity backend has been implemented and verified locally.

Controlled dashboard integration testing has been performed for indoor humidity, indoor temperature and outdoor temperature.

Live relay-to-API and relay-to-dashboard integration was successfully verified for all three implemented measurement areas on 2026-12-20 using the shared main branch at commit `20d624a`.

The indoor pressure measurement area remains unverified and is represented separately in the system overview.

On 2026-12-27, post-merge verification on main (`cbc36af`) passed for the three implemented measurement areas. Peer approval and indoor pressure integration remain outstanding.

### 4. Module Architecture

The indoor humidity module separates HTTP communication, business logic, data models and storage responsibilities.

#### 4.1 UML Class Diagram

```mermaid
classDiagram
    direction TB

    class InsideHumidityEndpoints {
        +MapInsideHumidityEndpoints()
        -SaveMeasurement()
        -GetLatest()
    }

    class IInsideHumidityService {
        <<interface>>
        +SaveMeasurement(request) string?
        +GetLatest() InsideHumidityResponse?
    }

    class InsideHumidityService {
        +SaveMeasurement(request) string?
        +GetLatest() InsideHumidityResponse?
    }

    class IInsideHumidityRepository {
        <<interface>>
        +Save(measurement) void
        +GetLatest() InsideHumidityResponse?
    }

    class InsideHumidityRepository {
        -InsideHumidityResponse? _latestMeasurement
        -object _lock
        +Save(measurement) void
        +GetLatest() InsideHumidityResponse?
    }

    class InsideHumidityRequest {
        +string? DeviceId
        +string? Type
        +string? Location
        +double? Value
        +string? Unit
        +string? Timestamp
    }

    class InsideHumidityResponse {
        +string DeviceId
        +string Type
        +string Location
        +double Value
        +string Unit
        +DateTimeOffset Timestamp
    }

    InsideHumidityEndpoints ..> IInsideHumidityService : uses
    InsideHumidityService ..|> IInsideHumidityService : implements
    InsideHumidityService --> IInsideHumidityRepository : depends on
    InsideHumidityRepository ..|> IInsideHumidityRepository : implements

    InsideHumidityEndpoints ..> InsideHumidityRequest : receives
    InsideHumidityService ..> InsideHumidityRequest : validates
    InsideHumidityService ..> InsideHumidityResponse : creates
    InsideHumidityRepository --> InsideHumidityResponse : stores
```

The class diagram focuses on the relevant classes, interfaces, properties and operations. HTTP-specific parameters, modifiers and framework details are simplified for readability.

The repository includes the synchronization mechanism introduced through the locally verified timestamp ordering correction.

#### 4.2 Separation of Responsibilities

| **Layer** | **Responsibility** |
|---|---|
| **Models** | Define incoming measurement data and outgoing API responses. |
| **Endpoints** | Handle HTTP requests, JSON deserialization and HTTP responses. |
| **Services** | Apply measurement validation and business rules. |
| **Repositories** | Manage measurement storage and retrieval. |

#### 4.3 Architectural Decisions

| **Decision** | **Motivation** |
|---|---|
| **Modular Monolith** | Keeps measurement functionality separated within one shared application. |
| **Repository Pattern** | Separates storage operations from validation and business logic. |
| **Service Layer** | Centralizes measurement validation. |
| **Dependency Injection** | Supplies dependencies through interfaces rather than direct construction. |
| **In-Memory Storage** | Provides sufficient storage functionality without additional database infrastructure. |
| **Chronological Measurement Ordering** | Prevents older measurements from replacing newer stored measurements, regardless of request arrival order. |
| **Synchronized Repository Access** | Protects shared measurement storage and retrieval against concurrent access. |

#### 4.4 Dependency Injection and Storage Lifetime

The repository is registered as a singleton, allowing the latest measurement to remain available across HTTP requests during the application's lifetime.

The service is registered as scoped, providing a service instance within each HTTP request scope.

Following the locally verified timestamp ordering correction, the repository stores the chronologically latest valid measurement.

The following storage rules apply to the corrected implementation:

- The first valid measurement is stored.
- Newer valid measurements replace the stored measurement.
- Older valid measurements do not replace the stored measurement.
- Measurements with identical chronological timestamps preserve the existing measurement.
- Timestamp comparisons account for timezone offsets.
- Invalid measurements do not modify the stored data.

Repository storage and retrieval operations are synchronized using a lock.

The chronological ordering and synchronization mechanisms were introduced in correction commit `e2ff6fd` following the identification of BUG-003.

The correction was verified locally, merged through PR #5 and verified again on main on 2026-12-27. Pre-merge peer approval was not recorded.

Restarting the application clears the stored measurement.

### 5. Measurement Processing

#### 5.1 UML Sequence Diagram – POST

The following diagram illustrates the processing of valid and invalid incoming measurements, including the locally verified timestamp ordering correction.

```mermaid
sequenceDiagram
    participant C as Client / Relay
    participant E as Endpoint
    participant S as Service
    participant R as Repository

    C->>E: POST humidity measurement

    E->>E: Check content type and deserialize JSON

    alt Invalid content type, JSON or missing body
        E-->>C: HTTP 400 / Error response
    else Deserialized measurement object
        E->>S: SaveMeasurement(request)
        S->>S: Validate measurement fields

        alt Validation successful
            S->>S: Create response model
            S->>R: Save(measurement)
            R->>R: Compare chronological timestamps

            alt Storage empty or measurement newer
                R->>R: Store measurement
            else Measurement older or timestamp equal
                R->>R: Preserve stored measurement
            end
            S-->>E: No validation error
            E-->>C: HTTP 200 / Success response
        else Validation failed
            S-->>E: Validation error
            E-->>C: HTTP 400 / Error response
            Note over R: Previous measurement unchanged
        end
    end
```

The endpoint handles HTTP communication and JSON deserialization before passing the measurement to the service.

The service validates the measurement before allowing it to be stored.

Only successfully validated measurements reach the repository.

In the corrected implementation, a valid measurement may be accepted without replacing the stored measurement if its timestamp is older than or equal to the existing measurement timestamp.

#### 5.2 UML Sequence Diagram – GET

The following diagram illustrates measurement retrieval and the handling of empty storage.

```mermaid
sequenceDiagram
    participant C as Client / Dashboard
    participant E as Endpoint
    participant S as Service
    participant R as Repository

    C->>E: GET latest humidity measurement
    E->>S: GetLatest()
    S->>R: GetLatest()
    R-->>S: Latest measurement or null
    S-->>E: Latest measurement or null

    alt Measurement exists
        E-->>C: HTTP 200 / Measurement JSON
    else No measurement exists
        E-->>C: HTTP 404 / Error response
    end
```

The endpoint retrieves the latest stored valid measurement through the service and repository.

The timestamp ordering correction ensures that the stored measurement represents the chronologically latest valid measurement.

If no measurement exists, the API returns HTTP 404 with an understandable error response instead of causing an internal server error.

### 6. Verification and Limitations

The documented backend behaviour has been verified through local manual API testing, confirmation testing and regression testing.

Controlled dashboard integration testing was performed on 2026-12-20 using Postman and Google Chrome.

Live integration testing was subsequently performed using Climate Relay and the shared main branch at commit `20d624a`.

Actual sensor measurements were successfully received, processed, retrieved and displayed for indoor humidity, indoor temperature and outdoor temperature.

The system overview represents the intended integrated architecture. Complete system acceptance remains dependent on the outstanding verification activities.

| **Verification Area** | **Status** |
|---|---|
| **Module Structure** | Implemented |
| **Dependency Injection** | Verified through local application execution |
| **POST Processing** | Verified locally and through live relay integration |
| **Input Validation** | Verified locally |
| **Measurement Storage** | Verified locally |
| **Chronological Ordering** | Corrected and verified locally |
| **Timezone-Aware Ordering** | Verified locally |
| **Concurrent Repository Access** | Implemented; not independently stress-tested |
| **GET Processing** | Verified locally and through live integration |
| **Missing Measurement Handling** | Verified locally |
| **Relay Integration** | Successfully verified |
| **Dashboard Integration** | Verified through controlled and live integration testing |
| **Dashboard Error Handling** | Corrected and verified locally |
| **Shared System Verification** | Three implemented measurement areas verified; indoor pressure outstanding |
| **Peer Review** | Retrospective review of PR #4 completed; PRs #5–7 merged without recorded pre-merge peer approval |
| **Post-Merge Verification** | PASS for three implemented measurement areas on 2026-12-27 (`cbc36af`) |

The shared application was tested at `https://localhost:8001`.

The dashboard correction introduced in commit `c920938` distinguishes missing measurements from connection failures and prevents stale measurement information from being presented as current data.

The correction was successfully verified locally and submitted through PR #6.

All 20 functional requirements have been verified across the documented test configurations. These cumulative results do not establish final verification of a single merged implementation revision.

A retrospective peer review of PR #4 was completed on 2026-12-20. The review was performed after the pull request had already been merged and does not constitute pre-merge approval.

PRs #5–7 were merged without recorded pre-merge peer approval. Post-merge verification within the implemented scope is documented in the [STR](../testing/Humidity_STR.md#81-final-post-merge-verification--2026-12-27).

Indoor pressure remains outside the verified implementation scope and the assigned indoor humidity responsibility.

Detailed verification results are documented in the STC/STCR, RTM and STR.

### 7. References

- Examination 1 – Backend for a Climate Measurement System, Nackademin, Hans, Section 6.
- [Humidity Requirements](../requirements/Humidity_Requirements.md)
- [Humidity Features and User Stories](../planning/Humidity_Features_User_Stories.md)
- [Software Test Plan](../testing/Humidity_STP.md)
- [Software Test Cases and Results](../testing/Humidity_STC_STCR.md)
- [Requirements Traceability Matrix](../testing/Humidity_RTM.md)
- [Software Test Summary Report](../testing/Humidity_STR.md)
- [Jira – Indoor Humidity Monitoring](https://yh-team-otcu20z5.atlassian.net/browse/MD-1)
- [Jira – Technical Diagrams and Architecture](https://yh-team-otcu20z5.atlassian.net/browse/MD-23)
- [Jira – Climate Relay Integration](https://yh-team-otcu20z5.atlassian.net/browse/MD-25)
- [Jira – Peer Review](https://yh-team-otcu20z5.atlassian.net/browse/MD-27)
- [Jira – Integrated System Verification](https://yh-team-otcu20z5.atlassian.net/browse/MD-28)
- [Jira – BUG-002](https://yh-team-otcu20z5.atlassian.net/browse/MD-31)
- [Jira – BUG-003](https://yh-team-otcu20z5.atlassian.net/browse/MD-32)
- [GitHub – MeasurementDevice Repository](https://github.com/backend-group-F/MeasurementDevice)
- [GitHub – PR #4](https://github.com/backend-group-F/MeasurementDevice/pull/4)
- [GitHub – PR #5 – Timestamp Ordering Correction](https://github.com/backend-group-F/MeasurementDevice/pull/5)
- [GitHub – PR #6 – Dashboard Error Handling Correction](https://github.com/backend-group-F/MeasurementDevice/pull/6)
- [GitHub – PR #7 – Final Verification Documentation](https://github.com/backend-group-F/MeasurementDevice/pull/7)

### 8. Approval and Sign-Off

The author confirms that the module diagrams represent the documented implementation and locally verified corrections at the specified level of detail.

This approval covers the documented architecture, module responsibilities, measurement processing and completed verification activities.

Outstanding peer reviews and indoor pressure integration are excluded from the historical author approval.

This approval does not constitute final acceptance of the integrated system.

| **Name** | **Role** | **Date** | **Signature** |
|---|---|---|---|
| Ricardo Fernandez | Author / Module Responsible | 2026-12-20 | RFDL |
| Pending | Peer Reviewer | Pending | Pending |

---

**MeasurementDevice – Group F | System Architecture | RFDL | v1.2 | 2026-12-20**