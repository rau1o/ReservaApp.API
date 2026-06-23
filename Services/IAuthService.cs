using Microsoft.IdentityModel.Tokens;
using ReservaApp.API.Data;
using ReservaApp.API.DTOs;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace ReservaApp.API.Services
{
    public interface IAuthService
    {
        Task<LoginResponse?> LoginAsync(LoginRequest request);
    }
    public class AuthService(AppDbContext db, IConfiguration config) : IAuthService
    {
        public async Task<LoginResponse?> LoginAsync(LoginRequest request)
        {
            var usuario = await db.Usuarios.FirstOrDefaultAsync(u => u.Email == request.Email);
            if (usuario is null || !BCrypt.Net.BCrypt.Verify(request.Password, usuario.PasswordHash))
                return null;

            var expiracion = DateTime.UtcNow.AddMinutes(
                double.Parse(config["Jwt:ExpiresInMinutes"]!));

            var claims = new[]
            {
            new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
            new Claim(ClaimTypes.Email, usuario.Email),
            new Claim(ClaimTypes.Name, usuario.Nombre),
            new Claim(ClaimTypes.Role, usuario.Rol),
        };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(
                issuer: config["Jwt:Issuer"],
                audience: config["Jwt:Audience"],
                claims: claims,
                expires: expiracion,
                signingCredentials: creds);

            return new LoginResponse(
                new JwtSecurityTokenHandler().WriteToken(token),
                usuario.Nombre,
                usuario.Rol,
                expiracion);
        }
    }
}
