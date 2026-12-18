# Inside Humidity – Module Documentation (RFDL)

## Examination 1 – MeasurementDevice – Group F

### 1. Module Information

| **Field** | **Information** |
|---|---|
| **Project** | MeasurementDevice |
| **Module** | InsideHumidityModule |
| **Responsible** | Ricardo Fernandez (RFDL) |
| **Version** | 1.0 |
| **Date** | 2026-12-11 |
| **Branch** | `feature/indoor-humidity` |
| **Framework** | ASP.NET Core / .NET 11 |
| **Status** | Local implementation verified – Integration pending |

### 2. System Overview

The indoor humidity module receives, validates, stores and exposes indoor humidity measurements through a REST API.

The module operates within a shared ASP.NET Core application structured as a modular monolith.

The intended system data flow is:

**Data Source → MQTT Broker → Climate Relay → Backend API → Dashboard**

Detailed architecture and UML diagrams are available in the [System Architecture documentation](diagrams/Humidity_System_Architecture.md).

### 3. Installation and Execution

#### 3.1 Prerequisites

- .NET 11 SDK.
- Git.
- Postman or an equivalent HTTP client.
- A repository revision containing the indoor humidity module.

The module was developed and tested using .NET SDK 11.0.101.

#### 3.2 Clone the Repository

```powershell
git clone https://github.com/backend-group-F/MeasurementDevice.git
cd MeasurementDevice
```

#### 3.3 Restore and Build

```powershell
dotnet restore MeasurementDevice.Api
dotnet build MeasurementDevice.Api
```

#### 3.4 Start the Backend

```powershell
dotnet run --project MeasurementDevice.Api
```

The locally tested backend address is:

`https://localhost:8000`

The final application port remains subject to group agreement.

#### 3.5 Dashboard and Relay

The dashboard retrieves measurements through the backend API.

The supplied relay application forwards incoming measurements to the corresponding POST endpoint.

