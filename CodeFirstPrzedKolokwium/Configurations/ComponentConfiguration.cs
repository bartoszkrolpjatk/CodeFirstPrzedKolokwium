using CodeFirstPrzedKolokwium.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CodeFirstPrzedKolokwium.Configurations;

public class ComponentConfiguration : IEntityTypeConfiguration<Component>
{
    public void Configure(EntityTypeBuilder<Component> builder)
    {
        builder.HasKey(e => e.Code);
        builder.Property(e => e.Code)
            .HasMaxLength(10)
            .IsFixedLength();
        builder.Property(e => e.Name)
            .HasMaxLength(300);
        builder.HasOne(e => e.ComponentManufacturer)
            .WithMany(e => e.Components)
            .HasForeignKey(e => e.ComponentManufacturersId);
        builder.HasOne(e => e.ComponentType)
            .WithMany(e => e.Components)
            .HasForeignKey(e => e.ComponentTypesId);
        builder.ToTable("Components");

        builder.HasData(new List<Component>
        {
            new()
            {
                Code = "GPU0000001",
                Name = "GeForce RTX 4070",
                Description = "Nvidia graphics card from",
                ComponentManufacturersId = 1,
                ComponentTypesId = 1
            },
            new()
            {
                Code = "CPU0000001",
                Name = "IntelCore i5 5041",
                Description = "aowdulaiwuhd",
                ComponentManufacturersId = 2,
                ComponentTypesId = 2
            },
            new()
            {
                Code = "RAM0000001",
                Name = "Kingston 32GB",
                Description = "aowdulaiwuhd",
                ComponentManufacturersId = 3,
                ComponentTypesId = 3
            }
        });
    }
}