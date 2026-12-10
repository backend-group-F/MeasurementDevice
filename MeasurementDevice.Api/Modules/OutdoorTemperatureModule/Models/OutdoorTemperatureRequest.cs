namespace MeasurementDevice.Api.Modules.OutdoorTemperatureModule.Models
{
    public class OutdoorTemperatureRequest
    {
        public string DeviceId { get; set; } = string.Empty;

        public string Type { get; set; } = string.Empty;

        public string Location { get; set; } = string.Empty;

        public double? Value { get; set; }

        public string Unit { get; set; } = string.Empty;

        public string Timestamp { get; set; } = string.Empty;
    }
}