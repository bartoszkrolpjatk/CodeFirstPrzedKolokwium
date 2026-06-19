using CodeFirstPrzedKolokwium.Data;
using CodeFirstPrzedKolokwium.Models.Dtos;
using Microsoft.EntityFrameworkCore;

namespace CodeFirstPrzedKolokwium.Services;

public class PcsService(AppDbContext appDbContext) : IPcsService
{
    public async Task<List<PcDto>> FindAllPcs()
    {
        return await appDbContext.Pcs
            .Select(e => new PcDto
            {
                Id = e.Id,
                Name = e.Name,
                Weight = e.Weight,
                Warranty = e.Warranty,
                CreatedAt = e.CreatedAt,
                Stock = e.Stock
            })
            .ToListAsync();
    }
}