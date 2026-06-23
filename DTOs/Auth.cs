namespace ReservaApp.API.DTOs
{
    public record LoginRequest(string Email, string Password);
    public record LoginResponse(string Token, string Nombre, string Rol, DateTime Expiracion);
}
