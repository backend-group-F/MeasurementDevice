// RFDL

namespace MeasurementDevice.Api.Modules.InsideHumidityModule.Models;

// ========================================
// Request Model
// ========================================

// Data we receive from the relay application.
public class InsideHumidityRequest
{
    public string? DeviceId { get; set; }
    public string? Type { get; set; }
    public string? Location { get; set; }

    // We use double? so a missing value doesn't become 0.
    public double? Value { get; set; }

    public string? Unit { get; set; }

    // We keep this as text so we can check if a timezone was provided.
    public string? Timestamp { get; set; }
}
