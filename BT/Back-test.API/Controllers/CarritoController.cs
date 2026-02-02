using Back_test.Business.DTOs;
using Back_test.Business.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Back_test.API.Controllers;

[ApiController]
[Route("api/[controller]")]

public class CarritoController : ControllerBase
{
    private readonly ICarritoService _carritoService;

    public CarritoController(ICarritoService carritoService)
    {
        _carritoService = carritoService;
    }

    private int GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
            throw new UnauthorizedAccessException("Usuario no autenticado");
        return userId;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<CarritoResponseDTO>> GetCarrito()
    {
        try
        {
            var clienteId = GetCurrentUserId();
            var carrito = await _carritoService.GetCarritoAsync(clienteId);
            return Ok(carrito);
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized();
        }
    }

    [HttpPost("add")]
    [AllowAnonymous]
    public async Task<ActionResult<CarritoDetalleDTO>> AddItem([FromBody] CarritoItemDTO item)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            var clienteId = User.Identity?.IsAuthenticated == true
                ? GetCurrentUserId()
                : (item.ClienteId > 0 ? item.ClienteId : 1);
            var result = await _carritoService.AddItemAsync(clienteId, item);
            return Ok(result);
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (DbUpdateException ex)
        {
            var inner = ex.InnerException?.Message ?? ex.Message;
            if (inner.Contains("Clientes") && inner.Contains("FOREIGN KEY"))
                return BadRequest(new { message = "El cliente con el ID indicado no existe. Regístrate primero: POST /api/Auth/register con nombre, apellidos, direccion, email y password." });
            return BadRequest(new { message = inner });
        }
    }

    [HttpDelete("remove/{itemId}")]
    [AllowAnonymous]
    public async Task<IActionResult> RemoveItem(int itemId)
    {
        try
        {
            var clienteId = GetCurrentUserId();
            await _carritoService.RemoveItemAsync(clienteId, itemId);
            return NoContent();
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpDelete("clear")]
    [AllowAnonymous]
    public async Task<IActionResult> ClearCarrito()
    {
        try
        {
            var clienteId = GetCurrentUserId();
            await _carritoService.ClearCarritoAsync(clienteId);
            return NoContent();
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized();
        }
    }

    [HttpPost("comprar")]
    [AllowAnonymous]
    public async Task<ActionResult<ClienteArticuloDTO>> Comprar([FromBody] CarritoItemDTO item)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            var clienteId = User.Identity?.IsAuthenticated == true
                ? GetCurrentUserId()
                : (item.ClienteId > 0 ? item.ClienteId : 1);
            var compra = await _carritoService.ComprarAsync(clienteId, item.ArticuloId, item.Cantidad);
            return Ok(compra);
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (DbUpdateException ex)
        {
            var inner = ex.InnerException?.Message ?? ex.Message;
            return BadRequest(new { message = inner });
        }
    }
}
