using Microsoft.AspNetCore.Mvc;
using Prestamos.API.Services;
using Prestamos.Shared.Models;

namespace Prestamos.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsuariosController : ControllerBase
{
    private readonly PrestamoService _service;

    public UsuariosController(PrestamoService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<List<Usuario>>> Get() =>
        Ok(await _service.ObtenerUsuariosAsync());

    [HttpPost]
    public async Task<ActionResult<Usuario>> Post([FromBody] Usuario usuario)
    {
        var creado = await _service.CrearUsuarioAsync(usuario);
        return CreatedAtAction(nameof(Get), new { id = creado.Id }, creado);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var (exito, mensaje) = await _service.EliminarUsuarioAsync(id);
        return exito ? Ok(new { mensaje }) : BadRequest(new { mensaje });
    }
}