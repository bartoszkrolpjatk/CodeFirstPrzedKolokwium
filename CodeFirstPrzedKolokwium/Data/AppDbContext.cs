using CodeFirstPrzedKolokwium.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace CodeFirstPrzedKolokwium.Data;

public class AppDbContext : DbContext
{
    
    public virtual DbSet<Pc> Pcs { get; set; }
    
    
    protected AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}