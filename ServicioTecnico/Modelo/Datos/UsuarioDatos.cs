using System;

using System.Collections.Generic;

using System.Data;

using System.Data.SqlClient;

using ServicioTecnico.Modelos;

namespace ServicioTecnico.Datos

{

    public class UsuarioDatos

    {

        private SqlCommand Proc(SqlConnection con, string nombre)

        {

            return new SqlCommand(nombre, con) { CommandType = CommandType.StoredProcedure };

        }

        public List<Usuario> Listar()

        {

            var lista = new List<Usuario>();

            using (var con = ConexionBD.ObtenerConexion())

            using (var cmd = Proc(con, "usp_Usuarios_Listar"))

            {

                con.Open();

                using (var lector = cmd.ExecuteReader())

                {

                    while (lector.Read())

                    {

                        lista.Add(new Usuario

                        {

                            UsuarioID = lector.GetInt32(0),

                            Nombre = lector.GetString(1),

                            CorreoElectronico = lector.GetString(2),

                            Telefono = lector.IsDBNull(3) ? "" : lector.GetString(3)

                        });

                    }

                }

            }

            return lista;

        }

        public void Insertar(Usuario u)

        {

            using (var con = ConexionBD.ObtenerConexion())

            using (var cmd = Proc(con, "usp_Usuarios_Insertar"))

            {

                cmd.Parameters.AddWithValue("@Nombre", u.Nombre);

                cmd.Parameters.AddWithValue("@CorreoElectronico", u.CorreoElectronico);

                cmd.Parameters.AddWithValue("@Telefono", (object)u.Telefono ?? DBNull.Value);

                con.Open();

                cmd.ExecuteNonQuery();

            }

        }

        public void Actualizar(Usuario u)

        {

            using (var con = ConexionBD.ObtenerConexion())

            using (var cmd = Proc(con, "usp_Usuarios_Actualizar"))

            {

                cmd.Parameters.AddWithValue("@UsuarioID", u.UsuarioID);

                cmd.Parameters.AddWithValue("@Nombre", u.Nombre);

                cmd.Parameters.AddWithValue("@CorreoElectronico", u.CorreoElectronico);

                cmd.Parameters.AddWithValue("@Telefono", (object)u.Telefono ?? DBNull.Value);

                con.Open();

                cmd.ExecuteNonQuery();

            }

        }

        public void Eliminar(int id)

        {

            using (var con = ConexionBD.ObtenerConexion())

            using (var cmd = Proc(con, "usp_Usuarios_Eliminar"))

            {

                cmd.Parameters.AddWithValue("@UsuarioID", id);

                con.Open();

                cmd.ExecuteNonQuery();

            }

        }

    }

}
