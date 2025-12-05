using SistemaManejoEmpleados.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaManejoEmpleados.Application.Contracts
{
    public interface IDepartamentosService
    {
        Task<IEnumerable<Departamentos>> GetAll();
        Task<Departamentos?> GetById(int id);
        Task<int> Create(Departamentos dep);
        Task<int> Update(Departamentos dep);
        Task<int> Delete(int id);
    }
}
