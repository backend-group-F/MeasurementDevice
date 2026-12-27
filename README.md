# Measurement Device – Backend Project

## Project Overview

Measurement Device is a backend project developed using ASP.NET Core Web API.

The purpose of the project is to receive real-time measurement data from sensors, validate incoming data, store measurements and make them available through REST API endpoints.

The project uses Climate Relay to forward sensor data from an MQTT broker to our API.

## Group Members and Responsibilities

| **Group Member** | **Measurement Area** |
|---|---|
| Farzana | Outdoor Temperature |
| Jigar | Indoor Temperature |
| Ricardo Fernandez (RFDL) | Indoor Humidity |
| Daniel Behzadmanesh Tehrani | Indoor Pressure (not integrated)|

Each group member is responsible for the implementation, validation, testing and documentation of their assigned measurement area.

The individual measurement modules are integrated into a shared backend application and dashboard.

## System Architecture

The data flows through the following components:

1. **Sensors** – Collect environmental measurements.
2. **MQTT Broker** – Receives sensor data.
3. **Climate Relay** – Retrieves sensor messages and forwards them to our API using HTTP POST.
4. **ASP.NET Core Web API** – Receives, validates and stores measurements.
5. **Dashboard** – Retrieves and displays measurement data.

## Technologies Used

- C#
- ASP.NET Core Web API
- .NET 11
- REST API
- MQTT (through Climate Relay)
- Git and GitHub
- Postman
- In-memory storage
- HTML, CSS and JavaScript

## Project Structure

```text
MeasurementDevice/
├── MeasurementDevice.Api/
│   ├── Modules/
│   │   ├── OutdoorTemperatureModule/
│   │   │   ├── Endpoints/
│   │   │   ├── Models/
│   │   │   ├── Repositories/
│   │   │   └── Services/
│   │   ├── InsideTemperatureModule/
│   │   │   ├── Endpoints/
│   │   │   ├── Models/
│   │   │   ├── Repositories/
│   │   │   └── Services/
│   │   └── InsideHumidityModule/
│   │       ├── Endpoints/
│   │       ├── Models/
│   │       ├── Repositories/
│   │       └── Services/
│   ├── wwwroot/
│   │   ├── index.html
│   │   ├── style.css
│   │   └── script.js
│   ├── Program.cs
│   └── MeasurementDevice.Api.csproj
├── MeasurementDevice.Tests/
│   ├── InsideTemperatureTests.cs
│   ├── MeasurementDevice.Tests.csproj
│   └── Testfallsbeskrivning.md
├── docs/
│   ├── diagrams/
│   ├── planning/
│   ├── requirements/
│   ├── styles/
│   ├── testing/
│   └── Humidity_README.md
├── measurementdevice.slnx
└── README.md
```

The application uses a modular structure to keep measurement functionality separated into individual modules.

The project structure above represents the currently available implementation. Indoor pressure is an assigned measurement area but is not integrated into the tested shared implementation.

## Outdoor Temperature Module

The Outdoor Temperature module receives outdoor temperature measurements.

### API Endpoints

| HTTP Method | Endpoint | Description |
|---|---|---|
| POST | `/api/measurements/outdoor/temperature/` | Receives an outdoor temperature measurement |
| GET | `/api/measurements/outdoor/temperature/` | Retrieves the latest outdoor measurement |

### Example JSON Request

```json
{
  "deviceId": "outside-temp-ds18b20",
  "type": "temperature",
  "location": "outside",
  "value": -2.0,
  "unit": "°C",
  "timestamp": "2026-12-09T18:56:43+01:00"
}
```

### Validation

The module validates:

- Device ID must not be empty.
- Temperature value must be a valid number.
- Unit must be °C.
- Type must be temperature.
- Location must be outside.
- Timestamp must be valid ISO 8601 with timezone information.

Invalid measurements are rejected with HTTP 400 Bad Request.

## Indoor Temperature Module

The Indoor Temperature module receives and processes indoor temperature measurements.

### API Endpoints

| HTTP Method | Endpoint | Description |
|---|---|---|
| POST | `/api/measurements/inside/temperature` | Receives an indoor temperature measurement |
| GET | `/api/measurements/inside/temperature/latest` | Retrieves the latest indoor measurement |

The module validates incoming measurements and stores the latest measurement using an in-memory repository.

## Indoor Humidity Module

The Indoor Humidity module receives, validates, stores and exposes indoor humidity measurements.

### API Endpoints

