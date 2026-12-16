
const outdoorApiUrl = "/api/measurements/outdoor/temperature/";

async function loadOutdoorTemperature() {
    try {
        const response = await fetch(outdoorApiUrl);

        if (!response.ok) {
            throw new Error("Could not retrieve temperature data.");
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
        document.getElementById("outdoorStatus").textContent =
            "Waiting for sensor data";

        console.error("Temperature error:", error);
    }
}

loadOutdoorTemperature();

setInterval(loadOutdoorTemperature, 30000);
