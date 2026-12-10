namespace ControlPrestamosVideojuegos
{
    public class Videojuego : EntidadBase, IPrestable
    {
        public string Titulo { get; private set; }
        public string Plataforma { get; private set; }
        public string Genero { get; private set; }
        public bool EstaDisponible { get; private set; }

        public Videojuego(int id, string titulo, string plataforma, string genero, bool disponible = true)
            : base(id)
        {
            Titulo = ValidarTexto(titulo, nameof(titulo));
            Plataforma = ValidarTexto(plataforma, nameof(plataforma));
            Genero = ValidarTexto(genero, nameof(genero));
            EstaDisponible = disponible;
        }

        public void ActualizarDatos(string? nuevoTitulo, string? nuevaPlataforma, string? nuevoGenero)
        {
            if (!string.IsNullOrWhiteSpace(nuevoTitulo))
                Titulo = nuevoTitulo.Trim();

            if (!string.IsNullOrWhiteSpace(nuevaPlataforma))
                Plataforma = nuevaPlataforma.Trim();

            if (!string.IsNullOrWhiteSpace(nuevoGenero))
                Genero = nuevoGenero.Trim();
        }

        public void Prestar()
        {
            if (!EstaDisponible)
                throw new InvalidOperationException($"El videojuego '{Titulo}' ya se encuentra prestado.");

            EstaDisponible = false;
        }

        public void Devolver()
        {
            if (EstaDisponible)
                throw new InvalidOperationException($"El videojuego '{Titulo}' ya está disponible.");

            EstaDisponible = true;
        }

        public override string MostrarResumen()
        {
            string estado = EstaDisponible ? "Disponible" : "Prestado";
            return $"[{Id}] {Titulo} | Plataforma: {Plataforma} | Género: {Genero} | Estado: {estado}";
        }

        private static string ValidarTexto(string valor, string campo)
        {
            if (string.IsNullOrWhiteSpace(valor))
                throw new ArgumentException($"El campo '{campo}' no puede estar vacío.", campo);

            return valor.Trim();
        }
    }
}