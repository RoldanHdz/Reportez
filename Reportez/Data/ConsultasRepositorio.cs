using Microsoft.Data.SqlClient;
using Reportez.Models;

namespace Reportez.Data;

public class ConsultasRepositorio
{
    // JOIN 1: reportes con su categoría, colonia y usuario
    public async Task<List<ReporteDetalle>> ObtenerReportesDetalleAsync(CancellationToken ct = default)
    {
        const string sql = @"
            SELECT r.IdReporte, r.Titulo, r.Estado, r.FechaCreacion,
                   c.Nombre AS Categoria, co.Nombre AS Colonia, u.Nombre AS Reportante
            FROM Reportes r
            INNER JOIN Categorias c ON r.IdCategoria = c.IdCategoria
            INNER JOIN Colonias  co ON r.IdColonia   = co.IdColonia
            INNER JOIN Usuarios  u  ON r.IdUsuario   = u.IdUsuario
            ORDER BY r.FechaCreacion DESC";

        var lista = new List<ReporteDetalle>();
        await using var con = Conexion.Crear();
        await con.OpenAsync(ct);
        await using var cmd = new SqlCommand(sql, con);
        await using var r = await cmd.ExecuteReaderAsync(ct);
        while (await r.ReadAsync(ct))
        {
            lista.Add(new ReporteDetalle(
                r.GetInt32(0), r.GetString(1), r.GetString(2), r.GetDateTime(3),
                r.GetString(4), r.GetString(5), r.GetString(6)));
        }
        return lista;
    }

    // JOIN 2: cantidad de reportes por colonia y categoría
    public async Task<List<ConteoColoniaCategoria>> ObtenerConteoPorColoniaAsync(CancellationToken ct = default)
    {
        const string sql = @"
            SELECT co.Nombre AS Colonia, c.Nombre AS Categoria, COUNT(r.IdReporte) AS Total
            FROM Reportes r
            INNER JOIN Colonias   co ON r.IdColonia   = co.IdColonia
            INNER JOIN Categorias c  ON r.IdCategoria = c.IdCategoria
            GROUP BY co.Nombre, c.Nombre
            ORDER BY Total DESC";

        var lista = new List<ConteoColoniaCategoria>();
        await using var con = Conexion.Crear();
        await con.OpenAsync(ct);
        await using var cmd = new SqlCommand(sql, con);
        await using var r = await cmd.ExecuteReaderAsync(ct);
        while (await r.ReadAsync(ct))
            lista.Add(new ConteoColoniaCategoria(r.GetString(0), r.GetString(1), r.GetInt32(2)));
        return lista;
    }
}
