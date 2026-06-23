namespace ReservaApp.API.DTOs
{
    public record ReservaRequest(
      int ClienteId,
      int ServicioId,
      DateTime FechaHora,
      string? Notas
    );

    public record ReservaResponse(
    int Id,
    int ClienteId,
    string ClienteNombre,
    int ServicioId,
    string ServicioNombre,
    DateTime FechaHora,
    string Estado,
    string? Notas,
    DateTime CreadoEn
    );
    public record CambiarEstadoRequest(string Estado);
}
