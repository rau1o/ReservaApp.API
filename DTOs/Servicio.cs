namespace ReservaApp.API.DTOs
{
    public record ServicioRequest(
     string Nombre,
     string Descripcion,
     int DuracionMin,
     decimal Precio
    );

    public record ServicioResponse(
        int Id,
        string Nombre,
        string Descripcion,
        int DuracionMin,
        decimal Precio,
        bool Activo
    );
}
