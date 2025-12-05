using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaManejoEmpleados.Repository.Queries
{
    public static class EmpleadosQueries
    {
        public const string GetAll = @"
        SELECT EmpleadoID, Nombre, DepartamentoID, CargoID,
               FechaInicio, Salario, Estado, TiempoAnios, TiempoMeses,
               AFP_Importe AS AFPImporte,
               ARS_Importe AS ARSImporte,
               ISR_Importe AS ISRImporte,
               FechaCreacion, FechaModificacion
        FROM rrhh.Empleados";

        public const string GetById = @"
        SELECT EmpleadoID, Nombre, DepartamentoID, CargoID,
               FechaInicio, Salario, Estado, TiempoAnios, TiempoMeses,
               AFP_Importe AS AFPImporte,
               ARS_Importe AS ARSImporte,
               ISR_Importe AS ISRImporte,
               FechaCreacion, FechaModificacion
        FROM rrhh.Empleados
        WHERE EmpleadoID = @id";

        public const string Create = @"
        INSERT INTO rrhh.Empleados
            (Nombre, DepartamentoID, CargoID, FechaInicio, Salario, Estado)
        VALUES
            (@Nombre, @DepartamentoID, @CargoID, @FechaInicio, @Salario, @Estado);

        SELECT CAST(SCOPE_IDENTITY() AS INT);";

        public const string Update = @"
        UPDATE rrhh.Empleados
        SET Nombre = @Nombre,
            DepartamentoID = @DepartamentoID,
            CargoID = @CargoID,
            FechaInicio = @FechaInicio,
            Salario = @Salario,
            Estado = @Estado
        WHERE EmpleadoID = @EmpleadoID";

        public const string Delete = @"
        DELETE FROM rrhh.Empleados 
        WHERE EmpleadoID = @id";
    }
}
