using APBD_7.DTOs;
using APBD_7.Services;
using Microsoft.AspNetCore.Mvc;

namespace APBD_7.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PcsController : ControllerBase
{
    private readonly IPcService _pcService;

    public PcsController(IPcService pcService)
    {
        _pcService = pcService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PcDto>>> GetPcs()
    {
        var pcs = await _pcService.GetAllAsync();
        return Ok(pcs);
    }

    [HttpGet("{id}/components")]
    public async Task<ActionResult<PcWithComponentsDto>> GetPcComponents(int id)
    {
        var pc = await _pcService.GetByIdWithComponentsAsync(id);
        if (pc == null)
        {
            return NotFound();
        }
        return Ok(pc);
    }

    [HttpPost]
    public async Task<ActionResult<PcDto>> CreatePc(PcCreateDto dto)
    {
        var created = await _pcService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetPcComponents), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<PcDto>> UpdatePc(int id, PcUpdateDto dto)
    {
        var updated = await _pcService.UpdateAsync(id, dto);
        if (updated == null)
        {
            return NotFound();
        }
        return Ok(updated);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletePc(int id)
    {
        var deleted = await _pcService.DeleteAsync(id);
        if (!deleted)
        {
            return NotFound();
        }
        return NoContent();
    }
}
