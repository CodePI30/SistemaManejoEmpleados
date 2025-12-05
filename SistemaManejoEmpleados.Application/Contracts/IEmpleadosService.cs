using SistemaManejoEmpleados.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaManejoEmpleados.Application.Contracts
{
    public interface IEmpleadosService
    {
        Task<IEnumerable<Empleados>> GetAll();
        Task<Empleados?> GetById(int id);
        Task<int> Create(Empleados emp);
        Task<int> Update(Empleados emp);
        Task<int> Delete(int id);
    }
}
