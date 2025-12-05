using SistemaManejoEmpleados.Application.Contracts;
using SistemaManejoEmpleados.Domain.Contracts;
using SistemaManejoEmpleados.Domain.ExceptionMann;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaManejoEmpleados.Application.Services
{
    public class Authentication : IAuthentication
    {
        private readonly IAuthService _authService;

        public Authentication(IAuthService authService)
        {
            _authService = authService;
        }

        public async Task<string?> Login(string correo, string clave)
        {
            try
            {
                return await _authService.Login(correo, clave);
            }
            catch (Exception ex)
            {
                throw new ExceptionManager($"Error realizando login para el usuario con correo {correo}", ex);
            }
        }
    }
}
