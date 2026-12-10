namespace ControlPrestamosVideojuegos
{
    public class Prestamo
    {
        public int Id { get; }
        public Videojuego Videojuego { get; }
        public Usuario Usuario { get; }
        public DateTime FechaPrestamo { get; }
        public DateTime? FechaDevolucion { get; private set; }
        public bool Activo { get; private set; }

        public Prestamo(int id, Videojuego videojuego, Usuario usuario)
        {
            if (id <= 0)
                throw new ArgumentException("El ID del préstamo debe ser positivo.", nameof(id));

            Videojuego = videojuego ?? throw new ArgumentNullException(nameof(videojuego));
            Usuario = usuario ?? throw new ArgumentNullException(nameof(usuario));

            Videojuego.Prestar();
            Id = id;
            FechaPrestamo = DateTime.Now;
            FechaDevolucion = null;
            Activo = true;
        }

        public void RegistrarDevolucion()
        {
            if (!Activo)
                throw new InvalidOperationException($"El préstamo #{Id} ya fue devuelto.");

            Videojuego.Devolver();
            Activo = false;
            FechaDevolucion = DateTime.Now;
        }

        public override string ToString()
        {
            string estado = Activo ? "ACTIVO" : $"DEVUELTO ({FechaDevolucion:yyyy-MM-dd})";
            return $"Préstamo #{Id} | Juego: {Videojuego.Titulo} | Usuario: {Usuario.Nombre} | Fecha: {FechaPrestamo:yyyy-MM-dd} | {estado}";
        }
    }
}