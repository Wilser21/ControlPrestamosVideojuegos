using System;
using System.Collections.Generic;
using System.Linq;

namespace ControlPrestamosVideojuegos
{
    public class SistemaPrestamos
    {
        private readonly Dictionary<int, Videojuego> _videojuegos = new();
        private readonly Dictionary<int, Usuario> _usuarios = new();
        private readonly List<Prestamo> _prestamos = new();

        private int _siguienteIdJuego = 1;
        private int _siguienteIdUsuario = 1;
        private int _siguienteIdPrestamo = 1;

        public IReadOnlyCollection<Videojuego> ObtenerTodosLosJuegos() => _videojuegos.Values;

        public IReadOnlyList<Videojuego> ObtenerJuegosDisponibles() =>
            _videojuegos.Values.Where(j => j.EstaDisponible).ToList();

        public IReadOnlyCollection<Usuario> ObtenerTodosLosUsuarios() => _usuarios.Values;

        public IReadOnlyList<Prestamo> ObtenerPrestamosActivos() =>
            _prestamos.Where(p => p.Activo).ToList();

        public IReadOnlyList<Prestamo> ObtenerHistorialPrestamos() => _prestamos;

        public Videojuego AgregarVideojuego(string titulo, string plataforma, string genero)
        {
            var juego = new Videojuego(_siguienteIdJuego++, titulo, plataforma, genero, disponible: true);
            _videojuegos.Add(juego.Id, juego);
            return juego;
        }

        public List<Videojuego> BuscarVideojuegos(string criterio, string termino)
        {
            string filtro = termino.Trim().ToLower();
            var resultados = new List<Videojuego>();

            foreach (var juego in _videojuegos.Values)
            {
                bool coincide = criterio switch
                {
                    "1" => juego.Titulo.ToLower().Contains(filtro),
                    "2" => juego.Plataforma.ToLower().Contains(filtro),
                    "3" => juego.Genero.ToLower().Contains(filtro),
                    _ => juego.Titulo.ToLower().Contains(filtro) ||
                         juego.Plataforma.ToLower().Contains(filtro) ||
                         juego.Genero.ToLower().Contains(filtro)
                };

                if (coincide)
                    resultados.Add(juego);
            }

            return resultados;
        }

        public bool ModificarVideojuego(int id, string? titulo, string? plataforma, string? genero)
        {
            if (!_videojuegos.TryGetValue(id, out Videojuego? juego))
                return false;

            juego.ActualizarDatos(titulo, plataforma, genero);
            return true;
        }

        public bool EliminarVideojuego(int id, out string mensajeError)
        {
            mensajeError = string.Empty;

            if (!_videojuegos.ContainsKey(id))
            {
                mensajeError = "Videojuego no encontrado.";
                return false;
            }

            if (_prestamos.Any(p => p.Videojuego.Id == id && p.Activo))
            {
                mensajeError = "No se puede eliminar: el videojuego tiene un préstamo activo.";
                return false;
            }

            _videojuegos.Remove(id);
            return true;
        }

        public Usuario AgregarUsuario(string nombre, string correo)
        {
            var usuario = new Usuario(_siguienteIdUsuario++, nombre, correo);
            _usuarios.Add(usuario.Id, usuario);
            return usuario;
        }

        public bool EliminarUsuario(int id, out string mensajeError)
        {
            mensajeError = string.Empty;

            if (!_usuarios.ContainsKey(id))
            {
                mensajeError = "Usuario no encontrado.";
                return false;
            }

            if (_prestamos.Any(p => p.Usuario.Id == id && p.Activo))
            {
                mensajeError = "No se puede eliminar: el usuario tiene préstamos activos.";
                return false;
            }

            _usuarios.Remove(id);
            return true;
        }

        public Prestamo CrearPrestamo(int idJuego, int idUsuario)
        {
            if (!_videojuegos.TryGetValue(idJuego, out Videojuego? juego))
                throw new KeyNotFoundException("Videojuego no encontrado.");

            if (!_usuarios.TryGetValue(idUsuario, out Usuario? usuario))
                throw new KeyNotFoundException("Usuario no encontrado.");

            var prestamo = new Prestamo(_siguienteIdPrestamo++, juego, usuario);
            _prestamos.Add(prestamo);
            return prestamo;
        }

        public Prestamo DevolverPrestamo(int idPrestamo)
        {
            var prestamo = _prestamos.FirstOrDefault(p => p.Id == idPrestamo && p.Activo);
            if (prestamo == null)
                throw new KeyNotFoundException("Préstamo activo no encontrado.");

            prestamo.RegistrarDevolucion();
            return prestamo;
        }

        public void CargarDatosIniciales()
        {
            AgregarVideojuego("The Legend of Zelda: Tears of the Kingdom", "Switch", "Aventura");
            AgregarVideojuego("God of War Ragnarök", "PS5", "Acción");
            AgregarVideojuego("Elden Ring", "PC", "RPG");
            AgregarVideojuego("Halo Infinite", "Xbox", "Shooter");
            AgregarVideojuego("Mario Kart 8 Deluxe", "Switch", "Carreras");
            AgregarVideojuego("Spider-Man 2", "PS5", "Acción");
            AgregarVideojuego("Forza Horizon 5", "Xbox", "Carreras");
            AgregarVideojuego("Cyberpunk 2077", "PC", "RPG");

            AgregarUsuario("Wilser Brand", "wilser@ejemplo.com");
            AgregarUsuario("Ana Gómez", "ana.gomez@ejemplo.com");
        }
    }
}