namespace Prestamos.Shared.Models;

public class Videojuego
{
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Plataforma { get; set; } = string.Empty;
    public string Genero { get; set; } = string.Empty;
    public bool Disponible { get; set; } = true;
}