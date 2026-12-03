using Microsoft.Data.SqlClient;

namespace Reportez.Data;

public static class Conexion
{
    public const string CadenaConexion = "Server=localhost;Database=ReportesCiudadanos;User Id=Reportez;Password=PassReportez26#;TrustServerCertificate=True;";
    public static SqlConnection Crear() => new SqlConnection(CadenaConexion);
}
