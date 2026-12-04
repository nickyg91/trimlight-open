using System.Text.Json.Serialization;

namespace Trimlight.Models.Requests;

public record UpdateSwitchStateRequest
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public SwitchState State { get; init; }
}