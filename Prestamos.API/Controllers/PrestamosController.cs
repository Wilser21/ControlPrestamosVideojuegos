using Microsoft.AspNetCore.Mvc;
using Prestamos.API.Services;
using Prestamos.Shared.Models;

namespace Prestamos.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PrestamosController : ControllerBase
{
    private readonly PrestamoService _service;

    public PrestamosController(PrestamoService service) => _service = service;

    public record SolicitudPrestamo(int VideojuegoId, int UsuarioId);

    [HttpGet("activos")]
    public async Task<ActionResult<List<Prestamo>>> GetActivos() =>
        Ok(await _service.ObtenerPrestamosActivosAsync());

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] SolicitudPrestamo solicitud)
    {
        var (exito, mensaje) = await _service.RegistrarPrestamoAsync(solicitud.VideojuegoId, solicitud.UsuarioId);
        return exito ? Ok(new { mensaje }) : BadRequest(new { mensaje });
    }

    [HttpPost("{id:int}/devolver")]
    public async Task<IActionResult> Devolver(int id)
    {
        var (exito, mensaje) = await _service.DevolverPrestamoAsync(id);
        return exito ? Ok(new { mensaje }) : BadRequest(new { mensaje });
    }
}