using Back_test.Business.DTOs;
using Back_test.Business.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Back_test.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TiendaController : ControllerBase
{
    private readonly ITiendaService _tiendaService;

    public TiendaController(ITiendaService tiendaService)
    {
        _tiendaService = tiendaService;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<TiendaDTO>>> GetAll()
    {
        var tiendas = await _tiendaService.GetAllAsync();
        return Ok(tiendas);
    }

    [HttpGet("{id}")]
    [AllowAnonymous]
    public async Task<ActionResult<TiendaDTO>> GetById(int id)
    {
        var tienda = await _tiendaService.GetByIdAsync(id);
        if (tienda == null)
            return NotFound();

        return Ok(tienda);
    }

    [HttpPost]
    [AllowAnonymous]

    public async Task<ActionResult<TiendaDTO>> Create([FromBody] TiendaCreateDTO tiendaDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var tienda = await _tiendaService.CreateAsync(tiendaDto);
        // 201 Created con Location explícita
        var location = $"/api/Tienda/{tienda.TiendaId}";
        return Created(location, tienda);
    }

    [HttpPut("{id}")]
    [AllowAnonymous]
    public async Task<IActionResult> Update(int id, [FromBody] TiendaUpdateDTO tiendaDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            await _tiendaService.UpdateAsync(id, tiendaDto);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await _tiendaService.DeleteAsync(id);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }
}
