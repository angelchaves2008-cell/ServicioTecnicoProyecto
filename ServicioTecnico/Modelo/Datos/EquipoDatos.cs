using System.Collections.Generic;

using System.Data;

using System.Data.SqlClient;

using ServicioTecnico.Modelos;

namespace ServicioTecnico.Datos

{

    public class EquipoDatos

    {

        private SqlCommand Proc(SqlConnection con, string nombre)

        {

            return new SqlCommand(nombre, con) { CommandType = CommandType.StoredProcedure };

        }

        public List<Equipo> Listar()

        {

            var lista = new List<Equipo>();

            using (var con = ConexionBD.ObtenerConexion())

            using (var cmd = Proc(con, "usp_Equipos_Listar"))

            {

                con.Open();

                using (var lector = cmd.ExecuteReader())

                {

                    while (lector.Read())

                    {

                        lista.Add(new Equipo

                        {

                            EquipoID = lector.GetInt32(0),

                            TipoEquipo = lector.GetString(1),

                            Modelo = lector.GetString(2),

                            UsuarioID = lector.GetInt32(3),

                            NombreUsuario = lector.GetString(4)

                        });

                    }

                }

            }

            return lista;

        }

        public void Insertar(Equipo e)

        {

            using (var con = ConexionBD.ObtenerConexion())

            using (var cmd = Proc(con, "usp_Equipos_Insertar"))

            {

                cmd.Parameters.AddWithValue("@TipoEquipo", e.TipoEquipo);

                cmd.Parameters.AddWithValue("@Modelo", e.Modelo);

                cmd.Parameters.AddWithValue("@UsuarioID", e.UsuarioID);

                con.Open();

                cmd.ExecuteNonQuery();

            }

        }

        public void Actualizar(Equipo e)

        {

            using (var con = ConexionBD.ObtenerConexion())

            using (var cmd = Proc(con, "usp_Equipos_Actualizar"))

            {

                cmd.Parameters.AddWithValue("@EquipoID", e.EquipoID);

                cmd.Parameters.AddWithValue("@TipoEquipo", e.TipoEquipo);

                cmd.Parameters.AddWithValue("@Modelo", e.Modelo);

                cmd.Parameters.AddWithValue("@UsuarioID", e.UsuarioID);

                con.Open();

                cmd.ExecuteNonQuery();

            }

        }

        public void Eliminar(int id)

        {

            using (var con = ConexionBD.ObtenerConexion())

            using (var cmd = Proc(con, "usp_Equipos_Eliminar"))

            {

                cmd.Parameters.AddWithValue("@EquipoID", id);

                con.Open();

                cmd.ExecuteNonQuery();

            }

        }

    }

}
