using Back_test.Business.DTOs;
using Back_test.Business.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Back_test.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ArticuloController : ControllerBase
{
    private readonly IArticuloService _articuloService;

    public ArticuloController(IArticuloService articuloService)
    {
        _articuloService = articuloService;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<ArticuloDTO>>> GetAll()
    {
        var articulos = await _articuloService.GetAllAsync();
        return Ok(articulos);
    }

    [HttpGet("{id}")]
    [AllowAnonymous]
    public async Task<ActionResult<ArticuloDTO>> GetById(int id)
    {
        var articulo = await _articuloService.GetByIdAsync(id);
        if (articulo == null)
            return NotFound();

        return Ok(articulo);
    }

    [HttpGet("tienda/{tiendaId}")]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<ArticuloDTO>>> GetByTienda(int tiendaId)
    {
        var articulos = await _articuloService.GetByTiendaAsync(tiendaId);
        return Ok(articulos);
    }

    [HttpPost]
    public async Task<ActionResult<ArticuloDTO>> Create([FromBody] ArticuloCreateDTO articuloDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var articulo = await _articuloService.CreateAsync(articuloDto);
        // 201 Created con Location explícita
        var location = $"/api/Articulo/{articulo.ArticuloId}";
        return Created(location, articulo);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] ArticuloUpdateDTO articuloDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            await _articuloService.UpdateAsync(id, articuloDto);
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
            await _articuloService.DeleteAsync(id);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }
}
