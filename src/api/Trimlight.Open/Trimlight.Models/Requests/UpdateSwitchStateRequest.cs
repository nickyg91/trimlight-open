using System.Text.Json.Serialization;
using Trimlight.Models.Enums;

namespace Trimlight.Models.Requests;

public record UpdateSwitchStateRequest
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public SwitchState State { get; init; }
}