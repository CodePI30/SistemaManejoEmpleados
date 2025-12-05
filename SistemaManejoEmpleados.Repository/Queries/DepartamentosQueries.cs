using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaManejoEmpleados.Repository.Queries
{
    public static class DepartamentosQueries
    {
        public const string GetAll = @"
            SELECT DepartamentoID, Nombre, Descripcion, FechaCreacion
            FROM rrhh.Departamentos";

        public const string GetById = @"
            SELECT DepartamentoID, Nombre, Descripcion, FechaCreacion
            FROM rrhh.Departamentos
            WHERE DepartamentoID = @id";

        public const string Create = @"
            INSERT INTO rrhh.Departamentos
                (Nombre, Descripcion, FechaCreacion)
            VALUES
                (@Nombre, @Descripcion, @FechaCreacion);

            SELECT CAST(SCOPE_IDENTITY() AS INT);";

        public const string Update = @"
            UPDATE rrhh.Departamentos
            SET Nombre = @Nombre,
                Descripcion = @Descripcion
            WHERE DepartamentoID = @DepartamentoID";

        public const string Delete = @"
            DELETE FROM rrhh.Departamentos 
            WHERE DepartamentoID = @id";
    }
}
