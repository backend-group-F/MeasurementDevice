// RFDL

using System.Text.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using MeasurementDevice.Api.Modules.InsideHumidityModule.Models;
using MeasurementDevice.Api.Modules.InsideHumidityModule.Services;

namespace MeasurementDevice.Api.Modules.InsideHumidityModule.Endpoints;

// ========================================
// Endpoints
// ========================================

public static class InsideHumidityEndpoints
{
    public static void MapInsideHumidityEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/measurements/indoor/humidity");

        group.MapPost("", SaveMeasurement)
            .Accepts<InsideHumidityRequest>("application/json");

        group.MapGet("", GetLatest);
    }

    // ========================================
    // POST - Receive Measurement
    // ========================================

    private static async Task<IResult> SaveMeasurement(
        HttpRequest httpRequest,
        IInsideHumidityService service)
    {
        InsideHumidityRequest? request;

        if (!httpRequest.HasJsonContentType())
            return Results.BadRequest("Measurement data must be JSON.");

        // Catch invalid JSON before it reaches our service.
        try
        {
            request = await httpRequest.ReadFromJsonAsync<InsideHumidityRequest>();
        }
        catch (JsonException)
        {
            return Results.BadRequest("Measurement data contains invalid JSON or field values.");
        }

        if (request == null)
            return Results.BadRequest("Measurement data is missing.");

        var error = service.SaveMeasurement(request);

        if (error != null)
            return Results.BadRequest(error);

        return Results.Ok("Measurement received successfully.");
    }

    // ========================================
    // GET - Retrieve Measurement
    // ========================================

    private static IResult GetLatest(IInsideHumidityService service)
    {
        var measurement = service.GetLatest();

        if (measurement == null)
            return Results.NotFound("No indoor humidity measurement found.");

        return Results.Ok(measurement);
    }
}
