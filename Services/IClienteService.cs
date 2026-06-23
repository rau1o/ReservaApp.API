using ReservaApp.API.Data;
using ReservaApp.API.DTOs;
using ReservaApp.API.Models;
using ReservaApp.API.Repositories;

namespace ReservaApp.API.Services
{
    public interface IClienteService
    {
        Task<PagedResult<ClienteResponse>> GetAllAsync(QueryParams q);
        Task<ClienteResponse> GetByIdAsync(int id);
        Task<ClienteResponse> CreateAsync(ClienteRequest dto);
        Task<ClienteResponse> UpdateAsync(int id, ClienteRequest dto);
        Task DeleteAsync(int id);
    }
    public class ClienteService(IClienteRepository repo) : IClienteService
    {
        public async Task<PagedResult<ClienteResponse>> GetAllAsync(QueryParams q)
        {
            var paged = await repo.GetAllAsync(q);
            return new PagedResult<ClienteResponse>
            {
                Items = paged.Items.Select(ToResponse),
                Total = paged.Total,
                Pagina = paged.Pagina,
                TamanoPag = paged.TamanoPag
            };
        }

        public async Task<ClienteResponse> GetByIdAsync(int id)
        {
            var cliente = await repo.GetByIdAsync(id)
                ?? throw new KeyNotFoundException($"Cliente {id} no encontrado.");
            return ToResponse(cliente);
        }

        public async Task<ClienteResponse> CreateAsync(ClienteRequest dto)
        {
            if (await repo.EmailExistsAsync(dto.Email))
                throw new InvalidOperationException("El email ya está registrado.");

            var cliente = new Cliente
            {
                Nombre = dto.Nombre,
                Apellido = dto.Apellido,
                Telefono = dto.Telefono,
                Email = dto.Email
            };
            var creado = await repo.CreateAsync(cliente);
            return ToResponse(creado);
        }

        public async Task<ClienteResponse> UpdateAsync(int id, ClienteRequest dto)
        {
            var cliente = await repo.GetByIdAsync(id)
                ?? throw new KeyNotFoundException($"Cliente {id} no encontrado.");

            if (await repo.EmailExistsAsync(dto.Email, id))
                throw new InvalidOperationException("El email ya está en uso por otro cliente.");

            cliente.Nombre = dto.Nombre;
            cliente.Apellido = dto.Apellido;
            cliente.Telefono = dto.Telefono;
            cliente.Email = dto.Email;

            var actualizado = await repo.UpdateAsync(cliente);
            return ToResponse(actualizado);
        }

        public async Task DeleteAsync(int id)
        {
            var cliente = await repo.GetByIdAsync(id)
                ?? throw new KeyNotFoundException($"Cliente {id} no encontrado.");
            await repo.DeleteAsync(cliente);
        }

        private static ClienteResponse ToResponse(Cliente c) =>
            new(c.Id, c.Nombre, c.Apellido, c.Telefono, c.Email, c.Activo, c.CreadoEn);
    }

}
