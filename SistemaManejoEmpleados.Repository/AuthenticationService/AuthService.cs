using Dapper;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using SistemaManejoEmpleados.Domain.Contracts;
using SistemaManejoEmpleados.Domain.ExceptionMann;
using SistemaManejoEmpleados.Domain.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace SistemaManejoEmpleados.Repository.AuthenticationService
{
    public class AuthService : IAuthService
    {
        private readonly IDbConnection _dbConnection;
        private readonly IConfiguration _config;

        public AuthService(IDbConnection dbConnection, IConfiguration config)
        {
            _dbConnection = dbConnection;
            _config = config;
        }

        public async Task<string?> Login(string correo, string clave)
        {
            try
            {
                string sql = @"SELECT * FROM Usuarios WHERE Correo = @correo";
                var usuario = await _dbConnection.QueryFirstOrDefaultAsync<Usuario>(sql, new { correo });

                if (usuario.Estado is false)
                    throw new ExceptionManager("El usuario no se encuentra activo, contactese con el administrador");

                if (usuario == null)
                    return null;
                
                bool claveValida = BCrypt.Net.BCrypt.Verify(clave, usuario.ContrasenaHash);

                if (!claveValida)
                    return null;

                var claims = new[]
                {
                    new Claim(JwtRegisteredClaimNames.Sub, usuario.UsuarioID.ToString()),
                    new Claim(JwtRegisteredClaimNames.Email, usuario.Correo),
                    new Claim("nombre", usuario.Nombre),
                    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
                };

                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
                var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

                var token = new JwtSecurityToken(
                    issuer: _config["Jwt:Issuer"],
                    audience: _config["Jwt:Audience"],
                    claims: claims,
                    expires: DateTime.UtcNow.AddHours(3),
                    signingCredentials: creds
                );

                return new JwtSecurityTokenHandler().WriteToken(token);
            }
            catch (Exception ex)
            {
                throw new ExceptionManager("Error en Login: " + ex.Message);
            }
        }
    }
}
