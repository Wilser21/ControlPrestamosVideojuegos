using System.Net.Http.Json;
using Prestamos.Shared.Models;

namespace Prestamos.Consola.Services;

public class ApiClientService
{
    private readonly HttpClient _http;

    public ApiClientService(string baseUrl = "http://localhost:5050")
    {
        _http = new HttpClient { BaseAddress = new Uri(baseUrl) };
    }

    public async Task<List<Videojuego>> ObtenerJuegosAsync() =>
        await _http.GetFromJsonAsync<List<Videojuego>>("api/videojuegos") ?? [];

    public async Task<Videojuego?> CrearJuegoAsync(Videojuego juego)
    {
        var resp = await _http.PostAsJsonAsync("api/videojuegos", juego);
        return resp.IsSuccessStatusCode ? await resp.Content.ReadFromJsonAsync<Videojuego>() : null;
    }

    public async Task<List<Usuario>> ObtenerUsuariosAsync() =>
        await _http.GetFromJsonAsync<List<Usuario>>("api/usuarios") ?? [];

    public async Task<Usuario?> CrearUsuarioAsync(Usuario usuario)
    {
        var resp = await _http.PostAsJsonAsync("api/usuarios", usuario);
        return resp.IsSuccessStatusCode ? await resp.Content.ReadFromJsonAsync<Usuario>() : null;
    }

    public async Task<(bool exito, string mensaje)> EliminarUsuarioAsync(int id)
    {
        var resp = await _http.DeleteAsync($"api/usuarios/{id}");
        var texto = await resp.Content.ReadAsStringAsync();
        return (resp.IsSuccessStatusCode, texto);
    }

    public async Task<List<Prestamo>> ObtenerPrestamosActivosAsync() =>
        await _http.GetFromJsonAsync<List<Prestamo>>("api/prestamos/activos") ?? [];

    public async Task<(bool exito, string mensaje)> RegistrarPrestamoAsync(int videojuegoId, int usuarioId)
    {
        var resp = await _http.PostAsJsonAsync("api/prestamos", new { videojuegoId, usuarioId });
        var texto = await resp.Content.ReadAsStringAsync();
        return (resp.IsSuccessStatusCode, texto);
    }

    public async Task<(bool exito, string mensaje)> DevolverPrestamoAsync(int prestamoId)
    {
        var resp = await _http.PostAsync($"api/prestamos/{prestamoId}/devolver", null);
        var texto = await resp.Content.ReadAsStringAsync();
        return (resp.IsSuccessStatusCode, texto);
    }
}