using Dapper;
using Microsoft.Extensions.Configuration;
using SistemaManejoEmpleados.Domain.Contracts;
using SistemaManejoEmpleados.Domain.ExceptionMann;
using SistemaManejoEmpleados.Domain.Models;
using SistemaManejoEmpleados.Repository.Queries;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaManejoEmpleados.Repository.DataActions
{
    public class UsuariosData : IUsuariosData
    {
        private readonly IDbConnection _dbConnection;

        public UsuariosData(IDbConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }

        public async Task<IEnumerable<Usuario>> GetAll()
        {
            try
            {
                string sql = UsuariosQueries.GetAll;
                return await _dbConnection.QueryAsync<Usuario>(sql);
            }
            catch (Exception ex)
            {
                throw new ExceptionManager("Error obteniendo todos los usuarios", ex);
            }
        }

        public async Task<Usuario?> GetById(int id)
        {
            try
            {
                string sql = UsuariosQueries.GetById;
                return await _dbConnection.QueryFirstOrDefaultAsync<Usuario>(sql, new { id });
            }
            catch (Exception ex)
            {
                throw new ExceptionManager($"Error obteniendo usuario con ID {id}", ex);
            }
        }

        public async Task<Usuario?> GetByCorreo(string correo)
        {
            try
            {
                string sql = UsuariosQueries.GetByCorreo;
                return await _dbConnection.QueryFirstOrDefaultAsync<Usuario>(sql, new { correo });
            }
            catch (Exception ex)
            {
                throw new ExceptionManager($"Error obteniendo usuario con correo {correo}", ex);
            }
        }

        public async Task<int> Create(Usuario usuario)
        {
            try
            {
                string sql = UsuariosQueries.Create;

                string sqlToValidateIfUserExist = UsuariosQueries.GetByCorreo;

                var resultUsersExist = await _dbConnection.QueryFirstOrDefaultAsync<Usuario>(sqlToValidateIfUserExist, new
                {
                    usuario.Correo
                });

                if (resultUsersExist is not null)
                    throw new ExceptionManager("Existe un usuario con el mismo correo registrado");

                string hashedPassword = BCrypt.Net.BCrypt.HashPassword(usuario.ContrasenaHash);

                return await _dbConnection.ExecuteScalarAsync<int>(sql, new
                {
                    usuario.Nombre,
                    usuario.Apellido,
                    usuario.Correo,
                    ContrasenaHash = hashedPassword,
                    usuario.Rol,
                    usuario.Estado
                });
            }
            catch (Exception ex)
            {
                throw new ExceptionManager($"Error creando usuario - {ex.Message}", ex);
            }
        }

        public async Task<int> Update(Usuario usuario)
        {
            try
            {
                string sql = UsuariosQueries.Update;

                return await _dbConnection.ExecuteAsync(sql, new
                {
                    usuario.Nombre,
                    usuario.Apellido,
                    usuario.Rol,
                    usuario.Estado,
                    usuario.UltimoAcceso,
                    usuario.UsuarioID
                });
            }
            catch (Exception ex)
            {
                throw new ExceptionManager("Error actualizando usuario", ex);
            }
        }

        public async Task<int> Delete(int id)
        {
            try
            {
                string sql = UsuariosQueries.Delete;
                return await _dbConnection.ExecuteAsync(sql, new { id });
            }
            catch (Exception ex)
            {
                throw new ExceptionManager($"Error eliminando usuario con ID {id}", ex);
            }
        }
    }
}
