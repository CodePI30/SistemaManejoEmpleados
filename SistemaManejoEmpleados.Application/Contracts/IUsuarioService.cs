using SistemaManejoEmpleados.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaManejoEmpleados.Application.Contracts
{
    public interface IUsuarioService
    {
        Task<IEnumerable<Usuario>> GetAll();
        Task<Usuario?> GetById(int id);
        Task<Usuario?> GetByCorreo(string correo);
        Task<int> Create(Usuario usuario);
        Task<int> Update(Usuario usuario);
        Task<int> Delete(int id);
    }
}
