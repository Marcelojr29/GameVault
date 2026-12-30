using GameVault.Api.Dtos;
using GameVault.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace GameVault.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LibraryController(ILibraryService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResponse<LibraryEntryResponse>>> GetAll([FromQuery] LibraryFilter filter) =>
        Ok(await service.GetAllAsync(filter));
    
    [HttpGet("stats")]
    public async Task<ActionResult<LibraryStatsResponse>> GetStats() =>
        Ok(await service.GetStatsAsync());
    
    [HttpGet("{id:int}")]
    public async Task<ActionResult<LibraryEntryResponse>> GetById(int id) =>
        Ok(await service.GetByIdAsync(id));
    
    [HttpPost]
    public async Task<ActionResult<LibraryEntryResponse>> Create(LibraryEntryCreateRequest request)
    {
        var created = await service.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<LibraryEntryResponse>> Update(int id, LibraryEntryRequest request) =>
        Ok(await service.UpdateAsync(id, request));
    
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await service.DeleteAsync(id);
        return NoContent();
    }
}
