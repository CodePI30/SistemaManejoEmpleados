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
    public class CargosData : ICargosData
    {
        private readonly IDbConnection _dbConnection;

        public CargosData(IDbConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }

        public async Task<IEnumerable<Cargos>> GetAll()
        {
            try
            {
                string sql = CargosQueries.GetAll;
                return await _dbConnection.QueryAsync<Cargos>(sql);
            }
            catch (Exception ex)
            {
                throw new ExceptionManager("Error al obtener la lista de cargos", ex);
            }
        }

        public async Task<Cargos?> GetById(int id)
        {
            try
            {
                string sql = CargosQueries.GetById;
                return await _dbConnection.QueryFirstOrDefaultAsync<Cargos>(sql, new { id });
            }
            catch (Exception ex)
            {
                throw new ExceptionManager($"Error al obtener el cargo con ID {id}", ex);
            }
        }

        public async Task<int> Create(Cargos cargo)
        {
            try
            {
                string sql = CargosQueries.Create;

                return await _dbConnection.ExecuteScalarAsync<int>(sql, new
                {
                    cargo.Nombre,
                    cargo.Descripcion,
                    cargo.SalarioBaseMin,
                    cargo.SalarioBaseMax,
                    cargo.FechaCreacion
                });
            }
            catch (Exception ex)
            {
                throw new ExceptionManager("Error al crear el cargo", ex);
            }
        }

        public async Task<int> Update(Cargos cargo)
        {
            try
            {
                string sql = CargosQueries.Update;

                return await _dbConnection.ExecuteAsync(sql, new
                {
                    cargo.Nombre,
                    cargo.Descripcion,
                    cargo.SalarioBaseMin,
                    cargo.SalarioBaseMax,
                    cargo.CargoID
                });
            }
            catch (Exception ex)
            {
                throw new ExceptionManager($"Error al actualizar el cargo con ID {cargo.CargoID}", ex);
            }
        }

        public async Task<int> Delete(int id)
        {
            try
            {
                string sql = CargosQueries.Delete;
                return await _dbConnection.ExecuteAsync(sql, new { id });
            }
            catch (Exception ex)
            {
                throw new ExceptionManager($"Error al eliminar el cargo con ID {id}, verifique que no hayan empleados con ese cargo", ex);
            }
        }
    }
}
