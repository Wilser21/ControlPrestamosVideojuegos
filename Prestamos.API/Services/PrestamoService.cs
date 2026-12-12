using Microsoft.EntityFrameworkCore;
using Prestamos.API.Data;
using Prestamos.Shared.Models;

namespace Prestamos.API.Services;

public class PrestamoService
{
    private readonly AppDbContext _db;

    public PrestamoService(AppDbContext db) => _db = db;

    // --- VIDEOJUEGOS ---
    public Task<List<Videojuego>> ObtenerJuegosAsync() => _db.Videojuegos.ToListAsync();

    public async Task<Videojuego> CrearJuegoAsync(Videojuego juego)
    {
        juego.Disponible = true;
        _db.Videojuegos.Add(juego);
        await _db.SaveChangesAsync();
        return juego;
    }

    // --- USUARIOS ---
    public Task<List<Usuario>> ObtenerUsuariosAsync() => _db.Usuarios.ToListAsync();

    public async Task<Usuario> CrearUsuarioAsync(Usuario usuario)
    {
        _db.Usuarios.Add(usuario);
        await _db.SaveChangesAsync();
        return usuario;
    }

    public async Task<(bool exito, string mensaje)> EliminarUsuarioAsync(int id)
    {
        bool tieneActivos = await _db.Prestamos.AnyAsync(p => p.UsuarioId == id && p.FechaDevolucion == null);
        if (tieneActivos)
            return (false, "No se puede eliminar: el usuario tiene préstamos activos.");

        var usuario = await _db.Usuarios.FindAsync(id);
        if (usuario == null) return (false, "Usuario no encontrado.");

        _db.Usuarios.Remove(usuario);
        await _db.SaveChangesAsync();
        return (true, "Usuario eliminado correctamente.");
    }

    // --- PRÉSTAMOS ---
    public Task<List<Prestamo>> ObtenerPrestamosActivosAsync() =>
        _db.Prestamos
           .Include(p => p.Videojuego)
           .Include(p => p.Usuario)
           .Where(p => p.FechaDevolucion == null)
           .ToListAsync();

    public async Task<(bool exito, string mensaje)> RegistrarPrestamoAsync(int videojuegoId, int usuarioId)
    {
        var juego = await _db.Videojuegos.FindAsync(videojuegoId);
        var usuario = await _db.Usuarios.FindAsync(usuarioId);

        if (juego == null || usuario == null)
            return (false, "Videojuego o usuario no existe.");
        if (!juego.Disponible)
            return (false, "El videojuego ya está prestado.");

        juego.Disponible = false;
        var prestamo = new Prestamo
        {
            VideojuegoId = videojuegoId,
            UsuarioId = usuarioId,
            FechaPrestamo = DateTime.Now
        };

        _db.Prestamos.Add(prestamo);
        await _db.SaveChangesAsync();
        return (true, "Préstamo registrado en la base de datos.");
    }

    public async Task<(bool exito, string mensaje)> DevolverPrestamoAsync(int prestamoId)
    {
        var prestamo = await _db.Prestamos
            .Include(p => p.Videojuego)
            .FirstOrDefaultAsync(p => p.Id == prestamoId && p.FechaDevolucion == null);

        if (prestamo == null)
            return (false, "Préstamo activo no encontrado.");

        prestamo.FechaDevolucion = DateTime.Now;
        if (prestamo.Videojuego != null)
            prestamo.Videojuego.Disponible = true;

        await _db.SaveChangesAsync();
        return (true, "Videojuego devuelto correctamente.");
    }
}