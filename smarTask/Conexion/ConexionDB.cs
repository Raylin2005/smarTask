using Microsoft.Data.SqlClient;

namespace smarTask.Datos.Conexion
{
    public static class ConexionBD
    {
        private static string cadenaConexion =
            "Server=.;Database=SmartTask;Trusted_Connection=True;TrustServerCertificate=True;";

        public static SqlConnection ObtenerConexion()
        {
            return new SqlConnection(cadenaConexion);
        }
    }
}