using System.ComponentModel.DataAnnotations;

namespace MeasurementDevice.Api.Modulers.InsideTemperatureModule.Models;

public class InsideTemperatureMeasurement
{
    [Required] public string DeviceId { get; set; } = string.Empty;

    [Required] public string Type { get; set; } = string.Empty;

    [Required] public string Location { get; set; } = string.Empty;

    [Required, Range(0.0, double.MaxValue)] public double? Value { get; set; }

    [Required] public string Unit { get; set; } = string.Empty;

    [Required] public DateTimeOffset? Timestamp { get; set; }
}
