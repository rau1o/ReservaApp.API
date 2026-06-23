using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReservaApp.API.DTOs;
using ReservaApp.API.Services;

namespace ReservaApp.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ServiciosController(IServicioService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] bool soloActivos = true) =>
        Ok(await service.GetAllAsync(soloActivos));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id) =>
        Ok(await service.GetByIdAsync(id));

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([FromBody] ServicioRequest dto)
    {
        var creado = await service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = creado.Id }, creado);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(int id, [FromBody] ServicioRequest dto) =>
        Ok(await service.UpdateAsync(id, dto));

    [HttpPatch("{id:int}/toggle")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Toggle(int id)
    {
        await service.ToggleActivoAsync(id);
        return NoContent();
    }
}