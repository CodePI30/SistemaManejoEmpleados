using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaManejoEmpleados.Repository.Queries
{
    public static class CargosQueries
    {
        public const string GetAll = @"
            SELECT CargoID, Nombre, Descripcion, SalarioBaseMin, 
                   SalarioBaseMax, FechaCreacion
            FROM rrhh.Cargos";

        public const string GetById = @"
            SELECT CargoID, Nombre, Descripcion, SalarioBaseMin, 
                   SalarioBaseMax, FechaCreacion
            FROM rrhh.Cargos
            WHERE CargoID = @id";

        public const string Create = @"
            INSERT INTO rrhh.Cargos 
                (Nombre, Descripcion, SalarioBaseMin, SalarioBaseMax, FechaCreacion)
            VALUES 
                (@Nombre, @Descripcion, @SalarioBaseMin, @SalarioBaseMax, @FechaCreacion);

            SELECT CAST(SCOPE_IDENTITY() AS INT);";

        public const string Update = @"
            UPDATE rrhh.Cargos
            SET Nombre = @Nombre,
                Descripcion = @Descripcion,
                SalarioBaseMin = @SalarioBaseMin,
                SalarioBaseMax = @SalarioBaseMax
            WHERE CargoID = @CargoID";

        public const string Delete = @"
            DELETE FROM rrhh.Cargos 
            WHERE CargoID = @id";
    }
}
