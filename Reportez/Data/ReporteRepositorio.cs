using Microsoft.Data.SqlClient;
using Reportez.Models;

namespace Reportez.Data;

public class ReporteRepositorio : Repositorio<Reporte>
{
    protected override string Tabla => "Reportes";
    protected override string ColumnaId => "IdReporte";

    // Convierte una fila de SQL en el tipo de reporte correcto (Bache, Alumbrado o Basura)
    protected override Reporte Mapear(SqlDataReader r)
    {
        var reporte = ReporteFactory.Crear(r.GetInt32(r.GetOrdinal("IdCategoria")));
        reporte.Id = r.GetInt32(r.GetOrdinal("IdReporte"));
        reporte.Titulo = r.GetString(r.GetOrdinal("Titulo"));
        reporte.Descripcion = Texto(r, "Descripcion");
        reporte.Referencia = Texto(r, "Referencia");
        reporte.FechaCreacion = r.GetDateTime(r.GetOrdinal("FechaCreacion"));
        reporte.Estado = r.GetString(r.GetOrdinal("Estado"));
        reporte.IdUsuario = r.GetInt32(r.GetOrdinal("IdUsuario"));
        reporte.IdColonia = r.GetInt32(r.GetOrdinal("IdColonia"));

        var dato = Texto(r, "DatoEspecifico");
        if (dato != null)
            reporte.DatoEspecifico = dato;

        return reporte;
    }

    protected override string SqlInsertar => @"
        INSERT INTO Reportes (Titulo, Descripcion, Referencia, FechaCreacion, Estado,
                              DatoEspecifico, IdUsuario, IdCategoria, IdColonia)
        OUTPUT INSERTED.IdReporte
        VALUES (@Titulo, @Descripcion, @Referencia, @FechaCreacion, @Estado,
                @DatoEspecifico, @IdUsuario, @IdCategoria, @IdColonia)";

    protected override string SqlActualizar => @"
        UPDATE Reportes
        SET Titulo = @Titulo, Descripcion = @Descripcion, Referencia = @Referencia,
            FechaCreacion = @FechaCreacion, Estado = @Estado, DatoEspecifico = @DatoEspecifico,
            IdUsuario = @IdUsuario, IdCategoria = @IdCategoria, IdColonia = @IdColonia
        WHERE IdReporte = @Id";

    protected override void AgregarParametros(SqlCommand cmd, Reporte e)
    {
        cmd.Parameters.AddWithValue("@Titulo", e.Titulo);
        cmd.Parameters.AddWithValue("@Descripcion", Valor(e.Descripcion));
        cmd.Parameters.AddWithValue("@Referencia", Valor(e.Referencia));
        cmd.Parameters.AddWithValue("@FechaCreacion", e.FechaCreacion);
        cmd.Parameters.AddWithValue("@Estado", e.Estado);
        cmd.Parameters.AddWithValue("@DatoEspecifico", Valor(e.DatoEspecifico));
        cmd.Parameters.AddWithValue("@IdUsuario", e.IdUsuario);
        cmd.Parameters.AddWithValue("@IdCategoria", e.IdCategoria);
        cmd.Parameters.AddWithValue("@IdColonia", e.IdColonia);
    }
}
