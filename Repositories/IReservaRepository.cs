using ReservaApp.API.Data;
using ReservaApp.API.DTOs;
using ReservaApp.API.Models;
using Microsoft.EntityFrameworkCore;

namespace ReservaApp.API.Repositories
{
    public interface IReservaRepository
    {
        Task<PagedResult<Reserva>> GetAllAsync(ReservaQueryParams q);
        Task<Reserva?> GetByIdAsync(int id);
        Task<Reserva> CreateAsync(Reserva reserva);
        Task<Reserva> UpdateAsync(Reserva reserva);
        Task<bool> HayConflictoHorarioAsync(int servicioId, DateTime fechaHora, int? excludeId = null);
    }

    public class ReservaRepository(AppDbContext db) : IReservaRepository
    {
        public async Task<PagedResult<Reserva>> GetAllAsync(ReservaQueryParams q)
        {
            var query = db.Reservas
                .Include(r => r.Cliente)
                .Include(r => r.Servicio)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(q.Estado) &&
                Enum.TryParse<EstadoReserva>(q.Estado, true, out var estado))
                query = query.Where(r => r.Estado == estado);

            if (q.ClienteId.HasValue)
                query = query.Where(r => r.ClienteId == q.ClienteId.Value);

            if (q.FechaDesde.HasValue)
                query = query.Where(r => r.FechaHora >= q.FechaDesde.Value);

            if (q.FechaHasta.HasValue)
                query = query.Where(r => r.FechaHora <= q.FechaHasta.Value);

            if (!string.IsNullOrWhiteSpace(q.Buscar))
                query = query.Where(r =>
                    r.Cliente.Nombre.Contains(q.Buscar) ||
                    r.Cliente.Apellido.Contains(q.Buscar) ||
                    r.Servicio.Nombre.Contains(q.Buscar));

            query = q.Asc
                ? query.OrderBy(r => r.FechaHora)
                : query.OrderByDescending(r => r.FechaHora);

            var total = await query.CountAsync();
            var items = await query
                .Skip((q.Pagina - 1) * q.TamanoPag)
                .Take(q.TamanoPag)
                .ToListAsync();

            return new PagedResult<Reserva>
            {
                Items = items,
                Total = total,
                Pagina = q.Pagina,
                TamanoPag = q.TamanoPag
            };
        }

        public Task<Reserva?> GetByIdAsync(int id) =>
            db.Reservas
                .Include(r => r.Cliente)
                .Include(r => r.Servicio)
                .FirstOrDefaultAsync(r => r.Id == id);

        public async Task<Reserva> CreateAsync(Reserva reserva)
        {
            db.Reservas.Add(reserva);
            await db.SaveChangesAsync();
            return reserva;
        }

        public async Task<Reserva> UpdateAsync(Reserva reserva)
        {
            db.Reservas.Update(reserva);
            await db.SaveChangesAsync();
            return reserva;
        }

        public Task<bool> HayConflictoHorarioAsync(int servicioId, DateTime fechaHora, int? excludeId = null)
        {
            // No puede haber dos reservas del mismo servicio dentro del mismo bloque de 30 min
            var desde = fechaHora.AddMinutes(-29);
            var hasta = fechaHora.AddMinutes(29);
            return db.Reservas.AnyAsync(r =>
                r.ServicioId == servicioId &&
                r.FechaHora >= desde &&
                r.FechaHora <= hasta &&
                r.Estado != EstadoReserva.Cancelada &&
                r.Id != excludeId);
        }
    }

}
