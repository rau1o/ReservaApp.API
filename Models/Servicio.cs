namespace ReservaApp.API.Models
{
    public class Servicio
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public int DuracionMin { get; set; }  // duración en minutos
        public decimal Precio { get; set; }
        public bool Activo { get; set; } = true;

        public ICollection<Reserva> Reservas { get; set; } = new List<Reserva>();
    }
}
