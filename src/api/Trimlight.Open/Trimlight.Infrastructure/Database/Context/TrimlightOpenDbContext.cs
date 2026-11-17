using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Trimlight.Infrastructure.Database.Context.Entities;

namespace Trimlight.Infrastructure.Database.Context;

public class TrimlightOpenDbContext : DbContext
{
    public TrimlightOpenDbContext()
    {
        
    }
    
    public TrimlightOpenDbContext(DbContextOptions options) : base(options)
    {
    }

    public DbSet<DeviceEntity> Devices { get; set; }
    public DbSet<PixelEntity> Pixels { get; set; }
    public DbSet<PixelPortEntity> PixelPorts { get; set; }
    public DbSet<DeviceEffectEntity> DeviceEffects { get; set; }
    public DbSet<CustomEffectEntity> CustomEffects { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetAssembly(typeof(TrimlightOpenDbContext))!);
        base.OnModelCreating(modelBuilder);
    }
}