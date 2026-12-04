using Trimlight.Domain.Enums;

namespace Trimlight.Application.Models.Devices;

public record DeviceModel
{
    public int Id { get; init; }
    public required string Name { get; init; }
    public SwitchState LightMode { get; init; }
    public ConnectivityState LightStatus { get; init; }
    public ColorOrder ColorOrder { get; init; }
    public List<DevicePort>? Ports { get; init; }
    public DeviceEffect? CurrentEffect { get; init; }
}