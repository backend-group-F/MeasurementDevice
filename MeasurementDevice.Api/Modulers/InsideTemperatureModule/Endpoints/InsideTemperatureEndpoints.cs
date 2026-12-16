using MeasurementDevice.Api.Modulers.InsideTemperatureModule.Models;
using MeasurementDevice.Api.Modulers.InsideTemperatureModule.Services;

namespace MeasurementDevice.Api.Modulers.InsideTemperatureModule.Endpoints;

public static class InsideTemperatureEndpoints
{
    public static void MapInsideTemperatureEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/measurements/inside/temperature");

        group.MapPost("", (InsideTemperatureMeasurement measurement, InsideTemperatureService service) =>
        {
            var error = service.Register(measurement);

            if (error != null)
            {
                return Results.BadRequest(error);
            }

            return Results.Created("/api/measurements/inside/temperature/latest", measurement);
        });

        group.MapGet("/latest", (InsideTemperatureService service) =>
        {
            var measurement = service.GetLatest();

            if (measurement == null)
            {
                return Results.NotFound();
            }

            return Results.Ok(measurement);
        });
    }
}