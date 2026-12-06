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

var app = builder.Build();
app.MapOpenApi();
app.UseCors();
app.UseAuthorization();
app.UseHttpsRedirection();

app.Run();
