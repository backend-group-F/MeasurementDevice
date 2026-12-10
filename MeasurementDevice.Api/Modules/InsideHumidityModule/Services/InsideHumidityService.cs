// RFDL

using System;
using System.Globalization;
using System.Text.RegularExpressions;
using MeasurementDevice.Api.Modules.InsideHumidityModule.Models;
using MeasurementDevice.Api.Modules.InsideHumidityModule.Repositories;

namespace MeasurementDevice.Api.Modules.InsideHumidityModule.Services;

// ========================================
// Service
// ========================================

public class InsideHumidityService : IInsideHumidityService
{
    private readonly IInsideHumidityRepository _repository;

    public InsideHumidityService(IInsideHumidityRepository repository)
    {
        _repository = repository;
    }

    // ========================================
    // Check and Save Measurement
    // ========================================

    public string? SaveMeasurement(InsideHumidityRequest request)
    {
        if (request == null)
            return "Measurement data is missing.";

        // Check the device ID.
        if (string.IsNullOrWhiteSpace(request.DeviceId))
            return "Device ID is required.";

        // Make sure this is an indoor humidity measurement.
        if (request.Type != "humidity")
            return "Measurement type must be humidity.";

        if (request.Location != "inside")
            return "Measurement location must be inside.";

        // Check that we received a valid number.
        if (request.Value is not double value || !double.IsFinite(value))
            return "Measurement value must be a valid number.";

        // Humidity cannot be below 0 or above 100.
        if (value < 0 || value > 100)
            return "Humidity must be between 0 and 100 percent.";

        // Humidity is measured in percent.
        if (request.Unit != "%")
            return "Measurement unit must be %.";

        // Check the date, time and timezone before saving.
        var timestampText = request.Timestamp;

        if (string.IsNullOrWhiteSpace(timestampText))
            return "Timestamp is required.";

        if (!Regex.IsMatch(timestampText,
            @"^\d{4}-\d{2}-\d{2}[ T]\d{2}:\d{2}(:\d{2}(\.\d{1,7})?)? ?(Z|[+-]\d{2}:\d{2})\z"))
            return "Timestamp must contain a valid date, time and timezone.";

        if (!DateTimeOffset.TryParse(timestampText,
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out var timestamp))
            return "Timestamp is invalid.";

        // Everything has passed. We can now save the measurement.
        var measurement = new InsideHumidityResponse
        {
            DeviceId = request.DeviceId,
            Type = request.Type,
            Location = request.Location,
            Value = value,
            Unit = request.Unit,
            Timestamp = timestamp
        };

        _repository.Save(measurement);

        return null;
    }

    // ========================================
    // Get Latest Measurement
    // ========================================

    public InsideHumidityResponse? GetLatest()
    {
        return _repository.GetLatest();
    }
}
