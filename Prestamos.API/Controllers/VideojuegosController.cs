using Microsoft.AspNetCore.Mvc;
using Prestamos.API.Services;
using Prestamos.Shared.Models;

namespace Prestamos.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VideojuegosController : ControllerBase
{
    private readonly PrestamoService _service;

    public VideojuegosController(PrestamoService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<List<Videojuego>>> Get() =>
        Ok(await _service.ObtenerJuegosAsync());

    [HttpPost]
    public async Task<ActionResult<Videojuego>> Post([FromBody] Videojuego juego)
    {
        var creado = await _service.CrearJuegoAsync(juego);
        return CreatedAtAction(nameof(Get), new { id = creado.Id }, creado);
    }
}