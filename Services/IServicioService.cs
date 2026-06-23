using ReservaApp.API.DTOs;
using ReservaApp.API.Models;
using ReservaApp.API.Repositories;

namespace ReservaApp.API.Services
{
    public interface IServicioService
    {
        Task<IEnumerable<ServicioResponse>> GetAllAsync(bool soloActivos = true);
        Task<ServicioResponse> GetByIdAsync(int id);
        Task<ServicioResponse> CreateAsync(ServicioRequest dto);
        Task<ServicioResponse> UpdateAsync(int id, ServicioRequest dto);
        Task ToggleActivoAsync(int id);
    }
    public class ServicioService(IServicioRepository repo) : IServicioService
    {
        public async Task<IEnumerable<ServicioResponse>> GetAllAsync(bool soloActivos = true)
        {
            var list = await repo.GetAllAsync(soloActivos);
            return list.Select(ToResponse);
        }

        public async Task<ServicioResponse> GetByIdAsync(int id)
        {
            var s = await repo.GetByIdAsync(id)
                ?? throw new KeyNotFoundException($"Servicio {id} no encontrado.");
            return ToResponse(s);
        }

        public async Task<ServicioResponse> CreateAsync(ServicioRequest dto)
        {
            var s = new Servicio
            {
                Nombre = dto.Nombre,
                Descripcion = dto.Descripcion,
                DuracionMin = dto.DuracionMin,
                Precio = dto.Precio
            };
            return ToResponse(await repo.CreateAsync(s));
        }

        public async Task<ServicioResponse> UpdateAsync(int id, ServicioRequest dto)
        {
            var s = await repo.GetByIdAsync(id)
                ?? throw new KeyNotFoundException($"Servicio {id} no encontrado.");

            s.Nombre = dto.Nombre;
            s.Descripcion = dto.Descripcion;
            s.DuracionMin = dto.DuracionMin;
            s.Precio = dto.Precio;

            return ToResponse(await repo.UpdateAsync(s));
        }

        public async Task ToggleActivoAsync(int id)
        {
            var s = await repo.GetByIdAsync(id)
                ?? throw new KeyNotFoundException($"Servicio {id} no encontrado.");
            await repo.ToggleActivoAsync(s);
        }

        private static ServicioResponse ToResponse(Servicio s) =>
            new(s.Id, s.Nombre, s.Descripcion, s.DuracionMin, s.Precio, s.Activo);
    }

}
