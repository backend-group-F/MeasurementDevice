# Measurement Device – Backend Project

## Project Overview

Measurement Device is a backend project developed using ASP.NET Core Web API.

The purpose of the project is to receive real-time measurement data from sensors, validate the incoming data, store measurements and make them available through REST API endpoints.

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

## Project Structure

```text
MeasurementDevice/
└── MeasurementDevice.Api/
    ├── Modules/
    │   └── OutdoorTemperatureModule/
    │       ├── Endpoints/
    │       ├── Models/
    │       ├── Repositories/
    │       └── Services/
    ├── Program.cs
    └── MeasurementDevice.Api.csproj
```

The application uses a modular structure to keep measurement functionality separated into individual modules.

## Outdoor Temperature Module

The Outdoor Temperature module receives outdoor temperature measurements.

### API Endpoints

| HTTP Method | Endpoint | Description |
|---|---|---|
| POST | `/api/measurements/outdoor/temperature/` | Receives a temperature measurement |
| GET | `/api/measurements/outdoor/temperature/` | Retrieves the latest measurement |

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

The Outdoor Temperature module validates:

- Device ID must not be empty.
- Temperature value must be a valid number.
- Unit must be °C.
- Type must be temperature.
- Location must be outside.
- Timestamp must be valid.

Invalid measurements are rejected with HTTP 400 Bad Request.

## Storage

The current Outdoor Temperature module uses an in-memory repository to store the latest measurement.

This means the stored measurement is cleared when the API application restarts.

## Running the Project

### Requirements

- Visual Studio
- .NET 11 SDK
- Postman (for API testing)
- Climate Relay application (for sensor integration)

### Start the API

1. Clone the repository.
2. Open `MeasurementDevice.Api` in Visual Studio.
3. Build the solution.
4. Run the application using HTTPS.

### Test with Postman

Use the following URL:

```text
https://localhost:8000/api/measurements/outdoor/temperature/
```

For POST requests, select:

- Method: POST
- Body: raw
- Format: JSON

For GET requests, use the same URL with the GET method.

## Testing

The Outdoor Temperature module has been tested using:

- Visual Studio build.
- Postman POST and GET requests.
- Invalid measurement validation.
- Climate Relay integration.

Successful requests return HTTP 200 OK, while invalid measurement data returns HTTP 400 Bad Request.

## Team Development

The project is developed collaboratively using GitHub.

Each measurement module is developed on a separate feature branch and submitted through a Pull Request for review and integration.

## Project Goal

The goal is to create a working measurement system where real sensor data can be received by the backend, validated, stored and presented through a graphical dashboard.

---

**Project:** Measurement Device  
**Repository:** https://github.com/backend-group-F/MeasurementDevice