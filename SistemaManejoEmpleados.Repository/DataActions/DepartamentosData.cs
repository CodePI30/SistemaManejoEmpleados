using Dapper;
using SistemaManejoEmpleados.Domain.Contracts;
using SistemaManejoEmpleados.Domain.ExceptionMann;
using SistemaManejoEmpleados.Domain.Models;
using SistemaManejoEmpleados.Repository.Queries;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace SistemaManejoEmpleados.Repository.DataActions
{
    public class DepartamentosData : IDepartamentosData
    {
        private readonly IDbConnection _dbConnection;

        public DepartamentosData(IDbConnection db)
        {
            _dbConnection = db;
        }

        public async Task<IEnumerable<Departamentos>> GetAll()
        {
            try
            {
                return await _dbConnection.QueryAsync<Departamentos>(DepartamentosQueries.GetAll);
            }
            catch (Exception ex)
            {
                throw new ExceptionManager("Error obteniendo lista de departamentos", ex);
            }
        }

        public async Task<Departamentos?> GetById(int id)
        {
            try
            {
                return await _dbConnection.QueryFirstOrDefaultAsync<Departamentos>(
                    DepartamentosQueries.GetById,
                    new { id }
                );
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
                return await _dbConnection.ExecuteScalarAsync<int>(
                    DepartamentosQueries.Create,
                    new
                    {
                        dep.Nombre,
                        dep.Descripcion,
                        dep.FechaCreacion
                    }
                );
            }
            catch (Exception ex)
            {
                throw new ExceptionManager("Error creando el departamento", ex);
            }
        }

        public async Task<int> Update(Departamentos dep)
        {
            try
            {
                return await _dbConnection.ExecuteAsync(
                    DepartamentosQueries.Update,
                    new
                    {
                        dep.Nombre,
                        dep.Descripcion,
                        dep.DepartamentoID
                    }
                );
            }
            catch (Exception ex)
            {
                throw new ExceptionManager($"Error actualizando el departamento {dep.DepartamentoID}", ex);
            }
        }

        public async Task<int> Delete(int id)
        {
            try
            {
                return await _dbConnection.ExecuteAsync(
                    DepartamentosQueries.Delete,
                    new { id }
                );
            }
            catch (Exception ex)
            {
                throw new ExceptionManager($"Error eliminando el departamento con ID {id}, verifica que no hayan empleados aun en ese departamento", ex);
            }
        }
    }
}
