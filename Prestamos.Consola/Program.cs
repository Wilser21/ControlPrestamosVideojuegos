using Prestamos.Consola.Services;
using Prestamos.Shared.Models;

var api = new ApiClientService("http://localhost:5050");

while (true)
{
    Console.Clear();
    Console.WriteLine("=== CONTROL DE PRÉSTAMOS DE VIDEOJUEGOS (CLIENTE API) ===");
    Console.WriteLine("1. Listar videojuegos");
    Console.WriteLine("2. Registrar videojuego");
    Console.WriteLine("3. Listar usuarios");
    Console.WriteLine("4. Registrar usuario");
    Console.WriteLine("5. Eliminar usuario");
    Console.WriteLine("6. Ver préstamos activos");
    Console.WriteLine("7. Registrar préstamo");
    Console.WriteLine("8. Devolver préstamo");
    Console.WriteLine("0. Salir");
    Console.Write("Elige una opción: ");

    var opcion = Console.ReadLine()?.Trim();

    try
    {
        switch (opcion)
        {
            case "1":
                var juegos = await api.ObtenerJuegosAsync();
                Console.WriteLine("\n--- Videojuegos ---");
                foreach (var j in juegos)
                    Console.WriteLine($"[{j.Id}] {j.Titulo} | {j.Plataforma} | {j.Genero} | {(j.Disponible ? "Disponible" : "Prestado")}");
                break;

            case "2":
                Console.Write("Título: ");
                var titulo = Console.ReadLine() ?? "";
                Console.Write("Plataforma: ");
                var plataforma = Console.ReadLine() ?? "";
                Console.Write("Género: ");
                var genero = Console.ReadLine() ?? "";
                var creadoJuego = await api.CrearJuegoAsync(new Videojuego
                {
                    Titulo = titulo,
                    Plataforma = plataforma,
                    Genero = genero
                });
                Console.WriteLine(creadoJuego != null ? $"Registrado con ID {creadoJuego.Id}." : "Error al registrar videojuego.");
                break;

            case "3":
                var usuarios = await api.ObtenerUsuariosAsync();
                Console.WriteLine("\n--- Usuarios ---");
                foreach (var u in usuarios)
                    Console.WriteLine($"[{u.Id}] {u.Nombre} ({u.Email})");
                break;

            case "4":
                Console.Write("Nombre: ");
                var nombre = Console.ReadLine() ?? "";
                Console.Write("Email: ");
                var email = Console.ReadLine() ?? "";
                var creadoUsuario = await api.CrearUsuarioAsync(new Usuario
                {
                    Nombre = nombre,
                    Email = email
                });
                Console.WriteLine(creadoUsuario != null ? $"Registrado con ID {creadoUsuario.Id}." : "Error al registrar usuario.");
                break;

            case "5":
                Console.Write("ID de usuario a eliminar: ");
                if (int.TryParse(Console.ReadLine(), out var idEliminar))
                {
                    var (_, msg) = await api.EliminarUsuarioAsync(idEliminar);
                    Console.WriteLine(msg);
                }
                else Console.WriteLine("ID inválido.");
                break;

            case "6":
                var activos = await api.ObtenerPrestamosActivosAsync();
                Console.WriteLine("\n--- Préstamos Activos ---");
                foreach (var p in activos)
                    Console.WriteLine($"Préstamo #{p.Id} | Juego: {p.Videojuego?.Titulo ?? p.VideojuegoId.ToString()} | Usuario: {p.Usuario?.Nombre ?? p.UsuarioId.ToString()} | Fecha: {p.FechaPrestamo:g}");
                break;

            case "7":
                Console.Write("ID del videojuego: ");
                var okJuego = int.TryParse(Console.ReadLine(), out var juegoId);
                Console.Write("ID del usuario: ");
                var okUsuario = int.TryParse(Console.ReadLine(), out var usuarioId);
                if (okJuego && okUsuario)
                {
                    var (_, msg) = await api.RegistrarPrestamoAsync(juegoId, usuarioId);
                    Console.WriteLine(msg);
                }
                else Console.WriteLine("IDs inválidos.");
                break;

            case "8":
                Console.Write("ID del préstamo a devolver: ");
                if (int.TryParse(Console.ReadLine(), out var prestamoId))
                {
                    var (_, msg) = await api.DevolverPrestamoAsync(prestamoId);
                    Console.WriteLine(msg);
                }
                else Console.WriteLine("ID inválido.");
                break;

            case "0":
                return;

            default:
                Console.WriteLine("Opción no válida.");
                break;
        }
    }
    catch (HttpRequestException)
    {
        Console.WriteLine("No se pudo conectar con la API en http://localhost:5050. Asegúrate de tener Prestamos.API ejecutándose.");
    }

    Console.WriteLine("\nPresiona una tecla para continuar...");
    Console.ReadKey();
}