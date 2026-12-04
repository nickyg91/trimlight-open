using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Trimlight.Api.Endpoints;
using Trimlight.Api.Extensions;
using Trimlight.Application.Extensions;
using Trimlight.Infrastructure.Configuration;
using Trimlight.Infrastructure.Database.Context;
using Trimlight.Infrastructure.Extensions;
using Trimlight.Infrastructure.Integration.Extensions;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

string environment = builder.Environment.EnvironmentName;
builder.Configuration
    .AddJsonFile($"appsettings.{environment}.json")
    .AddJsonFile("appsettings.json")
    .AddEnvironmentVariables();

string secret = builder.Configuration["TRIMLIGHT_API_SECRET"]
                ?? throw new InvalidOperationException("TRIMLIGHT_API_SECRET is not set");
string clientId = builder.Configuration["TRIMLIGHT_CLIENT_ID"] ??
                  throw new InvalidOperationException("TRIMLIGHT_CLIENT_ID is not set");
string connectionString = (builder.Environment.IsDevelopment()
                              ? builder.Configuration.GetConnectionString("TrimlightOpen")
                              : builder.Configuration["TRIMLIGHT_CONNECTION_STRING"])
                          ?? throw new InvalidOperationException("TRIMLIGHT_CONNECTION_STRING is not set");

ApiSettings settings = new()
{
    ApiSecret = secret,
    ClientId = clientId
};

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
    options.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

builder.Services.AddSingleton(settings);
builder.Services.AddApiServices();
builder.Services.AddRefitClient(settings.BaseUrl);
builder.Services.AddTrimlightDatabase(connectionString);
builder.Services.AddApplicationServices();
builder.Services.AddPasskeys();
// Add services to the container.

WebApplication app = builder.Build();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app
    .MapDeviceEndpoints()
    .MapEffectEndpoints();


await using (AsyncServiceScope scope = app.Services.CreateAsyncScope())
{
    TrimlightOpenDbContext ctx = scope.ServiceProvider.GetRequiredService<TrimlightOpenDbContext>();
    await ctx.Database.MigrateAsync();
    ctx.Database.EnsureCreated();
}

app.Run();