namespace ReservaApp.API.Models
{

    public enum EstadoReserva { Pendiente, Confirmada, Cancelada, Completada }

    public class Reserva
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public int ServicioId { get; set; }
        public DateTime FechaHora { get; set; }
        public EstadoReserva Estado { get; set; } = EstadoReserva.Pendiente;
        public string? Notas { get; set; }
        public DateTime CreadoEn { get; set; } = DateTime.UtcNow;

        public Cliente Cliente { get; set; } = null!;
        public Servicio Servicio { get; set; } = null!;
    }
}
