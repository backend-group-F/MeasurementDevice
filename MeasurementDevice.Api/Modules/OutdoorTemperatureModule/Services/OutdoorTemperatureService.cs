using MeasurementDevice.Api.Modules.OutdoorTemperatureModule.Models;
using MeasurementDevice.Api.Modules.OutdoorTemperatureModule.Repositories;

namespace MeasurementDevice.Api.Modules.OutdoorTemperatureModule.Services
{
    public class OutdoorTemperatureService : IOutdoorTemperatureService
    {
        private readonly IOutdoorTemperatureRepository _repository;

        public OutdoorTemperatureService(IOutdoorTemperatureRepository repository)
        {
            _repository = repository;
        }

        public bool AddMeasurement(OutdoorTemperatureRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.DeviceId))
                return false;

            if (double.IsNaN(request.Value) || double.IsInfinity(request.Value))
                return false;

            if (request.Unit != "°C")
                return false;

            if (request.Type != "temperature")
                return false;

            if (request.Location != "outside")
                return false;

            if (request.Timestamp == default)
                return false;

            var response = new OutdoorTemperatureResponse
            {
                DeviceId = request.DeviceId,
                Type = request.Type,
                Location = request.Location,
                Value = request.Value,
                Unit = request.Unit,
                Timestamp = request.Timestamp
            };

            _repository.Save(response);

            return true;
        }

        public OutdoorTemperatureResponse? GetLatestMeasurement()
        {
            return _repository.GetLatest();
        }
    }
}
