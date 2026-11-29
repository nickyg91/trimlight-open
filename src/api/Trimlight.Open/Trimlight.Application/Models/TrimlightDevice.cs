using Trimlight.Infrastructure.Database.Context.Entities;
using Trimlight.Models.Enums;

namespace Trimlight.Application.Models;

public record TrimlightDevice
{
    public TrimlightDevice(DeviceEntity entity)
    {
        DeviceId = entity.DeviceId;
        Name = entity.DeviceName;
        State = entity.ConnectivityState;
        IsOn = entity.IsOn;
        ColorOrder = entity.ColorOrder;
        PixelPorts = [.. entity.PixelPorts.Select(x => new TrimlightPixelPort(x))];
    }
    
    public string DeviceId { get; init; }
    public string Name { get; init; }
    public bool IsOn { get; init; }
    public ColorOrder ColorOrder { get; init; }
    public ConnectivityState State { get; init; }
    public List<TrimlightPixelPort>  PixelPorts { get; init; }
}