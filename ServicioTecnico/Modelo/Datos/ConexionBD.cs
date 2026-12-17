using System.Data.SqlClient;

namespace ServicioTecnico.Datos

{

    public class ConexionBD

    {

        private static string cadena =

            @"Server=DESKTOP-MUNRD6N\SQLEXPRESS;Database=ServicioTecnicoDB;Trusted_Connection=True;";

        public static SqlConnection ObtenerConexion()

        {

            return new SqlConnection(cadena);

        }

    }

}
