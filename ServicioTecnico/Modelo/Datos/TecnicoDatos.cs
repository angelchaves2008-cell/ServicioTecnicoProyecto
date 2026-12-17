using System;

using System.Collections.Generic;

using System.Data;

using System.Data.SqlClient;

using ServicioTecnico.Modelos;

namespace ServicioTecnico.Datos

{

    public class TecnicoDatos

    {

        private SqlCommand Proc(SqlConnection con, string nombre)

        {

            return new SqlCommand(nombre, con) { CommandType = CommandType.StoredProcedure };

        }

        public List<Tecnico> Listar()

        {

            var lista = new List<Tecnico>();

            using (var con = ConexionBD.ObtenerConexion())

            using (var cmd = Proc(con, "usp_Tecnicos_Listar"))

            {

                con.Open();

                using (var lector = cmd.ExecuteReader())

                {

                    while (lector.Read())

                    {

                        lista.Add(new Tecnico

                        {

                            TecnicoID = lector.GetInt32(0),

                            Nombre = lector.GetString(1),

                            Especialidad = lector.IsDBNull(2) ? "" : lector.GetString(2)

                        });

                    }

                }

            }

            return lista;

        }

        public void Insertar(Tecnico t)

        {

            using (var con = ConexionBD.ObtenerConexion())

            using (var cmd = Proc(con, "usp_Tecnicos_Insertar"))

            {

                cmd.Parameters.AddWithValue("@Nombre", t.Nombre);

                cmd.Parameters.AddWithValue("@Especialidad", (object)t.Especialidad ?? DBNull.Value);

                con.Open();

                cmd.ExecuteNonQuery();

            }

        }

        public void Actualizar(Tecnico t)

        {

            using (var con = ConexionBD.ObtenerConexion())

            using (var cmd = Proc(con, "usp_Tecnicos_Actualizar"))

            {

                cmd.Parameters.AddWithValue("@TecnicoID", t.TecnicoID);

                cmd.Parameters.AddWithValue("@Nombre", t.Nombre);

                cmd.Parameters.AddWithValue("@Especialidad", (object)t.Especialidad ?? DBNull.Value);

                con.Open();

                cmd.ExecuteNonQuery();

            }

        }

        public void Eliminar(int id)

        {

            using (var con = ConexionBD.ObtenerConexion())

            using (var cmd = Proc(con, "usp_Tecnicos_Eliminar"))

            {

                cmd.Parameters.AddWithValue("@TecnicoID", id);

                con.Open();

                cmd.ExecuteNonQuery();

            }

        }

    }

}
