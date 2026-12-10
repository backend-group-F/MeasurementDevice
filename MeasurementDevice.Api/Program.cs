// RFDL - Indoor Humidity Module
using MeasurementDevice.Api.Modules.InsideHumidityModule.Endpoints;
using MeasurementDevice.Api.Modules.InsideHumidityModule.Repositories;
using MeasurementDevice.Api.Modules.InsideHumidityModule.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddValidation();
builder.Services.AddOpenApi();
builder.Services.AddAuthorization();
builder.Services.AddCors(x =>
{
    x.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin();
        policy.AllowAnyMethod();
        policy.AllowAnyHeader();
    });

});

// RFDL - Register Indoor Humidity Module
builder.Services.AddSingleton<IInsideHumidityRepository, InsideHumidityRepository>();
builder.Services.AddScoped<IInsideHumidityService, InsideHumidityService>();

var app = builder.Build();
app.MapOpenApi();
app.UseCors();
app.UseAuthorization();
app.UseHttpsRedirection();

// RFDL - Map Indoor Humidity Endpoints
app.MapInsideHumidityEndpoints();

app.Run();
