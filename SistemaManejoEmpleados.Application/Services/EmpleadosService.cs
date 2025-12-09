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
    public class EmpleadosService : IEmpleadosService
    {
        private readonly IEmpleadosData empleadosData;
        private readonly ICargosData cargosData;

        public EmpleadosService(IEmpleadosData empleadosData, ICargosData cargosData)
        {
            this.empleadosData = empleadosData;
            this.cargosData = cargosData;
        }

        public async Task<IEnumerable<Empleados>> GetAll()
        {
            try
            {
                return await empleadosData.GetAll();
            }
            catch (Exception ex)
            {
                throw new ExceptionManager("Error obteniendo todos los empleados", ex);
            }
        }

        public async Task<Empleados?> GetById(int id)
        {
            try
            {
                return await empleadosData.GetById(id);
            }
            catch (Exception ex)
            {
                throw new ExceptionManager($"Error obteniendo el empleado con ID {id}", ex);
            }
        }

        public async Task<int> Create(Empleados emp)
        {
            try
            {
                var cargo = await cargosData.GetById(emp.CargoID);

                if (emp.Salario < cargo.SalarioBaseMin || emp.Salario > cargo.SalarioBaseMax)
                {
                    throw new ExceptionManager("El salario no coincide con el rango salarial permitido en el cargo");
                }

                return await empleadosData.Create(emp);
            }
            catch (Exception ex) when (!(ex is ExceptionManager))
            {
                throw new ExceptionManager("Error creando el empleado", ex);
            }
        }

        public async Task<int> Update(Empleados emp)
        {
            try
            {
                var cargo = await cargosData.GetById(emp.CargoID);

                if (emp.Salario < cargo.SalarioBaseMin || emp.Salario > cargo.SalarioBaseMax)
                {
                    throw new ExceptionManager("El salario no coincide con el rango salarial permitido en el cargo");
                }

                emp.FechaModificacion = DateTime.Now;

                return await empleadosData.Update(emp);
            }
            catch (Exception ex) when (!(ex is ExceptionManager))
            {
                throw new ExceptionManager($"Error actualizando el empleado con ID {emp.EmpleadoID}", ex);
            }
        }

        public async Task<int> Delete(int id)
        {
            try
            {
                return await empleadosData.Delete(id);
            }
            catch (Exception ex)
            {
                throw new ExceptionManager($"Error eliminando el empleado con ID {id}", ex);
            }
        }
    }
}
