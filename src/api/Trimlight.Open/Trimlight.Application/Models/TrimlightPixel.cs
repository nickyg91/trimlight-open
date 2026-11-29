namespace Trimlight.Application.Models;

public record TrimlightPixel
{
    public int Id { get; init; }
    public int Index { get; init; }
    public int Count { get; init; }
    public byte Red { get; init; } = 0;
    public byte Green { get; init; } = 0;
    public byte Blue { get; init; } = 0;
    public bool Disabled { get; init; }
}