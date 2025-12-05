using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaManejoEmpleados.Repository.Queries
{
    public static class UsuariosQueries
    {
        public const string GetAll = @"
            SELECT * 
            FROM Usuarios;
        ";

        public const string GetById = @"
            SELECT * 
            FROM Usuarios
            WHERE UsuarioID = @id;
        ";

        public const string GetByCorreo = @"
            SELECT *
            FROM Usuarios
            WHERE Correo = @correo;
        ";

        public const string Create = @"
            INSERT INTO Usuarios
                (Nombre, Apellido, Correo, ContrasenaHash, Rol, Estado)
            VALUES
                (@Nombre, @Apellido, @Correo, @ContrasenaHash, @Rol, @Estado);

            SELECT CAST(SCOPE_IDENTITY() AS INT);
        ";

        public const string Update = @"
            UPDATE Usuarios
            SET 
                Nombre = @Nombre,
                Apellido = @Apellido,
                Rol = @Rol,
                Estado = @Estado,
                UltimoAcceso = @UltimoAcceso
            WHERE UsuarioID = @UsuarioID;
        ";

        public const string Delete = @"
            DELETE FROM Usuarios
            WHERE UsuarioID = @id;
        ";
    }
}
