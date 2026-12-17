# System Architecture and UML Diagrams (RFDL)

## Examination 1 – MeasurementDevice – Inside Humidity

### 1. Document Information

| **Field** | **Information** |
|---|---|
| **Project** | MeasurementDevice – Group F |
| **Measurement Area** | Inside Humidity |
| **Version** | 1.0 |
| **Date** | 2026-12-11 |
| **Author** | Ricardo Fernandez (RFDL) |
| **Branch** | `feature/indoor-humidity` |
| **Status** | Local implementation – Integration pending |
| **Jira Reference** | [MD-23](https://yh-team-otcu20z5.atlassian.net/browse/MD-23) |

### 2. Purpose

This document describes the intended climate measurement system architecture and the implemented indoor humidity module.

The diagrams illustrate system boundaries, component responsibilities, dependencies and measurement processing.

They also support technical documentation and the oral examination.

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
        IP["Inside Pressure"]

        E --> OT
        E --> IT
        E --> IH
        E --> IP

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
| **Repository** | Stores the latest accepted humidity measurement. |
| **Dashboard** | Retrieves and presents measurement data automatically. |

#### 3.2 Integration Status

The diagram represents the intended examination architecture, including the four measurement areas described in the assignment.

The indoor humidity backend has been verified locally.

Final measurement-area allocation, relay integration and dashboard integration remain subject to group coordination and verification.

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

#### 4.4 Dependency Injection and Storage Lifetime

The repository is registered as a singleton, allowing the latest measurement to remain available across HTTP requests during the application's lifetime.

The service is registered as scoped, providing a service instance within each HTTP request scope.

The repository stores the most recently accepted valid measurement. Rejected measurements do not modify the stored data.

Restarting the application clears the stored measurement.

### 5. Measurement Processing

#### 5.1 UML Sequence Diagram – POST

The following diagram illustrates the processing of valid and invalid incoming measurements.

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
            R->>R: Replace latest measurement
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

The endpoint retrieves the latest accepted measurement through the service and repository.

If no measurement exists, the API returns HTTP 404 with an understandable error response instead of causing an internal server error.

### 6. Verification and Limitations

The documented backend behaviour has been verified through local manual API testing.

The system overview represents the intended integrated architecture and does not constitute evidence of completed integration.

| **Verification Area** | **Status** |
|---|---|
| **Module Structure** | Implemented locally |
| **Dependency Injection** | Verified through local application execution |
| **POST Processing** | Verified locally |
| **Input Validation** | Verified locally |
| **Measurement Storage** | Verified locally |
| **GET Processing** | Verified locally |
| **Missing Measurement Handling** | Verified locally |
| **Relay Integration** | Pending |
| **Dashboard Integration** | Pending |
| **Shared System Verification** | Pending |
| **Peer Review** | Pending |

Outstanding activities include confirmation of shared endpoint and port conventions, verification using actual relay measurements, dashboard integration and integration into the shared main branch.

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

### 8. Approval and Sign-Off

The author confirms that the module diagrams represent the local implementation at the documented level of detail.

The system overview remains subject to final integration verification.

| **Name** | **Role** | **Date** | **Signature** |
|---|---|---|---|
| Ricardo Fernandez | Author / Module Responsible | 2026-12-11 | RFDL |
| Pending | Peer Reviewer | Pending | Pending |

---

**MeasurementDevice – Group F | System Architecture | RFDL | v1.0 | 2026-12-11**