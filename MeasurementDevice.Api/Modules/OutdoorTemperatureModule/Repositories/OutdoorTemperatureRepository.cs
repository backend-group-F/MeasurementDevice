using MeasurementDevice.Api.Modules.OutdoorTemperatureModule.Models;

namespace MeasurementDevice.Api.Modules.OutdoorTemperatureModule.Repositories
{
    public class OutdoorTemperatureRepository : IOutdoorTemperatureRepository
    {
        private OutdoorTemperatureResponse? _latestMeasurement;

        public void Save(OutdoorTemperatureResponse measurement)
        {
            _latestMeasurement = measurement;
        }

        public OutdoorTemperatureResponse? GetLatest()
        {
            return _latestMeasurement;
        }
    }
}