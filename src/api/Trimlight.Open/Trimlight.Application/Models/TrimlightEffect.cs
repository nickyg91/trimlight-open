using System.Text.Json.Serialization;
using Trimlight.Models.Enums;

namespace Trimlight.Application.Models;

public record TrimlightEffect
{
    public int Id { get; init; }
    public int? CustomEffectId { get; init; }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public BuiltInEffectMode? BuiltInEffectMode { get; init; }
    public EffectCategory EffectCategory { get; init; }
    public CustomEffectMode? CustomEffectMode { get; init; }
    public required string Name { get; init; }
    public int TrimlightEffectId { get; init; }
    public byte Speed  { get; init; }
    public byte Brightness  { get; init; }
    public int PixelLength { get; init; }
    public bool Reverse { get; init; }
}