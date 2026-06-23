using ReservaApp.API.DTOs;
using ReservaApp.API.Models;
using ReservaApp.API.Repositories;

namespace ReservaApp.API.Services
{
    public interface IReservaService
    {
        Task<PagedResult<ReservaResponse>> GetAllAsync(ReservaQueryParams q);
        Task<ReservaResponse> GetByIdAsync(int id);
        Task<ReservaResponse> CreateAsync(ReservaRequest dto);
        Task<ReservaResponse> UpdateAsync(int id, ReservaRequest dto);
        Task<ReservaResponse> CambiarEstadoAsync(int id, string nuevoEstado);
    }

    public class ReservaService(
    IReservaRepository repoReserva,
    IClienteRepository repoCliente,
    IServicioRepository repoServicio) : IReservaService
    {
        public async Task<PagedResult<ReservaResponse>> GetAllAsync(ReservaQueryParams q)
        {
            var paged = await repoReserva.GetAllAsync(q);
            return new PagedResult<ReservaResponse>
            {
                Items = paged.Items.Select(ToResponse),
                Total = paged.Total,
                Pagina = paged.Pagina,
                TamanoPag = paged.TamanoPag
            };
        }

        public async Task<ReservaResponse> GetByIdAsync(int id)
        {
            var r = await repoReserva.GetByIdAsync(id)
                ?? throw new KeyNotFoundException($"Reserva {id} no encontrada.");
            return ToResponse(r);
        }

        public async Task<ReservaResponse> CreateAsync(ReservaRequest dto)
        {
            var cliente = await repoCliente.GetByIdAsync(dto.ClienteId)
                ?? throw new KeyNotFoundException("Cliente no encontrado.");
            var servicio = await repoServicio.GetByIdAsync(dto.ServicioId)
                ?? throw new KeyNotFoundException("Servicio no encontrado.");

            if (dto.FechaHora < DateTime.UtcNow)
                throw new InvalidOperationException("No se puede reservar en una fecha pasada.");

            if (await repoReserva.HayConflictoHorarioAsync(dto.ServicioId, dto.FechaHora))
                throw new InvalidOperationException("Ya existe una reserva en ese horario para el servicio seleccionado.");

            var reserva = new Reserva
            {
                ClienteId = dto.ClienteId,
                ServicioId = dto.ServicioId,
                FechaHora = dto.FechaHora,
                Notas = dto.Notas
            };
            var creada = await repoReserva.CreateAsync(reserva);

            // Reload with navigation properties
            creada.Cliente = cliente;
            creada.Servicio = servicio;
            return ToResponse(creada);
        }

        public async Task<ReservaResponse> UpdateAsync(int id, ReservaRequest dto)
        {
            var reserva = await repoReserva.GetByIdAsync(id)
                ?? throw new KeyNotFoundException($"Reserva {id} no encontrada.");

            if (reserva.Estado == EstadoReserva.Cancelada)
                throw new InvalidOperationException("No se puede modificar una reserva cancelada.");

            if (await repoReserva.HayConflictoHorarioAsync(dto.ServicioId, dto.FechaHora, id))
                throw new InvalidOperationException("Ya existe una reserva en ese horario para el servicio seleccionado.");

            reserva.ClienteId = dto.ClienteId;
            reserva.ServicioId = dto.ServicioId;
            reserva.FechaHora = dto.FechaHora;
            reserva.Notas = dto.Notas;

            var actualizada = await repoReserva.UpdateAsync(reserva);
            return ToResponse(actualizada);
        }

        public async Task<ReservaResponse> CambiarEstadoAsync(int id, string nuevoEstado)
        {
            var reserva = await repoReserva.GetByIdAsync(id)
                ?? throw new KeyNotFoundException($"Reserva {id} no encontrada.");

            if (!Enum.TryParse<EstadoReserva>(nuevoEstado, true, out var estado))
                throw new ArgumentException($"Estado '{nuevoEstado}' no válido.");

            reserva.Estado = estado;
            var actualizada = await repoReserva.UpdateAsync(reserva);
            return ToResponse(actualizada);
        }

        private static ReservaResponse ToResponse(Reserva r) =>
            new(r.Id, r.ClienteId, $"{r.Cliente.Nombre} {r.Cliente.Apellido}",
                r.ServicioId, r.Servicio.Nombre, r.FechaHora,
                r.Estado.ToString(), r.Notas, r.CreadoEn);
    }
}
