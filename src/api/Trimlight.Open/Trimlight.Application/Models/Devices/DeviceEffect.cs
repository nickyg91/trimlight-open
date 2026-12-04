namespace Trimlight.Application.Models.Devices;

public record DeviceEffect
{
    public int Id { get; init; }
    public string? Name { get; init; }
    public byte Speed { get; init; }
    public byte Brightness { get; init; }
    public byte PixelLength { get; init; }
    public bool IsReversed { get; init; }
    public bool IsCustomEffect { get; init; }
    public List<PixelModel> Pixels { get; init; } = [];
}