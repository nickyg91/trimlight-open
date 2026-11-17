using Trimlight.Models.Devices;
using Trimlight.Models.Enums;

namespace Trimlight.Application.Services.Interfaces;

public interface IDeviceService
{
    Task<List<DeviceModel>> GetAllDevices(CancellationToken ctx);
    Task<DeviceModel?> GetDeviceById(int id, CancellationToken ctx);
    Task<DeviceModel?> UpdateDeviceName(int id, string name, CancellationToken ctx);
    Task<DeviceModel?> UpdateDeviceState(int id, SwitchState state, CancellationToken ctx);
    Task<DeviceModel?> UpdateDeviceEffect(int id, DeviceEffect effect, CancellationToken ctx);
}