| HTTP Method | Endpoint | Description |
|---|---|---|
| POST | `/api/measurements/indoor/humidity` | Receives an indoor humidity measurement |
| GET | `/api/measurements/indoor/humidity` | Retrieves the latest indoor humidity measurement |

### Example JSON Request

```json
{
  "deviceId": "humidity-inside-01",
  "type": "humidity",
  "location": "inside",
  "value": 55.5,
  "unit": "%",
  "timestamp": "2026-12-20T09:00:00+01:00"
}
```

### Validation

The module validates:

- Device ID must not be empty or whitespace-only.
- Humidity value must be a finite JSON number between 0 and 100, inclusive.
- Unit must be %.
- Type must be humidity.
- Location must be inside.
- Timestamp must represent a valid date and time with explicit timezone information.

Invalid measurements are rejected with HTTP 400 Bad Request and do not replace previously stored valid measurements.

When no measurement is stored, the GET endpoint returns HTTP 404 Not Found.

### Module Documentation

Detailed requirements, architectural decisions, testing results, known limitations and AI usage are available in the [Indoor Humidity Module Documentation](docs/Humidity_README.md).

## Dashboard

The project includes a web dashboard developed with HTML, CSS and JavaScript.

The dashboard displays:

- Outdoor Temperature
- Indoor Temperature
- Indoor Humidity

It retrieves measurement data from the API and automatically refreshes every 30 seconds.

The dashboard displays the measurement value, device ID, type, location, timestamp and connection status.

The dashboard includes a placeholder for indoor pressure, which is not integrated into the tested shared implementation.

An error handling correction has been implemented, merged and verified on main to distinguish missing measurements from connection failures and prevent stale measurement values from being displayed as current data.

This correction was verified on main on 2026-12-27; pre-merge peer approval was not recorded.

## Storage

The currently implemented measurement modules use in-memory repositories to store their latest measurements.

Stored measurements are cleared when the API application restarts.

For indoor humidity, chronological timestamp ordering has been implemented, merged and verified on main to prevent older or equally timestamped measurements from replacing the latest stored measurement.

This correction was verified on main on 2026-12-27; pre-merge peer approval was not recorded.

Persistent database storage and measurement history are outside the current implementation scope.

## Running the Project

### Requirements

- Visual Studio or Visual Studio Code
- Git
- .NET 11 SDK
- Postman (for API testing)
- Climate Relay application

### Start the API

1. Clone the repository.
2. Open the project in Visual Studio.
3. Build the solution.
4. Run the application using HTTPS.

The API currently runs at:

`https://localhost:8001`

Alternatively, the application can be started from the repository root using the .NET CLI:

```powershell
dotnet restore MeasurementDevice.Api
dotnet build MeasurementDevice.Api
dotnet run --project MeasurementDevice.Api --launch-profile https
```

The application address is determined by the active launch configuration.

### Start Climate Relay

Outdoor Temperature:

```powershell
.\ClimateRelay.exe -type outside-temp -url https://localhost:8001/api/measurements/outdoor/temperature/
```

Indoor Temperature:

```powershell
.\ClimateRelay.exe -type inside-temp -url https://localhost:8001/api/measurements/inside/temperature
```

Indoor Humidity:

```powershell
.\ClimateRelay.exe -type inside-humidity -url https://localhost:8001/api/measurements/indoor/humidity
```
Each measurement area can use a separate Climate Relay process running in its own terminal window.

The relay must be configured with the measurement type and corresponding API POST endpoint.

