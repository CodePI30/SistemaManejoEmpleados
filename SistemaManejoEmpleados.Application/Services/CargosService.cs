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
    public class CargosService : ICargosService
    {
        private readonly ICargosData cargosData;

        public CargosService(ICargosData cargosData)
        {
            this.cargosData = cargosData;
        }

        public async Task<IEnumerable<Cargos>> GetAll()
        {
            try
            {
                return await cargosData.GetAll();
            }
            catch (Exception ex)
            {
                throw new ExceptionManager("Error obteniendo todos los cargos", ex);
            }
        }

        public async Task<Cargos?> GetById(int id)
        {
            try
            {
                return await cargosData.GetById(id);
            }
            catch (Exception ex)
            {
                throw new ExceptionManager($"Error obteniendo el cargo con ID {id}", ex);
            }
        }

        public async Task<int> Create(Cargos cargo)
        {
            try
            {
                return await cargosData.Create(cargo);
            }
            catch (Exception ex)
            {
                throw new ExceptionManager("Error creando un nuevo cargo", ex);
            }
        }

        public async Task<int> Update(Cargos cargo)
        {
            try
            {
                return await cargosData.Update(cargo);
            }
            catch (Exception ex)
            {
                throw new ExceptionManager($"Error actualizando el cargo con ID {cargo.CargoID}", ex);
            }
        }

        public async Task<int> Delete(int id)
        {
            try
            {
                return await cargosData.Delete(id);
            }
            catch (Exception ex)
            {
                throw new ExceptionManager($"Error eliminando el cargo con ID {id}, verifique que no haya empleados con el cargo asignado", ex);
            }
        }
    }
}
