using Microsoft.Data.SqlClient;
using Reportez.Models;

namespace Reportez.Data;

public class CategoriaRepositorio : Repositorio<Categoria>
{
    protected override string Tabla => "Categorias";
    protected override string ColumnaId => "IdCategoria";

    protected override Categoria Mapear(SqlDataReader r) => new Categoria
    {
        Id = r.GetInt32(r.GetOrdinal("IdCategoria")),
        Nombre = r.GetString(r.GetOrdinal("Nombre")),
        Descripcion = Texto(r, "Descripcion")
    };
}

public class ColoniaRepositorio : Repositorio<Colonia>
{
    protected override string Tabla => "Colonias";
    protected override string ColumnaId => "IdColonia";

    protected override Colonia Mapear(SqlDataReader r) => new Colonia
    {
        Id = r.GetInt32(r.GetOrdinal("IdColonia")),
        Nombre = r.GetString(r.GetOrdinal("Nombre")),
        CodigoPostal = Texto(r, "CodigoPostal")
    };
}