[Climate Relay – Nackademin](https://github.com/avanoria-nackademin-kvalit/backend-for-testdevelopers/tree/main/climate-relay)

### Open the Dashboard

Open:

`https://localhost:8001/`

## Testing

The two temperature modules have been tested using:

- Visual Studio build.
- Postman POST and GET requests.
- Invalid measurement validation.
- Climate Relay integration.
- Dashboard integration.

Successful measurement requests are accepted by the API, while invalid measurement data is rejected.

### Indoor Humidity Verification

The indoor humidity module has been verified through manual functional, confirmation, regression and controlled integration testing using Postman and Google Chrome.

Verification activities include:

- Valid and invalid measurement submissions.
- Humidity boundary value analysis.
- Mandatory field and timestamp validation.
- Measurement retrieval and data preservation.
- Chronological measurement ordering.
- Dashboard presentation, error handling and recovery.

Three defects were identified, corrected and verified locally, with 19 associated regression test cases passed.

Live relay-to-dashboard verification was successfully completed on 2026-12-20 for indoor humidity, indoor temperature and outdoor temperature.

On 2026-12-27, the merged main revision `cbc36af` was built and verified on Windows: 2/2 xUnit tests and 11/11 separate HTTP verification groups passed. The dashboard displayed controlled measurements, cleared stale data during API shutdown, recovered after restart, and displayed Climate Relay readings for all three implemented areas (all GET responses HTTP 200). Indoor humidity was 37%, indoor temperature 23.5 °C and outdoor temperature 5.5 °C. See the [final post-merge results](docs/testing/Humidity_STR.md#81-final-post-merge-verification--2026-12-27).

PRs #5, #6 and #7 were merged without recorded pre-merge peer approval. Indoor pressure remains unintegrated and unverified; full system acceptance and the peer-review requirement are not established.

Detailed results are available in the [Indoor Humidity Test Summary Report](docs/testing/Humidity_STR.md).

## Team Development

The project is developed collaboratively using GitHub.

The measurement modules are developed separately and integrated into the main project.

## Technical Decisions

| **Decision** | **Motivation** |
|---|---|
| Modular Monolith | Separates measurement areas within a shared backend application. |
| Service Layer | Separates validation and business logic from HTTP communication. |
| Repository Pattern | Separates measurement storage from processing logic. |
| Dependency Injection | Manages component dependencies and application lifetimes. |
| In-Memory Storage | Provides the required storage functionality without database infrastructure. |
| REST API | Provides HTTP-based communication between the relay, backend and dashboard. |
| Automatic Dashboard Refresh | Retrieves updated measurement data every 30 seconds. |

Additional module-specific technical decisions are described in the corresponding module documentation.

## AI Usage

AI assistance is permitted for this examination in accordance with the examination instructions.

### Ricardo Fernandez (RFDL) – Indoor Humidity

OpenAI ChatGPT was used as a collaborative development, learning, planning, testing and documentation tool.

The working process was iterative and student-directed, involving technical discussions, evaluation of alternatives, predefined documentation structures, implementation assistance and controlled project management automation.

AI usage also served as a learning activity aimed at developing practical competence in AI-assisted professional workflows.

A comprehensive disclosure of AI usage, working methodology, Jira automation, verification and student accountability is available in [Section 10 of the Indoor Humidity Module Documentation](docs/Humidity_README.md#10-ai-usage).

### Other Group Members

Individual AI usage disclosures for other group members have not been independently confirmed by the indoor humidity author.

## Known Limitations

- Measurements are stored in memory and are lost when the application restarts.
- Persistent measurement history is not maintained.
- Dashboard measurements are refreshed at 30-second intervals.
- Indoor pressure is not integrated or verified in the tested shared revision.
- The latest indoor humidity and dashboard corrections were verified on merged main but lack recorded pre-merge peer approval.
- Shared integration is verified for three of four measurement areas; full system acceptance remains outstanding.

Additional module-specific limitations are described in the corresponding module documentation.

## Project Documentation

### Indoor Humidity – Ricardo Fernandez (RFDL)

| **Document** | **Purpose** |
|---|---|
| [Module Documentation](docs/Humidity_README.md) | Implementation, execution instructions and AI disclosure. |
| [Requirements Specification](docs/requirements/Humidity_Requirements.md) | Functional, technical and project requirements. |
| [Features and User Stories](docs/planning/Humidity_Features_User_Stories.md) | Features, user stories and acceptance criteria. |
| [Software Test Plan](docs/testing/Humidity_STP.md) | Testing scope, strategy and methodology. |
| [Software Test Cases and Results](docs/testing/Humidity_STC_STCR.md) | Test procedures, execution results and defect verification. |
| [Requirements Traceability Matrix](docs/testing/Humidity_RTM.md) | Requirements and test traceability. |
| [Software Test Summary Report](docs/testing/Humidity_STR.md) | Verification results, risks and outstanding activities. |
| [System Architecture and UML Diagrams](docs/diagrams/Humidity_System_Architecture.md) | System architecture, module structure and measurement processing. |

## Project Management

[Jira – MeasurementDevice Group F](https://yh-team-otcu20z5.atlassian.net/browse/MD-1)

[GitHub – MeasurementDevice](https://github.com/backend-group-F/MeasurementDevice)

## Project Goal

The goal is to create a working measurement system where real sensor data can be received by the backend, validated, stored and presented through a graphical dashboard.

---

**Project:** Measurement Device  
**Repository:** https://github.com/backend-group-F/MeasurementDevice