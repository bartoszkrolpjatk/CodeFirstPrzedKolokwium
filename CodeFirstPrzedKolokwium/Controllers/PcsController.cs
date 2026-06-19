using CodeFirstPrzedKolokwium.Services;
using Microsoft.AspNetCore.Mvc;

namespace CodeFirstPrzedKolokwium.Controllers;

[ApiController]
[Route("/api/[controller]")]
public class PcsController(IPcsService pcsService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> FindPcs()
    {
        return Ok(await pcsService.FindAllPcs());
    }

    [HttpGet("{int:id}/components")]
    public async Task<IActionResult> FindPcsComponents(int pcId)
    {
        try
        {
            
        }
    }
}