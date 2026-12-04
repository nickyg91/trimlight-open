namespace Trimlight.Application.Models.Devices;

public record DevicePort
{
    public int Id { get; init; }
    public int StartPort { get; init; }
    public int EndPort { get; init; }
}