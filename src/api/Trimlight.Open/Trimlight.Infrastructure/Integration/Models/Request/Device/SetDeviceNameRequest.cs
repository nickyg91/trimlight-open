namespace Trimlight.Integration.Models.Request.Device;

public record SetDeviceNameRequest
{
    public required string Name { get; init; }
}