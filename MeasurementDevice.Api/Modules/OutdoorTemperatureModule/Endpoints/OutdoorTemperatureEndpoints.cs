using MeasurementDevice.Api.Modules.OutdoorTemperatureModule.Models;
using MeasurementDevice.Api.Modules.OutdoorTemperatureModule.Services;
using Microsoft.AspNetCore.Mvc;

namespace MeasurementDevice.Api.Modules.OutdoorTemperatureModule.Endpoints
{
    public static class OutdoorTemperatureEndpoints
    {
        public static void MapOutdoorTemperatureEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/measurements/outdoor/temperature");

            group.MapPost("/", (OutdoorTemperatureRequest request,
                IOutdoorTemperatureService service) =>
            {
                if (!service.AddMeasurement(request))
                    return Results.BadRequest("Invalid outdoor temperature data.");

                return Results.Ok("Measurement received successfully.");
            });

            group.MapGet("/", (IOutdoorTemperatureService service) =>
            {
                var measurement = service.GetLatestMeasurement();

                if (measurement == null)
                    return Results.NotFound("No outdoor temperature measurement found.");

                return Results.Ok(measurement);
            });
        }
    }
}