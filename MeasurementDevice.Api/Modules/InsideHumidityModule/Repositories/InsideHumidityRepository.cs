// RFDL

using MeasurementDevice.Api.Modules.InsideHumidityModule.Models;

namespace MeasurementDevice.Api.Modules.InsideHumidityModule.Repositories;

// ========================================
// Repository
// ========================================

public class InsideHumidityRepository : IInsideHumidityRepository
{
    // Empty until we receive our first valid measurement.
    private InsideHumidityResponse? _latestMeasurement;

    // Synchronize access to the stored measurement.
    private readonly object _lock = new();

    // Save the measurement only if it is newer than the stored measurement.
    public void Save(InsideHumidityResponse measurement)
    {
        lock (_lock)
        {
            if (_latestMeasurement == null ||
                measurement.Timestamp > _latestMeasurement.Timestamp)
            {
                _latestMeasurement = measurement;
            }
        }
    }

    // Get the latest measurement according to its timestamp.
    public InsideHumidityResponse? GetLatest()
    {
        lock (_lock)
        {
            return _latestMeasurement;
        }
    }
}

