// RFDL

using MeasurementDevice.Api.Modules.InsideHumidityModule.Models;

namespace MeasurementDevice.Api.Modules.InsideHumidityModule.Repositories;

// ========================================
// Repository Interface
// ========================================

public interface IInsideHumidityRepository
{
    void Save(InsideHumidityResponse measurement);

    InsideHumidityResponse? GetLatest();
}
