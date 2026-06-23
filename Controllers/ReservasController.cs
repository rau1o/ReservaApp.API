using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReservaApp.API.DTOs;
using ReservaApp.API.Services;

namespace ReservaApp.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ReservasController(IReservaService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] ReservaQueryParams q) =>
        Ok(await service.GetAllAsync(q));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id) =>
        Ok(await service.GetByIdAsync(id));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] ReservaRequest dto)
    {
        var creada = await service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = creada.Id }, creada);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] ReservaRequest dto) =>
        Ok(await service.UpdateAsync(id, dto));

    [HttpPatch("{id:int}/estado")]
    public async Task<IActionResult> CambiarEstado(int id, [FromBody] CambiarEstadoRequest dto) =>
        Ok(await service.CambiarEstadoAsync(id, dto.Estado));
}

