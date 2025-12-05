using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaManejoEmpleados.Domain.Contracts
{
    public interface IAuthService
    {
        Task<string?> Login(string correo, string clave);
    }
}
