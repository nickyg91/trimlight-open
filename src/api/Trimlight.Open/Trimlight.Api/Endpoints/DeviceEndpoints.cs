using Microsoft.AspNetCore.Mvc;
using Trimlight.Application.Models.Devices;
using Trimlight.Application.Requests;
using Trimlight.Application.Services.Interfaces;

namespace Trimlight.Api.Endpoints;

public static class DeviceEndpoints
{
    extension(WebApplication app)
    {
        public WebApplication MapDeviceEndpoints()
        {
            RouteGroupBuilder group = app.MapGroup("/api/device").WithTags("Devices").RequireAuthorization();

            group.MapGet("/",
                async (IDeviceService deviceService, CancellationToken cancellationToken) =>
                {
                    List<DeviceModel> devices = await deviceService.GetAllDevices(cancellationToken);
                    return Results.Ok(devices);
                });

            group.MapGet("/{id:int}",
                async (IDeviceService deviceService, CancellationToken cancellationToken, int id) =>
                {
                    DeviceModel? device = await deviceService.GetDeviceById(id, cancellationToken);
                    return device == null ? Results.NotFound() : Results.Ok(device);
                });

            group.MapPut("/{id:int}/name",
                async (IDeviceService deviceService, [FromBody] UpdateNameRequest request, int id,
                    CancellationToken ctx) =>
                {
                    DeviceModel? device = await deviceService.UpdateDeviceName(id, request.Name, ctx);
                    return device == null ? Results.NotFound() : Results.Ok(device);
                });
            
            group.MapPut("/{id:int}/state",
                async (IDeviceService deviceService, [FromBody] UpdateSwitchStateRequest request, int id,
                    CancellationToken ctx) =>
                {
                    DeviceModel? device = await deviceService.UpdateDeviceState(id, request.State, ctx);
                    return device == null ? Results.NotFound() : Results.Ok(device);
                });

            return app;
        }
    }
}