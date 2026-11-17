using Microsoft.EntityFrameworkCore;
using Trimlight.Application.Exceptions;
using Trimlight.Application.Services.Interfaces;
using Trimlight.Infrastructure.Database.Context;
using Trimlight.Infrastructure.Database.Context.Entities;
using Trimlight.Integration.Models.Request;
using Trimlight.Integration.Models.Request.Device;
using Trimlight.Integration.Models.Response;
using Trimlight.Integration.Models.Response.DeviceInformation;
using Trimlight.Integration.Refit.Api;
using Trimlight.Models.Devices;
using Trimlight.Models.Enums;

namespace Trimlight.Application.Services.Devices;

internal sealed class DeviceService(ITrimlightApiClient apiClient, TrimlightOpenDbContext dbContext) : IDeviceService
{
    public async Task<List<DeviceModel>> GetAllDevices(CancellationToken ctx)
    {
        List<DeviceEntity> deviceEntities = await dbContext.Devices.ToListAsync(ctx);
        GetDeviceListResponse response = await apiClient.GetDeviceList(ctx);
        Dictionary<string, DeviceEntity> deviceEntitiesDictionary = deviceEntities.ToDictionary(x => x.DeviceId);
        List<string> deviceIdsThatDoNotExistInDatabase =
            [.. response.Payload.Data.Select(x => x.DeviceId!).Except(deviceEntities.Select(x => x.DeviceId))];
        if (deviceIdsThatDoNotExistInDatabase.Count == 0)
        {
            return
            [
                .. deviceEntities.Select(x => new DeviceModel
                {
                    Name = x.DeviceName,
                    Id = x.Id,
                    ColorOrder = x.ColorOrder,
                    LightMode = x.SwitchState,
                    LightStatus = x.ConnectivityState
                })
            ];
        }
        
        List<DeviceEntity> devicesToAdd = [];
        foreach (Device device in response.Payload.Data)
        {
            if (deviceEntitiesDictionary.ContainsKey(device.DeviceId!))
            {
                continue;
            }

            //thread this at some point in a task.whenall, doing this serially is bad
            BasePayload<Device> deviceInformationPayload = await apiClient.GetDevice(new GetDeviceRequest
            {
                DeviceId = device.DeviceId!
            }, ctx);
            
            Device deviceInformation = deviceInformationPayload.Payload;
            
            devicesToAdd.Add(new DeviceEntity
            {
                DeviceId = device.DeviceId!,
                DeviceName = deviceInformation.Name,
                ConnectivityState = deviceInformation.Connectivity,
                ColorOrder = deviceInformation.ColorOrder!.Value,
                IsOn = true, //assume on for now
                SwitchState = deviceInformation.SwitchState,
                PixelPorts = deviceInformation.Ports?.Select(p => new PixelPortEntity
                {
                    Start = p.Start,
                    End = p.End,
                    TrimlightPortId = p.Id,
                }).ToList() ?? [],
            });
        }

        await dbContext.AddRangeAsync(devicesToAdd, ctx);
        await dbContext.SaveChangesAsync(ctx);
        
        return 
        [
            ..devicesToAdd.Select(x => new DeviceModel
            {
                Name = x.DeviceName,
                Id = x.Id,
                LightStatus = x.ConnectivityState,
                LightMode = x.SwitchState,
                ColorOrder = x.ColorOrder,
            })
        ];
    }

    public async Task<DeviceModel?> GetDeviceById(int id, CancellationToken ctx)
    {
        DeviceEntity? deviceEntity = await dbContext.Devices
            .Include(x => x.PixelPorts)
            .Include(x => x.DeviceEffect)
            .ThenInclude(x => x.CustomEffect)
            .ThenInclude(x => x.Pixels)
            .FirstOrDefaultAsync(x => x.Id == id, ctx);

        if (deviceEntity == null)
        {
            return null;
        }

        return new DeviceModel
        {
            Name = deviceEntity.DeviceName,
            Id = deviceEntity.Id,
            ColorOrder = deviceEntity.ColorOrder,
            Ports = [.. deviceEntity.PixelPorts.Select(p => new DevicePort
            {
                Id = p.Id,
                StartPort = p.Start,
                EndPort = p.End
            })],
            CurrentEffect = deviceEntity.DeviceEffect == null ? null : new DeviceEffect
            {
                Id = deviceEntity.DeviceEffect.Id,
                IsCustomEffect = deviceEntity.DeviceEffect.CustomEffect != null,
                Pixels = deviceEntity.DeviceEffect.CustomEffect != null ?
                [
                    ..deviceEntity.DeviceEffect.CustomEffect?.Pixels.Select(x => new PixelModel
                    {
                        Id = x.Id,
                        Index = x.Index,
                        Count = x.Count,
                        Red = x.Red,
                        Green = x.Green,
                        Blue = x.Blue,
                        IsDisabled = x.Disabled
                    })!
                ] : []
            },
            LightMode = deviceEntity.SwitchState,
            LightStatus = deviceEntity.ConnectivityState
        };
    }

    public async Task<DeviceModel?> UpdateDeviceName(int id, string name, CancellationToken ctx)
    {
        DeviceEntity? deviceEntity = await dbContext.Devices
            .FirstOrDefaultAsync(x => x.Id == id, ctx);
        if (deviceEntity == null)
        {
            return null;
        }

        BaseResponse resp = await apiClient.UpdateDevice(new BaseDeviceRequest<SetDeviceNameRequest>
        {
            DeviceId = deviceEntity.DeviceId,
            Payload = new SetDeviceNameRequest
            {
                Name = name
            }
        }, ctx);

        if (resp.Code == Code.Success)
        {
            // do the update
            deviceEntity.DeviceName = name;
            await dbContext.SaveChangesAsync(ctx);
        
            return new DeviceModel
            {
                Name = deviceEntity.DeviceName,
                Id = deviceEntity.Id,
                ColorOrder = deviceEntity.ColorOrder,
                LightMode = deviceEntity.SwitchState,
                LightStatus = deviceEntity.ConnectivityState
            };
        }
        
        throw new TrimlightApiErrorException($"An error occurred in the Trimlight API trying to set the device name to {name} for Id {id}.", resp.Code);
    }

    public async Task<DeviceModel?> UpdateDeviceState(int id, SwitchState state, CancellationToken ctx)
    {
        DeviceEntity? deviceEntity = await dbContext.Devices
            .FirstOrDefaultAsync(x => x.Id == id, ctx);
        if (deviceEntity == null)
        {
            return null;
        }

        BaseResponse resp = await apiClient.UpdateDevice(new BaseDeviceRequest<SetDeviceSwitchStateRequest>
        {
            DeviceId = deviceEntity.DeviceId,
            Payload = new SetDeviceSwitchStateRequest
            {
                SwitchState = (byte)state
            }
        }, ctx);

        if (resp.Code == Code.Success)
        {
            // do the update
            deviceEntity.SwitchState = state;
            await dbContext.SaveChangesAsync(ctx);
        
            return new DeviceModel
            {
                Name = deviceEntity.DeviceName,
                Id = deviceEntity.Id,
                ColorOrder = deviceEntity.ColorOrder,
                LightMode = deviceEntity.SwitchState,
                LightStatus = deviceEntity.ConnectivityState
            };
        }
        
        throw new TrimlightApiErrorException($"An error occurred in the Trimlight API trying to set the device switch state to {state} for Id {id}.", resp.Code);
    }

    public async Task<DeviceModel?> UpdateDeviceEffect(int id, DeviceEffect effect, CancellationToken ctx)
    {
        throw new NotImplementedException();
    }
}