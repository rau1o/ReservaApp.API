namespace ReservaApp.API.DTOs
{
    public record ClienteRequest(
    string Nombre,
    string Apellido,
    string Telefono,
    string Email
    );

    public record ClienteResponse(
        int Id,
        string Nombre,
        string Apellido,
        string Telefono,
        string Email,
        bool Activo,
        DateTime CreadoEn
    );
}
