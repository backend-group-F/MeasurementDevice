using MeasurementDevice.Api.Modules.OutdoorTemperatureModule.Models;

namespace MeasurementDevice.Api.Modules.OutdoorTemperatureModule.Services
{
    public interface IOutdoorTemperatureService
    {
        bool AddMeasurement(OutdoorTemperatureRequest request);

        OutdoorTemperatureResponse? GetLatestMeasurement();
    }
}
