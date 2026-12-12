using Microsoft.EntityFrameworkCore;
using Prestamos.Shared.Models;

namespace Prestamos.API.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Videojuego> Videojuegos => Set<Videojuego>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Prestamo> Prestamos => Set<Prestamo>();
}