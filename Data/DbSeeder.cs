using ReservaApp.API.Models;

namespace ReservaApp.API.Data;

public static class DbSeeder
{
    public static void Seed(AppDbContext db)
    {
        if (db.Usuarios.Any()) return;

        // Usuario admin por defecto: admin@reservaapp.com / Admin123!
        db.Usuarios.Add(new Usuario
        {
            Nombre = "Administrador",
            Email = "admin@reservaapp.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!"),
            Rol = "Admin"
        });

        db.Servicios.AddRange(
            new Servicio { Nombre = "Consulta General", Descripcion = "Consulta médica general", DuracionMin = 30, Precio = 150 },
            new Servicio { Nombre = "Consulta Especializada", Descripcion = "Atención por especialista", DuracionMin = 45, Precio = 250 },
            new Servicio { Nombre = "Control de Rutina", Descripcion = "Control y seguimiento mensual", DuracionMin = 20, Precio = 100 }
        );

        db.SaveChanges();
    }
}
