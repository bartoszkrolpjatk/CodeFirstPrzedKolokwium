using CodeFirstPrzedKolokwium.Models.Dtos;

namespace CodeFirstPrzedKolokwium.Services;

public interface IPcsService
{
    public Task<List<PcDto>> FindAllPcs();
    public Task<List<
}