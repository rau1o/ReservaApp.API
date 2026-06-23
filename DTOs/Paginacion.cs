namespace ReservaApp.API.DTOs
{
    public class PagedResult<T>
    {
        public IEnumerable<T> Items { get; set; } = Enumerable.Empty<T>();
        public int Total { get; set; }
        public int Pagina { get; set; }
        public int TamanoPag { get; set; }
        public int TotalPags => (int)Math.Ceiling((double)Total / TamanoPag);
    }

    public class QueryParams
    {
        public int Pagina { get; set; } = 1;
        public int TamanoPag { get; set; } = 10;
        public string? Buscar { get; set; }
        public string? Orden { get; set; } = "id";
        public bool Asc { get; set; } = true;
    }

    public class ReservaQueryParams : QueryParams
    {
        public string? Estado { get; set; }
        public DateTime? FechaDesde { get; set; }
        public DateTime? FechaHasta { get; set; }
        public int? ClienteId { get; set; }
    }
}
