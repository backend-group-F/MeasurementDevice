using Xunit;
using MeasurementDevice.Api.Modules.InsideTemperatureModule.Models;
using MeasurementDevice.Api.Modules.InsideTemperatureModule.Repositories;
using MeasurementDevice.Api.Modules.InsideTemperatureModule.Services;

namespace MeasurementDevice.Tests;

public class InsideTemperatureTests
{
    [Fact]
    public void ValidTemperature_ShouldBeSaved()
    {
    
        var repository = new InsideTemperatureRepository();
        var service = new InsideTemperatureService(repository);

        var measurement = new InsideTemperatureMeasurement
        {
            DeviceId = "sensor01",
            Type = "temperature",
            Location = "inside",
            Value = 22.5,
            Unit = "°C",
            Timestamp = DateTimeOffset.UtcNow
        };


        var error = service.Register(measurement);
        var latest = service.GetLatest();

        Assert.Null(error);
        Assert.NotNull(latest);
        Assert.Equal(22.5, latest.Value);
        Assert.Equal("°C", latest.Unit);
        Assert.Equal(measurement.Timestamp, latest.Timestamp);
    }

    [Fact]
    public void InvalidTemperature_ShouldNotBeSaved()
    {
        var repository = new InsideTemperatureRepository();
        var service = new InsideTemperatureService(repository);

        var validMeasurement = new InsideTemperatureMeasurement
        {
            DeviceId = "sensor01",
            Type = "temperature",
            Location = "inside",
            Value = 22.5,
            Unit = "°C",
            Timestamp = DateTimeOffset.UtcNow
        };

        service.Register(validMeasurement);

        var invalidMeasurement = new InsideTemperatureMeasurement
        {
            DeviceId = "sensor01",
            Type = "temperature",
            Location = "inside",
            Value = -10,
            Unit = "°C",
            Timestamp = DateTimeOffset.UtcNow
        };

      
        var error = service.Register(invalidMeasurement);
        var latest = service.GetLatest();

        Assert.NotNull(error);
        Assert.NotNull(latest);
        Assert.Equal(22.5, latest.Value);
        Assert.Equal(validMeasurement.Timestamp, latest.Timestamp);
    }
}
