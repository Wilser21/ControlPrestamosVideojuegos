using System;
using System.Collections.Generic;

namespace ControlPrestamosVideojuegos
{
    internal class Program
    {
        private static readonly SistemaPrestamos sistema = new();

        static void Main(string[] args)
        {
            sistema.CargarDatosIniciales();

            bool salir = false;
            while (!salir)
            {
                MostrarMenuPrincipal();
                string opcion = Console.ReadLine()?.Trim() ?? string.Empty;

                try
                {
                    switch (opcion)
                    {
                        case "1":
                            AgregarVideojuego();
                            break;
                        case "2":
                            ListarEntidades(sistema.ObtenerTodosLosJuegos(), "LISTADO DE VIDEOJUEGOS", "No hay videojuegos registrados.");
                            break;
                        case "3":
                            BuscarVideojuegos();
                            break;
                        case "4":
                            ModificarVideojuego();
                            break;
                        case "5":
                            EliminarVideojuego();
                            break;
                        case "6":
                            ListarEntidades(sistema.ObtenerJuegosDisponibles(), "VIDEOJUEGOS DISPONIBLES", "No hay videojuegos disponibles en este momento.");
                            break;
                        case "7":
                            AgregarUsuario();
                            break;
                        case "8":
                            ListarEntidades(sistema.ObtenerTodosLosUsuarios(), "LISTADO DE USUARIOS", "No hay usuarios registrados.");
                            break;
                        case "9":
                            EliminarUsuario();
                            break;
                        case "10":
                            RegistrarPrestamo();
                            break;
                        case "11":
                            RegistrarDevolucion();
                            break;
                        case "12":
                            ListarPrestamos();
                            break;
                        case "0":
                            salir = ConfirmarSalida();
                            break;
                        default:
                            Console.WriteLine("[!] Opción no válida. Intente nuevamente.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[ERROR] {ex.Message}");
                }

                if (!salir)
                {
                    Console.WriteLine("\nPresione cualquier tecla para continuar...");
                    Console.ReadKey(true);
                }
            }

            Console.WriteLine("Aplicación cerrada. ¡Hasta pronto!");
        }

        private static void MostrarMenuPrincipal()
        {
            Console.Clear();
            Console.WriteLine("==================================================");
            Console.WriteLine("   CONTROL DE PRÉSTAMOS DE VIDEOJUEGOS (POO)");
            Console.WriteLine("==================================================");
            Console.WriteLine("--- VIDEOJUEGOS ---");
            Console.WriteLine("1. Agregar videojuego");
            Console.WriteLine("2. Listar videojuegos");
            Console.WriteLine("3. Buscar videojuegos (Título / Plataforma / Género)");
            Console.WriteLine("4. Modificar videojuego");
            Console.WriteLine("5. Eliminar videojuego");
            Console.WriteLine("6. Consultar disponibilidad");
            Console.WriteLine("--- USUARIOS ---");
            Console.WriteLine("7. Agregar usuario");
            Console.WriteLine("8. Listar usuarios");
            Console.WriteLine("9. Eliminar usuario");
            Console.WriteLine("--- PRÉSTAMOS ---");
            Console.WriteLine("10. Prestar videojuego");
            Console.WriteLine("11. Registrar devolución");
            Console.WriteLine("12. Listar préstamos");
            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine("0. Salir");
            Console.Write("Seleccione una opción: ");
        }

        private static bool ConfirmarSalida()
        {
            Console.Write("¿Está seguro de que desea salir? (s/n): ");
            string resp = Console.ReadLine()?.Trim().ToLower() ?? string.Empty;
            return resp is "s" or "si" or "sí";
        }

        // Demostración de polimorfismo usando EntidadBase
        private static void ListarEntidades<T>(IEnumerable<T> elementos, string titulo, string mensajeVacio)
            where T : EntidadBase
        {
            var lista = new List<T>(elementos);
            if (lista.Count == 0)
            {
                Console.WriteLine($"[!] {mensajeVacio}");
                return;
            }

            Console.WriteLine($"\n--- {titulo} ---");
            for (int i = 0; i < lista.Count; i++)
            {
                EntidadBase entidad = lista[i];
                Console.WriteLine($"{i + 1}. {entidad.MostrarResumen()}");
            }
        }

        private static Videojuego? SeleccionarJuegoPorNumero(bool soloDisponibles)
        {
            var lista = soloDisponibles
                ? new List<Videojuego>(sistema.ObtenerJuegosDisponibles())
                : new List<Videojuego>(sistema.ObtenerTodosLosJuegos());

            if (lista.Count == 0)
            {
                Console.WriteLine(soloDisponibles
                    ? "[!] No hay videojuegos disponibles en este momento."
                    : "[!] No hay videojuegos registrados.");
                return null;
            }

            Console.WriteLine(soloDisponibles ? "\n--- ELIGE UN JUEGO DISPONIBLE ---" : "\n--- ELIGE UN VIDEOJUEGO ---");
            for (int i = 0; i < lista.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {lista[i].MostrarResumen()}");
            }

            int numero = LeerEntero("Escribe el número del videojuego: ");
            if (numero < 1 || numero > lista.Count)
            {
                Console.WriteLine("[!] Número fuera de rango.");
                return null;
            }

            return lista[numero - 1];
        }

        private static void AgregarVideojuego()
        {
            string titulo = LeerTextoNoVacio("Título del videojuego: ");
            string plataforma = LeerTextoNoVacio("Plataforma (PS5, Switch, PC, Xbox, etc.): ");
            string genero = LeerTextoNoVacio("Género: ");

            Videojuego creado = sistema.AgregarVideojuego(titulo, plataforma, genero);
            Console.WriteLine($"[OK] Videojuego agregado con ID {creado.Id}.");
        }

        private static void BuscarVideojuegos()
        {
            Console.WriteLine("\nBuscar por:");
            Console.WriteLine("1. Título");
            Console.WriteLine("2. Plataforma");
            Console.WriteLine("3. Género");
            Console.Write("Criterio: ");
            string criterio = Console.ReadLine()?.Trim() ?? string.Empty;

            string termino = LeerTextoNoVacio("Texto a buscar: ");
            List<Videojuego> resultados = sistema.BuscarVideojuegos(criterio, termino);

            if (resultados.Count == 0)
            {
                Console.WriteLine("[!] No se encontraron coincidencias.");
                return;
            }

            Console.WriteLine($"\nResultados encontrados ({resultados.Count}):");
            for (int i = 0; i < resultados.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {resultados[i].MostrarResumen()}");
            }
        }

        private static void ModificarVideojuego()
        {
            Videojuego? juego = SeleccionarJuegoPorNumero(soloDisponibles: false);
            if (juego == null) return;

            Console.Write($"Nuevo título ({juego.Titulo}) [Enter para mantener]: ");
            string? nuevoTitulo = Console.ReadLine();

            Console.Write($"Nueva plataforma ({juego.Plataforma}) [Enter para mantener]: ");
            string? nuevaPlataforma = Console.ReadLine();

            Console.Write($"Nuevo género ({juego.Genero}) [Enter para mantener]: ");
            string? nuevoGenero = Console.ReadLine();

            sistema.ModificarVideojuego(juego.Id, nuevoTitulo, nuevaPlataforma, nuevoGenero);
            Console.WriteLine("[OK] Videojuego actualizado.");
        }

        private static void EliminarVideojuego()
        {
            Videojuego? juego = SeleccionarJuegoPorNumero(soloDisponibles: false);
            if (juego == null) return;

            if (!sistema.EliminarVideojuego(juego.Id, out string error))
            {
                Console.WriteLine($"[!] {error}");
                return;
            }

            Console.WriteLine("[OK] Videojuego eliminado.");
        }

        private static void AgregarUsuario()
        {
            string nombre = LeerTextoNoVacio("Nombre del usuario: ");
            string correo = LeerTextoNoVacio("Correo electrónico: ");

            Usuario creado = sistema.AgregarUsuario(nombre, correo);
            Console.WriteLine($"[OK] Usuario agregado con ID {creado.Id}.");
        }

        private static void EliminarUsuario()
        {
            ListarEntidades(sistema.ObtenerTodosLosUsuarios(), "LISTADO DE USUARIOS", "No hay usuarios registrados.");
            int id = LeerEntero("ID del usuario a eliminar: ");

            if (!sistema.EliminarUsuario(id, out string error))
            {
                Console.WriteLine($"[!] {error}");
                return;
            }

            Console.WriteLine("[OK] Usuario eliminado.");
        }

        private static void RegistrarPrestamo()
        {
            Videojuego? juego = SeleccionarJuegoPorNumero(soloDisponibles: true);
            if (juego == null) return;

            ListarEntidades(sistema.ObtenerTodosLosUsuarios(), "LISTADO DE USUARIOS", "No hay usuarios registrados.");
            int idUsuario = LeerEntero("ID del usuario que recibe el préstamo: ");

            Prestamo prestamo = sistema.CrearPrestamo(juego.Id, idUsuario);
            Console.WriteLine($"[OK] Préstamo #{prestamo.Id} registrado para '{juego.Titulo}'.");
        }

        private static void RegistrarDevolucion()
        {
            var activos = sistema.ObtenerPrestamosActivos();
            if (activos.Count == 0)
            {
                Console.WriteLine("[!] No hay préstamos activos para devolver.");
                return;
            }

            Console.WriteLine("\n--- PRÉSTAMOS ACTIVOS ---");
            for (int i = 0; i < activos.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {activos[i]}");
            }

            int idPrestamo = LeerEntero("ID del préstamo a devolver: ");
            Prestamo devuelto = sistema.DevolverPrestamo(idPrestamo);
            Console.WriteLine($"[OK] Devolución registrada. '{devuelto.Videojuego.Titulo}' está disponible nuevamente.");
        }

        private static void ListarPrestamos()
        {
            var historial = sistema.ObtenerHistorialPrestamos();
            if (historial.Count == 0)
            {
                Console.WriteLine("[!] No hay préstamos registrados.");
                return;
            }

            Console.WriteLine("\n--- HISTORIAL DE PRÉSTAMOS ---");
            foreach (var p in historial)
            {
                Console.WriteLine(p);
            }
        }

        private static string LeerTextoNoVacio(string mensaje)
        {
            while (true)
            {
                Console.Write(mensaje);
                string? entrada = Console.ReadLine()?.Trim();
                if (!string.IsNullOrWhiteSpace(entrada))
                    return entrada;

                Console.WriteLine("[!] Este campo no puede estar vacío.");
            }
        }

        private static int LeerEntero(string mensaje)
        {
            while (true)
            {
                Console.Write(mensaje);
                if (int.TryParse(Console.ReadLine(), out int valor))
                    return valor;

                Console.WriteLine("[!] Ingrese un número entero válido.");
            }
        }
    }
}