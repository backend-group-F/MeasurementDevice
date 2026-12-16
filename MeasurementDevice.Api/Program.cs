using MeasurementDevice.Api.Modulers.InsideTemperatureModule.Endpoints;
using MeasurementDevice.Api.Modulers.InsideTemperatureModule.Repositories;
using MeasurementDevice.Api.Modulers.InsideTemperatureModule.Services;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddValidation();
builder.Services.AddOpenApi();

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

var app = builder.Build();

app.MapOpenApi();
app.UseCors();
app.UseHttpsRedirection();

app.MapInsideTemperatureEndpoints();

app.Run();


