using ReservaApp.API.Data;
using ReservaApp.API.Models;
using Microsoft.EntityFrameworkCore;

namespace ReservaApp.API.Repositories
{
    public interface IServicioRepository
    {
        Task<IEnumerable<Servicio>> GetAllAsync(bool soloActivos = true);
        Task<Servicio?> GetByIdAsync(int id);
        Task<Servicio> CreateAsync(Servicio servicio);
        Task<Servicio> UpdateAsync(Servicio servicio);
        Task ToggleActivoAsync(Servicio servicio);
    }
    public class ServicioRepository(AppDbContext db) : IServicioRepository
    {
        public async Task<IEnumerable<Servicio>> GetAllAsync(bool soloActivos = true)
        {
            var query = db.Servicios.AsQueryable();
            if (soloActivos) query = query.Where(s => s.Activo);
            return await query.OrderBy(s => s.Nombre).ToListAsync();
        }

        public Task<Servicio?> GetByIdAsync(int id) =>
            db.Servicios.FirstOrDefaultAsync(s => s.Id == id);

        public async Task<Servicio> CreateAsync(Servicio servicio)
        {
            db.Servicios.Add(servicio);
            await db.SaveChangesAsync();
            return servicio;
        }

        public async Task<Servicio> UpdateAsync(Servicio servicio)
        {
            db.Servicios.Update(servicio);
            await db.SaveChangesAsync();
            return servicio;
        }

        public async Task ToggleActivoAsync(Servicio servicio)
        {
            servicio.Activo = !servicio.Activo;
            await db.SaveChangesAsync();
        }
    }
}
