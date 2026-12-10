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

    // Replace the previous measurement.
    public void Save(InsideHumidityResponse measurement)
    {
        _latestMeasurement = measurement;
    }

    // Get the last saved measurement.
    public InsideHumidityResponse? GetLatest()
    {
        return _latestMeasurement;
    }
}
