using SistemaManejoEmpleados.Application.Contracts;
using SistemaManejoEmpleados.Domain.Contracts;
using SistemaManejoEmpleados.Domain.ExceptionMann;
using SistemaManejoEmpleados.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaManejoEmpleados.Application.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IUsuariosData _usuariosData;

        public UsuarioService(IUsuariosData usuariosData)
        {
            _usuariosData = usuariosData;
        }

        public async Task<IEnumerable<Usuario>> GetAll()
        {
            try
            {
                return await _usuariosData.GetAll();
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
                return await _usuariosData.GetById(id);
            }
            catch (Exception ex)
            {
                throw new ExceptionManager($"Error obteniendo el usuario con ID {id}", ex);
            }
        }

        public async Task<Usuario?> GetByCorreo(string correo)
        {
            try
            {
                return await _usuariosData.GetByCorreo(correo);
            }
            catch (Exception ex)
            {
                throw new ExceptionManager($"Error obteniendo el usuario con correo {correo}", ex);
            }
        }

        public async Task<int> Create(Usuario usuario)
        {
            try
            {
                return await _usuariosData.Create(usuario);
            }
            catch (Exception ex)
            {
                throw new ExceptionManager($"Error creando el usuario {usuario.Nombre} {usuario.Apellido}", ex);
            }
        }

        public async Task<int> Update(Usuario usuario)
        {
            try
            {
                return await _usuariosData.Update(usuario);
            }
            catch (Exception ex)
            {
                throw new ExceptionManager($"Error actualizando el usuario con ID {usuario.UsuarioID}", ex);
            }
        }

        public async Task<int> Delete(int id)
        {
            try
            {
                return await _usuariosData.Delete(id);
            }
            catch (Exception ex)
            {
                throw new ExceptionManager($"Error eliminando el usuario con ID {id}", ex);
            }
        }
    }
}
