namespace Trimlight.Application.Models.Devices;

public record PixelModel
{
    public int Id { get; init; }
    public int Index { get; init; }
    public int Count { get; init; }
    public bool IsDisabled { get; init; }
    public byte Red { get; init; }
    public byte Green { get; init; }
    public byte Blue { get; init; }
}