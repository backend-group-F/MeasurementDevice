const humidityApiUrl = "/api/measurements/indoor/humidity";
const outdoorApiUrl = "/api/measurements/outdoor/temperature/";
const indoorApiUrl = "/api/measurements/inside/temperature/latest";

// RFDL - Clear stale measurements and distinguish missing data from errors.
function handleMeasurementError(valueId, prefix, status) {
    document.getElementById(valueId).textContent = "--";
    document.getElementById(`${prefix}DeviceId`).textContent = "--";
    document.getElementById(`${prefix}Type`).textContent = "--";
    document.getElementById(`${prefix}Location`).textContent = "--";
    document.getElementById(`${prefix}Timestamp`).textContent = "--";
    document.getElementById(`${prefix}Status`).textContent =
        status === 404 ? "Waiting for sensor data" : "Connection error";
}

async function loadOutdoorTemperature() {
    try {
        const response = await fetch(outdoorApiUrl);

        if (!response.ok) {
            // RFDL - Handle unsuccessful responses.
            handleMeasurementError("outdoorTemperature", "outdoor", response.status);
            return;
        }

        const measurement = await response.json();

        document.getElementById("outdoorTemperature").textContent =
            `${measurement.value} ${measurement.unit}`;

        document.getElementById("outdoorDeviceId").textContent =
            measurement.deviceId;

        document.getElementById("outdoorType").textContent =
            measurement.type;

        document.getElementById("outdoorLocation").textContent =
            measurement.location;

        document.getElementById("outdoorTimestamp").textContent =
            new Date(measurement.timestamp).toLocaleString();

        document.getElementById("outdoorStatus").textContent = "Connected";

    } catch (error) {
        // RFDL - Clear stale data on retrieval failure.
        handleMeasurementError("outdoorTemperature", "outdoor");

        console.error("Outdoor temperature error:", error);
    }
}

async function loadIndoorTemperature() {
    try {
        const response = await fetch(indoorApiUrl);

        if (!response.ok) {
            // RFDL - Handle unsuccessful responses.
            handleMeasurementError("indoorTemperature", "indoorTemp", response.status);
            return;
        }

        const measurement = await response.json();

        document.getElementById("indoorTemperature").textContent =
            `${measurement.value} ${measurement.unit}`;

        document.getElementById("indoorTempDeviceId").textContent =
            measurement.deviceId;

        document.getElementById("indoorTempType").textContent =
            measurement.type;

        document.getElementById("indoorTempLocation").textContent =
            measurement.location;

        document.getElementById("indoorTempTimestamp").textContent =
            new Date(measurement.timestamp).toLocaleString();

        document.getElementById("indoorTempStatus").textContent = "Connected";

    } catch (error) {
        // RFDL - Clear stale data on retrieval failure.
        handleMeasurementError("indoorTemperature", "indoorTemp");

        console.error("Indoor temperature error:", error);
    }
}
async function loadIndoorHumidity() {
    try {
        const response = await fetch(humidityApiUrl);

        if (!response.ok) {
            // RFDL - Handle unsuccessful responses.
            handleMeasurementError("indoorHumidity", "humidity", response.status);
            return;
        }

        const measurement = await response.json();

        document.getElementById("indoorHumidity").textContent =
            `${measurement.value} ${measurement.unit}`;

        document.getElementById("humidityDeviceId").textContent =
            measurement.deviceId;

        document.getElementById("humidityType").textContent =
            measurement.type;

        document.getElementById("humidityLocation").textContent =
            measurement.location;

        document.getElementById("humidityTimestamp").textContent =
            new Date(measurement.timestamp).toLocaleString();

        document.getElementById("humidityStatus").textContent = "Connected";

    } catch (error) {
        // RFDL - Clear stale data on retrieval failure.
        handleMeasurementError("indoorHumidity", "humidity");

        console.error("Indoor humidity error:", error);
    }
}
loadOutdoorTemperature();
loadIndoorTemperature();
loadIndoorHumidity();

setInterval(loadOutdoorTemperature, 30000);
setInterval(loadIndoorTemperature, 30000);
setInterval(loadIndoorHumidity, 30000);