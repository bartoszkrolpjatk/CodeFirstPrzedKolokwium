using CodeFirstPrzedKolokwium.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CodeFirstPrzedKolokwium.Configurations;

public class ComponentTypeConfiguration : IEntityTypeConfiguration<ComponentType>
{
    public void Configure(EntityTypeBuilder<ComponentType> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Abbreviation)
            .HasMaxLength(30);
        builder.Property(e => e.Name)
            .HasMaxLength(150);
        builder.ToTable("ComponentTypes");

        builder.HasData(new List<ComponentType>
        {
            new()
            {
                Id = 1,
                Abbreviation = "GPU",
                Name = "Graphics Processing Unit"
            },
            new()
            {
                Id = 2,
                Abbreviation = "CPU",
                Name = "Central Processing Unit"
            },
            new()
            {
                Id = 3,
                Abbreviation = "RAM",
                Name = "Random Access Memory"
            }
        });
    }
}