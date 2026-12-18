using MeasurementDevice.Api.Modules.OutdoorTemperatureModule.Models;

namespace MeasurementDevice.Api.Modules.OutdoorTemperatureModule.Repositories
{
    public interface IOutdoorTemperatureRepository
    {
        void Save(OutdoorTemperatureResponse measurement);

        OutdoorTemperatureResponse? GetLatest();
    }
}
