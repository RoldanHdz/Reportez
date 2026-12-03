using Microsoft.Data.SqlClient;
using Reportez.Models;

namespace Reportez.Data;

public class UsuarioRepositorio : Repositorio<Usuario>
{
    protected override string Tabla => "Usuarios";
    protected override string ColumnaId => "IdUsuario";

    protected override Usuario Mapear(SqlDataReader r) => new Usuario
    {
        Id = r.GetInt32(r.GetOrdinal("IdUsuario")),
        Nombre = r.GetString(r.GetOrdinal("Nombre")),
        Telefono = Texto(r, "Telefono"),
        Correo = Texto(r, "Correo")
    };

    protected override string SqlInsertar => @"
        INSERT INTO Usuarios (Nombre, Telefono, Correo)
        OUTPUT INSERTED.IdUsuario
        VALUES (@Nombre, @Telefono, @Correo)";

    protected override string SqlActualizar => @"
        UPDATE Usuarios SET Nombre = @Nombre, Telefono = @Telefono, Correo = @Correo
        WHERE IdUsuario = @Id";

    protected override void AgregarParametros(SqlCommand cmd, Usuario u)
    {
        cmd.Parameters.AddWithValue("@Nombre", u.Nombre);
        cmd.Parameters.AddWithValue("@Telefono", Valor(u.Telefono));
        cmd.Parameters.AddWithValue("@Correo", Valor(u.Correo));
    }
}
