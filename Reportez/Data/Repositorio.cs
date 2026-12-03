using Microsoft.Data.SqlClient;
using Reportez.Models;

namespace Reportez.Data;

public abstract class Repositorio<T> where T : EntidadBase
{
    protected abstract string Tabla { get; }
    protected abstract string ColumnaId { get; }
    protected abstract T Mapear(SqlDataReader reader);

    protected virtual string SqlInsertar =>
        throw new NotSupportedException($"La tabla {Tabla} no permite insertar.");
    protected virtual string SqlActualizar =>
        throw new NotSupportedException($"La tabla {Tabla} no permite actualizar.");
    protected virtual void AgregarParametros(SqlCommand cmd, T entidad) { }

    public async Task<List<T>> ObtenerTodosAsync(CancellationToken ct = default)
    {
        var lista = new List<T>();
        await using var con = Conexion.Crear();
        await con.OpenAsync(ct);
        await using var cmd = new SqlCommand($"SELECT * FROM {Tabla} ORDER BY {ColumnaId}", con);
        await using var reader = await cmd.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
            lista.Add(Mapear(reader));
        return lista;
    }

    public async Task<T?> ObtenerPorIdAsync(int id, CancellationToken ct = default)
    {
        await using var con = Conexion.Crear();
        await con.OpenAsync(ct);
        await using var cmd = new SqlCommand($"SELECT * FROM {Tabla} WHERE {ColumnaId} = @Id", con);
        cmd.Parameters.AddWithValue("@Id", id);
        await using var reader = await cmd.ExecuteReaderAsync(ct);
        return await reader.ReadAsync(ct) ? Mapear(reader) : null;
    }

    public async Task<int> InsertarAsync(T entidad, CancellationToken ct = default)
    {
        await using var con = Conexion.Crear();
        await con.OpenAsync(ct);
        await using var cmd = new SqlCommand(SqlInsertar, con);
        AgregarParametros(cmd, entidad);
        var nuevoId = await cmd.ExecuteScalarAsync(ct);   // el SQL devuelve el Id generado
        entidad.Id = Convert.ToInt32(nuevoId);
        return entidad.Id;
    }

    public async Task<bool> ActualizarAsync(T entidad, CancellationToken ct = default)
    {
        await using var con = Conexion.Crear();
        await con.OpenAsync(ct);
        await using var cmd = new SqlCommand(SqlActualizar, con);
        AgregarParametros(cmd, entidad);
        cmd.Parameters.AddWithValue("@Id", entidad.Id);
        return await cmd.ExecuteNonQueryAsync(ct) > 0;
    }

    public async Task<bool> EliminarAsync(int id, CancellationToken ct = default)
    {
        await using var con = Conexion.Crear();
        await con.OpenAsync(ct);
        await using var cmd = new SqlCommand($"DELETE FROM {Tabla} WHERE {ColumnaId} = @Id", con);
        cmd.Parameters.AddWithValue("@Id", id);
        return await cmd.ExecuteNonQueryAsync(ct) > 0;
    }

    protected static string? Texto(SqlDataReader r, string columna)
    {
        int i = r.GetOrdinal(columna);
        return r.IsDBNull(i) ? null : r.GetString(i);
    }

    protected static object Valor(string? texto) => (object?)texto ?? DBNull.Value;
}
