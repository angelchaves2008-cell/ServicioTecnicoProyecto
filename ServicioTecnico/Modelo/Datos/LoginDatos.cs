using System.Data;

using System.Data.SqlClient;

namespace ServicioTecnico.Datos

{

    public class LoginDatos

    {

        public bool ValidarCredenciales(string usuario, string clave)

        {

            using (var con = ConexionBD.ObtenerConexion())

            using (var cmd = new SqlCommand("usp_Login", con) { CommandType = CommandType.StoredProcedure })

            {

                cmd.Parameters.AddWithValue("@NombreUsuario", usuario);

                cmd.Parameters.AddWithValue("@Clave", clave);

                con.Open();

                using (var lector = cmd.ExecuteReader())

                {

                    return lector.Read();

                }

            }

        }

    }

}
