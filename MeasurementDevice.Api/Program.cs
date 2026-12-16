using System.Reflection;
using MeasurementDevice.Api.Modulers.InsideTemperatureModule.Endpoints;
using MeasurementDevice.Api.Modulers.InsideTemperatureModule.Repositories;
using MeasurementDevice.Api.Modulers.InsideTemperatureModule.Services;

using MeasurementDevice.Api.Modules.OutdoorTemperatureModule.Endpoints;
using MeasurementDevice.Api.Modules.OutdoorTemperatureModule.Repositories;
using MeasurementDevice.Api.Modules.OutdoorTemperatureModule.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddValidation();
builder.Services.AddOpenApi();
//builder.Services.AddAuthorization();

builder.Services.AddCors(x =>
{
    x.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin();
        policy.AllowAnyMethod();
        policy.AllowAnyHeader();
    });
});

builder.Services.AddSingleton<InsideTemperatureRepository>();
builder.Services.AddScoped<InsideTemperatureService>();

// Register OutdoorTemperature module
builder.Services.AddSingleton<IOutdoorTemperatureRepository, OutdoorTemperatureRepository>();
builder.Services.AddScoped<IOutdoorTemperatureService, OutdoorTemperatureService>();
var app = builder.Build();
app.MapOpenApi();
app.UseCors();
app.UseHttpsRedirection();
// Enable dashboard files from wwwroot
app.UseDefaultFiles();
app.UseStaticFiles();

//app.UseAuthorization();

app.MapInsideTemperatureEndpoints();
// Map OutdoorTemperature endpoints
app.MapOutdoorTemperatureEndpoints();

app.Run();
