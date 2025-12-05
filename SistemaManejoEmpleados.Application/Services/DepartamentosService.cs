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
    public class DepartamentosService : IDepartamentosService
    {
        private readonly IDepartamentosData departamentosData;

        public DepartamentosService(IDepartamentosData departamentosData)
        {
            this.departamentosData = departamentosData;
        }

        public async Task<IEnumerable<Departamentos>> GetAll()
        {
            try
            {
                return await departamentosData.GetAll();
            }
            catch (Exception ex)
            {
                throw new ExceptionManager("Error obteniendo todos los departamentos", ex);
            }
        }

        public async Task<Departamentos?> GetById(int id)
        {
            try
            {
                return await departamentosData.GetById(id);
            }
            catch (Exception ex)
            {
                throw new ExceptionManager($"Error obteniendo el departamento con ID {id}", ex);
            }
        }

        public async Task<int> Create(Departamentos dep)
        {
            try
            {
                return await departamentosData.Create(dep);
            }
            catch (Exception ex)
            {
                throw new ExceptionManager("Error creando un nuevo departamento", ex);
            }
        }

        public async Task<int> Update(Departamentos dep)
        {
            try
            {
                return await departamentosData.Update(dep);
            }
            catch (Exception ex)
            {
                throw new ExceptionManager($"Error actualizando el departamento con ID {dep.DepartamentoID}", ex);
            }
        }

        public async Task<int> Delete(int id)
        {
            try
            {
                return await departamentosData.Delete(id);
            }
            catch (Exception ex)
            {
                throw new ExceptionManager($"Error eliminando el departamento con ID {id}, verifique que no hayan empleados aun en ese departamento", ex);
            }
        }
    }
}
