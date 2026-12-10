// RFDL

using MeasurementDevice.Api.Modules.InsideHumidityModule.Models;

namespace MeasurementDevice.Api.Modules.InsideHumidityModule.Services;

// ========================================
// Service Interface
// ========================================

public interface IInsideHumidityService
{
    string? SaveMeasurement(InsideHumidityRequest request);

    InsideHumidityResponse? GetLatest();
}
