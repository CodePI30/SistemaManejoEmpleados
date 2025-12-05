using Dapper;
using SistemaManejoEmpleados.Domain.Contracts;
using SistemaManejoEmpleados.Domain.Models;
using SistemaManejoEmpleados.Repository.Queries;
using SistemaManejoEmpleados.Domain.ExceptionMann;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace SistemaManejoEmpleados.Repository.DataActions
{
    public class EmpleadosData : IEmpleadosData
    {
        private readonly IDbConnection _dbConnection;

        public EmpleadosData(IDbConnection db)
        {
            _dbConnection = db;
        }

        public async Task<IEnumerable<Empleados>> GetAll()
        {
            try
            {
                var result = await _dbConnection.QueryAsync<Empleados>(EmpleadosQueries.GetAll);

                return result;
            }
            catch (Exception ex)
            {
                throw new ExceptionManager("Error obteniendo todos los empleados.", ex);
            }
        }

        public async Task<Empleados?> GetById(int id)
        {
            try
            {
                var emp = await _dbConnection.QueryFirstOrDefaultAsync<Empleados>(
                    EmpleadosQueries.GetById,
                    new { id }
                );

                return emp;
            }
            catch (Exception ex)
            {
                throw new ExceptionManager($"Error obteniendo el empleado con ID {id}.", ex);
            }
        }

        public async Task<int> Create(Empleados emp)
        {
            try
            {
                return await _dbConnection.ExecuteScalarAsync<int>(
                    EmpleadosQueries.Create,
                    new
                    {
                        emp.Nombre,
                        emp.DepartamentoID,
                        emp.CargoID,
                        emp.FechaInicio,
                        emp.Salario,
                        emp.Estado,
                        emp.TiempoAnios,
                        emp.TiempoMeses,
                        emp.AFPImporte,
                        emp.ARSImporte,
                        emp.ISRImporte,
                        emp.FechaCreacion,
                        emp.FechaModificacion
                    }
                );
            }
            catch (Exception ex)
            {
                throw new ExceptionManager("Error creando un nuevo empleado.", ex);
            }
        }

        public async Task<int> Update(Empleados emp)
        {
            try
            {
                return await _dbConnection.ExecuteAsync(
                    EmpleadosQueries.Update,
                    new
                    {
                        emp.Nombre,
                        emp.DepartamentoID,
                        emp.CargoID,
                        emp.FechaInicio,
                        emp.Salario,
                        emp.Estado,
                        emp.TiempoAnios,
                        emp.TiempoMeses,
                        emp.AFPImporte,
                        emp.ARSImporte,
                        emp.ISRImporte,
                        emp.FechaModificacion,
                        emp.EmpleadoID
                    }
                );
            }
            catch (Exception ex)
            {
                throw new ExceptionManager($"Error actualizando el empleado con ID {emp.EmpleadoID}.", ex);
            }
        }

        public async Task<int> Delete(int id)
        {
            try
            {
                return await _dbConnection.ExecuteAsync(
                    EmpleadosQueries.Delete,
                    new { id }
                );
            }
            catch (Exception ex)
            {
                throw new ExceptionManager($"Error eliminando el empleado con ID {id}.", ex);
            }
        }
    }
}
