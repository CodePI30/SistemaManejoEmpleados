using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaManejoEmpleados.Domain.ExceptionMann
{
    public class ExceptionManager : Exception
    {
        public ExceptionManager(string message)
    : base(message)
        {

        }

        public ExceptionManager(string message, Exception exception)
            : base(message, exception)
        {

        }
    }
}
