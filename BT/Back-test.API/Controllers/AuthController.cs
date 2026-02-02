using Back_test.Business.DTOs;
using Back_test.Business.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Back_test.API.Controllers;


[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

   
    
    [HttpPost("login")]
    [ProducesResponseType(typeof(LoginResponseDTO), 200)]
    [ProducesResponseType(401)]
    public async Task<ActionResult<LoginResponseDTO>> Login([FromBody] LoginDTO loginDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await _authService.LoginAsync(loginDto);
        if (result == null)
            return Unauthorized(new { message = "Email o contraseña incorrectos" });

        return Ok(result);
    }

  
    [HttpPost("register")]
    [ProducesResponseType(typeof(ClienteDTO), 201)]
    [ProducesResponseType(409)]
    public async Task<ActionResult<ClienteDTO>> Register([FromBody] ClienteCreateDTO clienteDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var cliente = await _authService.RegisterAsync(clienteDto);
        if (cliente == null)
            return Conflict(new { message = "El email ya está registrado" });

        var location = $"/api/Cliente/{cliente.ClienteId}";
        return Created(location, cliente);
    }
}
