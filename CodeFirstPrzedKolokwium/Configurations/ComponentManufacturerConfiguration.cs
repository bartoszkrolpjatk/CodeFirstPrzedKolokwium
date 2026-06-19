using CodeFirstPrzedKolokwium.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CodeFirstPrzedKolokwium.Configurations;

public class ComponentManufacturerConfiguration : IEntityTypeConfiguration<ComponentManufacturer>
{
    public void Configure(EntityTypeBuilder<ComponentManufacturer> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Abbreviation)
            .HasMaxLength(30);
        builder.Property(e => e.FullName)
            .HasMaxLength(300);
        builder.ToTable("ComponentManufacturers");

        builder.HasData(new List<ComponentManufacturer>
        {
            new()
            {
                Id = 1,
                Abbreviation = "Nvidia",
                FullName = "NVIDIA Corporation",
                FoundationDate = new DateOnly(1993, 4, 22)
            },
            new()
            {
                Id = 2,
                Abbreviation = "Intel",
                FullName = "Intel Corporation",
                FoundationDate = new DateOnly(1968, 7, 18)
            },
            new()
            {
                Id = 3,
                Abbreviation = "KSF",
                FullName = "Kingston Fury",
                FoundationDate = new DateOnly(2005, 1, 31)
            }
        });
    }
}