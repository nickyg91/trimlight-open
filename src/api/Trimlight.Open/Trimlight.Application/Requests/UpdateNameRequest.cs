using System.ComponentModel.DataAnnotations;

namespace Trimlight.Models.Requests;

public record UpdateNameRequest
{
    [MaxLength(64)]
    public required string Name { get; init; }
}