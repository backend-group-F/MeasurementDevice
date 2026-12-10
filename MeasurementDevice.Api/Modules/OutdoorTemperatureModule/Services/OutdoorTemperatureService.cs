
using MeasurementDevice.Api.Modules.OutdoorTemperatureModule.Models;
using MeasurementDevice.Api.Modules.OutdoorTemperatureModule.Repositories;
using System.Globalization;
using System.Text.RegularExpressions;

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

            // Reject missing measurement values
            if (request.Value == null)
                return false;

            // Reject invalid numerical values
            if (double.IsNaN(request.Value.Value) ||
                double.IsInfinity(request.Value.Value))
                return false;

            if (request.Unit != "°C")
                return false;

            if (request.Type != "temperature")
                return false;

            if (request.Location != "outside")
                return false;

            // Require ISO 8601 timestamp with timezone
            if (string.IsNullOrWhiteSpace(request.Timestamp))
                return false;

            bool hasTimezone = Regex.IsMatch(
                request.Timestamp,
                @"^\d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}(\.\d+)?(Z|[+-]\d{2}:\d{2})$",
                RegexOptions.IgnoreCase);

            if (!hasTimezone)
                return false;

            if (!DateTimeOffset.TryParse(
                request.Timestamp,
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var timestamp))
                return false;

            var response = new OutdoorTemperatureResponse
            {
                DeviceId = request.DeviceId,
                Type = request.Type,
                Location = request.Location,
                Value = request.Value.Value,
                Unit = request.Unit,
                Timestamp = timestamp,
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

