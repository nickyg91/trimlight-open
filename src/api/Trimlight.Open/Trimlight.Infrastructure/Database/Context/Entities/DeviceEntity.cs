using Trimlight.Models.Enums;

namespace Trimlight.Infrastructure.Database.Context.Entities;

public class DeviceEntity : BaseEntity
{
    public required string DeviceId { get; set; }
    public required string DeviceName { get; set; }
    public bool IsOn { get; set; }
    public SwitchState SwitchState { get; set; }
    public ConnectivityState ConnectivityState { get; set; }
    public ColorOrder ColorOrder { get; set; }
    public List<PixelPortEntity> PixelPorts { get; set; } = [];
    public DeviceEffectEntity? DeviceEffect { get; set; }
}