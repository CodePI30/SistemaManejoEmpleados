using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaManejoEmpleados.Domain.Models
{
    public class LoginViewModel
    {
        public string Correo { get; set; } = string.Empty;
        public string Clave { get; set; } = string.Empty;
        public string? ErrorMessage { get; set; }
    }

}
