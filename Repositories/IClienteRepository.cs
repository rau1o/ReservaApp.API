using ReservaApp.API.Data;
using ReservaApp.API.DTOs;
using ReservaApp.API.Models;
using Microsoft.EntityFrameworkCore;

namespace ReservaApp.API.Repositories
{
    public interface IClienteRepository
    {
        Task<PagedResult<Cliente>> GetAllAsync(QueryParams q);
        Task<Cliente?> GetByIdAsync(int id);
        Task<Cliente> CreateAsync(Cliente cliente);
        Task<Cliente> UpdateAsync(Cliente cliente);
        Task DeleteAsync(Cliente cliente);
        Task<bool> EmailExistsAsync(string email, int? excludeId = null);
    }
    public class ClienteRepository(AppDbContext db) : IClienteRepository
    {
        public async Task<PagedResult<Cliente>> GetAllAsync(QueryParams q)
        {
            var query = db.Clientes.AsQueryable();

            if (!string.IsNullOrWhiteSpace(q.Buscar))
                query = query.Where(c =>
                    c.Nombre.Contains(q.Buscar) ||
                    c.Apellido.Contains(q.Buscar) ||
                    c.Email.Contains(q.Buscar) ||
                    c.Telefono.Contains(q.Buscar));

            query = q.Orden?.ToLower() switch
            {
                "nombre" => q.Asc ? query.OrderBy(c => c.Nombre) : query.OrderByDescending(c => c.Nombre),
                "apellido" => q.Asc ? query.OrderBy(c => c.Apellido) : query.OrderByDescending(c => c.Apellido),
                "email" => q.Asc ? query.OrderBy(c => c.Email) : query.OrderByDescending(c => c.Email),
                _ => q.Asc ? query.OrderBy(c => c.Id) : query.OrderByDescending(c => c.Id)
            };

            var total = await query.CountAsync();
            var items = await query
                .Skip((q.Pagina - 1) * q.TamanoPag)
                .Take(q.TamanoPag)
                .ToListAsync();

            return new PagedResult<Cliente>
            {
                Items = items,
                Total = total,
                Pagina = q.Pagina,
                TamanoPag = q.TamanoPag
            };
        }

        public Task<Cliente?> GetByIdAsync(int id) =>
            db.Clientes.FirstOrDefaultAsync(c => c.Id == id);

        public async Task<Cliente> CreateAsync(Cliente cliente)
        {
            db.Clientes.Add(cliente);
            await db.SaveChangesAsync();
            return cliente;
        }

        public async Task<Cliente> UpdateAsync(Cliente cliente)
        {
            db.Clientes.Update(cliente);
            await db.SaveChangesAsync();
            return cliente;
        }

        public async Task DeleteAsync(Cliente cliente)
        {
            cliente.Activo = false; // soft delete
            await db.SaveChangesAsync();
        }

        public Task<bool> EmailExistsAsync(string email, int? excludeId = null) =>
            db.Clientes.AnyAsync(c => c.Email == email && c.Id != excludeId);
    }

}
