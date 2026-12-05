namespace ControlPrestamosVideojuegos
{
    public class Prestamo
    {
        public int Id { get; set; }
        public Videojuego Videojuego { get; set; } = null!;
        public Usuario Usuario { get; set; } = null!;
        public DateTime FechaPrestamo { get; set; }
        public DateTime? FechaDevolucion { get; set; }
        public bool Activo { get; set; } = true;
    }
}
