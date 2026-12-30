using GameVault.Api.Dtos;
using GameVault.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace GameVault.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GamesController(IGameService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResponse<GameResponse>>> GetAll([FromQuery] GameFilter filter) =>
        Ok(await service.GetAllAsync(filter));
    
    [HttpGet("{id:int}")]
    public async Task<ActionResult<GameResponse>> GetById(int id) =>
        Ok(await service.GetByIdAsync(id));
    
    [HttpPost]
    public async Task<ActionResult<GameResponse>> Create(GameRequest request)
    {
        var created = await service.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<GameResponse>> Update(int id, GameRequest request) =>
        Ok(await service.UpdateAsync(id, request));
    
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await service.DeleteAsync(id);
        return NoContent();
    }
}