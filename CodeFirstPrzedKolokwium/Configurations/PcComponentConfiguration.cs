using CodeFirstPrzedKolokwium.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CodeFirstPrzedKolokwium.Configurations;

public class PcComponentConfiguration : IEntityTypeConfiguration<PcComponent>
{
    public void Configure(EntityTypeBuilder<PcComponent> builder)
    {
        builder.HasKey(e => new {e.PcId, e.ComponentCode});
        builder.HasOne(e => e.Pc)
            .WithMany(e => e.PcComponents)
            .HasForeignKey(e => e.PcId);
        builder.HasOne(e => e.Component)
            .WithMany(e => e.PcComponents)
            .HasForeignKey(e => e.ComponentCode);
        builder.ToTable("PcComponents");

        builder.HasData(new List<PcComponent>
        {
            new()
            {
                PcId = 1,
                ComponentCode = "GPU0000001",
                Amount = 2
            },
            new()
            {
                PcId = 2,
                ComponentCode = "RAM0000001",
                Amount = 2
            },
            new()
            {
                PcId = 1,
                ComponentCode = "CPU0000001",
                Amount = 1
            },
            new()
            {
                PcId = 3,
                ComponentCode = "GPU0000001",
                Amount = 9
            }
        });
    }
}