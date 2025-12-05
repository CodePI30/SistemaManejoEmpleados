using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaManejoEmpleados.Application.Contracts
{
    public interface IAuthentication
    {
        Task<string?> Login(string correo, string clave);
    }
}
