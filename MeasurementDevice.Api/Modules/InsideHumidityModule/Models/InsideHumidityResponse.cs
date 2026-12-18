// RFDL

using System;

namespace MeasurementDevice.Api.Modules.InsideHumidityModule.Models;

// ========================================
// Response Model
// ========================================

// Data we store and return after checking that the measurement is valid.
public class InsideHumidityResponse
{
    public required string DeviceId { get; init; }
    public required string Type { get; init; }
    public required string Location { get; init; }
    public required double Value { get; init; }
    public required string Unit { get; init; }

    // Stores the date, time and timezone offset.
    public required DateTimeOffset Timestamp { get; init; }
}
