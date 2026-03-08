using Microsoft.EntityFrameworkCore;
using PartyStockApi.Models;

namespace PartyStockApi.Data;

public class AppDbContext : DbContext
{
    public DbSet<Client> Clients { get; set; }

    public DbSet<Event> Events { get; set; }

    public DbSet<MaterialType> MaterialTypes { get; set; }

    public DbSet<MaterialItem> MaterialItems { get; set; }

    public DbSet<EventMaterial> EventMaterials { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }
}