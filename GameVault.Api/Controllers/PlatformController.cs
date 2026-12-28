using GameVault.Api.Dtos;
using GameVault.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace GameVault.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PlatformsController(IPlatformService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<PlatformResponse>>> GetAll() =>
        Ok(await service.GetAllAsync());
    
    [HttpGet("{id:int}")]
    public async Task<ActionResult<PlatformResponse>> GetById(int id) =>
        Ok(await service.GetByIdAsync(id));
    
    [HttpPost]
    public async Task<ActionResult<PlatformResponse>> Create(PlatformRequest request)
    {
        var created = await service.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<PlatformResponse>> Update(int id, PlatformRequest request) =>
        Ok(await service.UpdateAsync(id, request));
    
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await service.DeleteAsync(id);
        return NoContent();
    }
}
