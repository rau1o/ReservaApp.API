using Microsoft.EntityFrameworkCore;
using ReservaApp.API.Models;

namespace ReservaApp.API.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Servicio> Servicios => Set<Servicio>();
    public DbSet<Reserva> Reservas => Set<Reserva>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Reserva>()
            .Property(r => r.Estado)
            .HasConversion<string>();

        modelBuilder.Entity<Servicio>()
            .Property(s => s.Precio)
            .HasColumnType("decimal(10,2)");

        modelBuilder.Entity<Reserva>()
            .HasOne(r => r.Cliente)
            .WithMany(c => c.Reservas)
            .HasForeignKey(r => r.ClienteId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Reserva>()
            .HasOne(r => r.Servicio)
            .WithMany(s => s.Reservas)
            .HasForeignKey(r => r.ServicioId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
