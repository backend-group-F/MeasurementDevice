using MeasurementDevice.Api.Modules.InsideTemperatureModule.Models;

namespace MeasurementDevice.Api.Modules.InsideTemperatureModule.Repositories;

public class InsideTemperatureRepository
{
    private readonly List<InsideTemperatureMeasurement> _measurements = [];

    public void Add(InsideTemperatureMeasurement measurement)
    {
        _measurements.Add(measurement);
    }

    public InsideTemperatureMeasurement? GetLatest()
    {
        return _measurements.LastOrDefault();
    }
}