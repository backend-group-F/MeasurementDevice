
using MeasurementDevice.Api.Modules.InsideHumidityModule.Endpoints;
using MeasurementDevice.Api.Modules.InsideHumidityModule.Repositories;
using MeasurementDevice.Api.Modules.InsideHumidityModule.Services;

using MeasurementDevice.Api.Modules.InsideTemperatureModule.Endpoints;
using MeasurementDevice.Api.Modules.InsideTemperatureModule.Repositories;
using MeasurementDevice.Api.Modules.InsideTemperatureModule.Services;

using MeasurementDevice.Api.Modules.OutdoorTemperatureModule.Endpoints;
using MeasurementDevice.Api.Modules.OutdoorTemperatureModule.Repositories;
using MeasurementDevice.Api.Modules.OutdoorTemperatureModule.Services;

var builder = WebApplication.CreateBuilder(args);

// API
builder.Services.AddValidation();
builder.Services.AddOpenApi();

// CORS
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin();
        policy.AllowAnyMethod();
        policy.AllowAnyHeader();
    });
});

// Inomhus luftfuktighet
builder.Services.AddSingleton<IInsideHumidityRepository, InsideHumidityRepository>();
builder.Services.AddScoped<IInsideHumidityService, InsideHumidityService>();

// Inomhustemperatur
builder.Services.AddSingleton<InsideTemperatureRepository>();
builder.Services.AddScoped<InsideTemperatureService>();

// Utomhustemperatur
builder.Services.AddSingleton<IOutdoorTemperatureRepository, OutdoorTemperatureRepository>();
builder.Services.AddScoped<IOutdoorTemperatureService, OutdoorTemperatureService>();

var app = builder.Build();

// Middleware
app.UseHttpsRedirection();
app.UseCors();

// Dashboard
app.UseDefaultFiles();
app.UseStaticFiles();

// OpenAPI
app.MapOpenApi();

// Endpoints
app.MapInsideTemperatureEndpoints();
app.MapOutdoorTemperatureEndpoints();
app.MapInsideHumidityEndpoints();

app.Run();
