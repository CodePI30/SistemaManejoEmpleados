using SistemaManejoEmpleados.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaManejoEmpleados.Application.Contracts
{
    public interface ICargosService
    {
        Task<IEnumerable<Cargos>> GetAll();
        Task<Cargos?> GetById(int id);
        Task<int> Create(Cargos cargo);
        Task<int> Update(Cargos cargo);
        Task<int> Delete(int id);
    }
}
