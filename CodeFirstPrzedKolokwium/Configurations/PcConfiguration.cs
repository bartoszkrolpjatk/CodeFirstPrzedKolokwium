using CodeFirstPrzedKolokwium.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CodeFirstPrzedKolokwium.Configurations;

public class PcConfiguration : IEntityTypeConfiguration<Pc>
{
    public void Configure(EntityTypeBuilder<Pc> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Name)
            .HasMaxLength(50);
        builder.Property(e => e.Weight)
            .HasColumnType("float(5)");
        builder.ToTable("PCs");

        builder.HasData(new List<Pc>
        {
            new()
            {
                Id = 1,
                Name = "Dell",
                Weight = 2000,
                Warranty = 3,
                CreatedAt = new DateTime(2026, 6, 16),
                Stock = 4
            },
            new()
            {
                Id = 2,
                Name = "Hp",
                Weight = 2500,
                Warranty = 2,
                CreatedAt = new DateTime(2026, 5, 26),
                Stock = 1
            },
            new()
            {
                Id = 3,
                Name = "Asus",
                Weight = 3000,
                Warranty = 10,
                CreatedAt = new DateTime(2025, 1, 10),
                Stock = 10
            },
        });
    }
}