using MeasurementDevice.Api.Modulers.InsideTemperatureModule.Repositories;
using MeasurementDevice.Api.Modulers.InsideTemperatureModule.Models;

namespace MeasurementDevice.Api.Modulers.InsideTemperatureModule.Services;

public class InsideTemperatureService
{
    private readonly InsideTemperatureRepository _repository;

    public InsideTemperatureService(InsideTemperatureRepository repository)
    {
        _repository = repository;
    }

    public string? Register(InsideTemperatureMeasurement measurement)
    {
        if (string.IsNullOrWhiteSpace(measurement.DeviceId))
        {
            return "Sensor id is missing.";
        }

        if (measurement.Type != "temperature")
        {
            return "Invalid measurement type.";
        }

        if (measurement.Location != "inside")
        {
            return "Invalid location.";
        }

        if (measurement.Unit != "°C")
        {
            return "Invalid temperature unit.";
        }

        if (measurement.Value == null)
        {
            return "Temperature value is missing.";
        }

        if (!double.IsFinite(measurement.Value.Value))
        {
            return "Invalid temperature value.";
        }

        if (measurement.Value < 0)
        {
            return "Temperature cannot be negative.";
        }

        if (measurement.Timestamp == null)
        {
            return "Timestamp is missing.";
        }

        _repository.Add(measurement);

        return null;
    }

    public InsideTemperatureMeasurement? GetLatest()
    {
        return _repository.GetLatest();
    }
}