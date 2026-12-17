# Measurement Device – Backend Project

## Project Overview

Measurement Device is a backend project developed using ASP.NET Core Web API.

The purpose of the project is to receive real-time measurement data from sensors, validate incoming data, store measurements and make them available through REST API endpoints.

The project uses Climate Relay to forward sensor data from an MQTT broker to our API.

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
└── MeasurementDevice.Api/
    ├── Modules/
    │   ├── OutdoorTemperatureModule/
    │   │   ├── Endpoints/
    │   │   ├── Models/
    │   │   ├── Repositories/
    │   │   └── Services/
    │   │
    │   └── InsideTemperatureModule/
    │       ├── Endpoints/
    │       ├── Models/
    │       ├── Repositories/
    │       └── Services/
    │
    ├── wwwroot/
    │   ├── index.html
    │   ├── style.css
    │   └── script.js
    │
    ├── Program.cs
    └── MeasurementDevice.Api.csproj
```

The application uses a modular structure to keep measurement functionality separated into individual modules.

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

## Dashboard

The project includes a web dashboard developed with HTML, CSS and JavaScript.

The dashboard displays:

- Outdoor Temperature
- Indoor Temperature

It retrieves measurement data from the API and automatically refreshes every 30 seconds.

The dashboard displays the measurement value, device ID, type, location, timestamp and connection status.

## Storage

Both temperature modules use in-memory storage to store the latest measurement.

This means stored measurements are cleared when the API application restarts.

## Running the Project

### Requirements

- Visual Studio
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

### Start Climate Relay

Outdoor Temperature:

```powershell
.\ClimateRelay.exe -type outside-temp -url https://localhost:8001/api/measurements/outdoor/temperature/
```

Indoor Temperature:

```powershell
.\ClimateRelay.exe -type inside-temp -url https://localhost:8001/api/measurements/inside/temperature
```

Both Relay processes can run simultaneously in separate terminal windows.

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

## Team Development

The project is developed collaboratively using GitHub.

The measurement modules are developed separately and integrated into the main project.

## Project Goal

The goal is to create a working measurement system where real sensor data can be received by the backend, validated, stored and presented through a graphical dashboard.

---

**Project:** Measurement Device  
**Repository:** https://github.com/backend-group-F/MeasurementDevice