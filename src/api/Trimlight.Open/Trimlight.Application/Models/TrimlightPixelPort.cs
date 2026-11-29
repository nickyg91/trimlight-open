using Trimlight.Infrastructure.Database.Context.Entities;

namespace Trimlight.Application.Models;

public record TrimlightPixelPort
{
    public TrimlightPixelPort() { }
    
    public TrimlightPixelPort(PixelPortEntity entity)
    {
        Id =  entity.Id;
        Start = entity.Start;
        End = entity.End;
        TrimlightPortId = entity.TrimlightPortId;
    }
    
    public int Id { get; init; }
    public int Start { get; init; }
    public int End { get; init; }
    public int TrimlightPortId  { get; init; }
}