[Climate Relay – Nackademin](https://github.com/avanoria-nackademin-kvalit/backend-for-testdevelopers/tree/main/climate-relay)

Final relay and dashboard configuration instructions will be documented following integration.

### 4. API Endpoints

| **Method** | **Endpoint** | **Purpose** |
|---|---|---|
| **POST** | `/api/measurements/indoor/humidity` | Receive and validate measurements. |
| **GET** | `/api/measurements/indoor/humidity` | Retrieve the latest accepted measurement. |

#### 4.1 POST – Submit Measurement

**Content-Type:** `application/json`

**Example request body:**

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

| **Status Code** | **Description** |
|---|---|
| **200 OK** | Measurement accepted and stored. |
| **400 Bad Request** | Invalid measurement or request body. |

#### 4.2 GET – Retrieve Measurement

| **Status Code** | **Description** |
|---|---|
| **200 OK** | Latest accepted measurement returned as JSON. |
| **404 Not Found** | No measurement is currently stored. |

### 5. Measurement Validation

| **Field** | **Validation Rule** |
|---|---|
| **deviceId** | Required and cannot be empty or whitespace-only. |
| **type** | Must be `humidity`. |
| **location** | Must be `inside`. |
| **value** | Finite JSON number between 0 and 100, inclusive. |
| **unit** | Must be `%`. |
| **timestamp** | Valid date and time with explicit timezone information. |

Malformed JSON and missing measurement bodies are rejected.

Invalid measurements do not overwrite previously accepted measurement data.

### 6. Module Structure

```text
InsideHumidityModule/
├── Models/
│   ├── InsideHumidityRequest.cs
│   └── InsideHumidityResponse.cs
├── Endpoints/
│   └── InsideHumidityEndpoints.cs
├── Services/
│   ├── IInsideHumidityService.cs
│   └── InsideHumidityService.cs
└── Repositories/
    ├── IInsideHumidityRepository.cs
    └── InsideHumidityRepository.cs
```

| **Component** | **Responsibility** |
|---|---|
| **Models** | Define measurement request and response data. |
| **Endpoints** | Handle HTTP communication and JSON deserialization. |
| **Services** | Apply validation rules and coordinate storage. |
| **Repositories** | Store and retrieve accepted measurements. |
| **Program.cs** | Configure dependency injection and register endpoints. |

### 7. Technical Decisions

| **Decision** | **Motivation** |
|---|---|
| **Modular Monolith** | Separates measurement areas within one shared application. |
| **Service Layer** | Separates business rules from HTTP communication. |
| **Repository Pattern** | Separates storage operations from validation logic. |
| **Dependency Injection** | Supplies dependencies through interfaces. |
| **Singleton Repository** | Retains the latest measurement across HTTP requests. |
| **Scoped Service** | Provides a service instance within each request scope. |
| **In-Memory Storage** | Provides the required functionality without database infrastructure. |
| **Strict JSON Number Handling** | Prevents numerical strings from being accepted as measurement values. |

### 8. Testing and Verification

The module has been verified locally through manual functional testing using Postman.

Testing covers valid and invalid measurements, humidity boundaries, mandatory fields, timestamps, HTTP responses, measurement retrieval and data preservation.

One defect, BUG-001, was identified, corrected and successfully retested.

All five associated regression tests passed locally.

#### 8.1 QA Documentation

| **Document** | **Purpose** |
|---|---|
| [Requirements Specification](requirements/Humidity_Requirements.md) | Module requirements. |
| [Features and User Stories](planning/Humidity_Features_User_Stories.md) | Functionality and acceptance criteria. |
| [Software Test Plan](testing/Humidity_STP.md) | Testing scope and strategy. |
| [Test Cases and Results](testing/Humidity_STC_STCR.md) | Test procedures and execution results. |
| [Requirements Traceability Matrix](testing/Humidity_RTM.md) | Requirements and verification traceability. |
| [Software Test Summary Report](testing/Humidity_STR.md) | Verification results and remaining risks. |
| [System Architecture](diagrams/Humidity_System_Architecture.md) | Architecture, dependencies and data flow. |

### 9. Project Management and Version Control

Development is maintained using the dedicated feature branch:

`feature/indoor-humidity`

Jira is used for planning, implementation tasks, verification activities and defect tracking.

| **Reference** | **Work Item** |
|---|---|
| **MD-1** | Indoor Humidity Monitoring |
| **MD-2** | Measurement Validation |
| **MD-3** | Measurement Retrieval |
| **MD-4** | Missing Measurement Handling |
| **MD-5** | Dashboard Monitoring |
| **MD-30** | BUG-001 – Numerical String Validation |

[Jira – Indoor Humidity Monitoring](https://yh-team-otcu20z5.atlassian.net/browse/MD-1)

Changes are intended to be integrated through peer-reviewed pull requests.

### 10. AI Usage

OpenAI ChatGPT was used as development and documentation assistance in accordance with the permitted AI level for Examination 1.

#### 10.1 Areas of Assistance

| **Area** | **AI Usage** |
|---|---|
| **Requirements** | Interpretation and structuring of examination requirements. |
| **Planning** | Features, user stories, acceptance criteria and tasks. |
| **Implementation** | Generation and explanation of C# source code. |
| **Troubleshooting** | Analysis of build errors and validation defects. |
| **Testing** | Test design, suggested test data and interpretation of responses. |
| **Documentation** | Generation and structuring of technical and QA documentation. |
| **Diagrams** | Generation of Mermaid system and UML diagrams. |
| **Jira** | Direct creation and organization of work items through the authorized Atlassian connection. |
| **Version Control** | Assistance with Git commands and commit messages. |

#### 10.2 Verification of AI-Assisted Work

AI-generated implementation was verified through local application builds, execution and manual API testing using Postman.

Test verdicts were based on observed API behaviour rather than AI-generated execution results.

The identified numerical string validation defect was corrected and successfully verified through confirmation and regression testing.

Documentation was prepared using the examination requirements, local implementation details, observed test results and methods established during the Basic QA course.

AI-generated documentation remains subject to author verification and applicable peer review.

The responsible student retains accountability for the implementation, verification and submitted documentation.

### 11. Known Limitations

- Measurements are stored in memory rather than persistent storage.
- Only the latest accepted valid measurement is retained.
- Restarting the application clears stored measurements.
- Measurement ordering is based on acceptance order rather than timestamp comparison.
- Relay and dashboard integration remain unverified.
- Final shared endpoint and port conventions remain subject to group agreement.
- GitHub write permissions remain unavailable.
- Pull request creation and peer review remain outstanding.
- Dedicated performance and security testing have not been performed.

### 12. Approval and Sign-Off

The author confirms that this document describes the current local implementation, documented verification results and known limitations.

This approval does not constitute final acceptance of the integrated system.

| **Name** | **Role** | **Date** | **Signature** |
|---|---|---|---|
| Ricardo Fernandez | Author / Module Responsible | 2026-12-11 | RFDL |
| Pending | Peer Reviewer | Pending | Pending |

---

**MeasurementDevice – Group F | Module Documentation | RFDL | v1.0 | 2026-12-11**