using System.Collections.Generic;

using ServicioTecnico.Datos;

using ServicioTecnico.Modelos;

namespace ServicioTecnico.Logica

{

    public class TecnicoLogica

    {

        private TecnicoDatos datos = new TecnicoDatos();

        public List<Tecnico> Listar()

        {

            return datos.Listar();

        }

        public string Insertar(Tecnico t)

        {

            string error = Validar(t);

            if (error != null) return error;

            datos.Insertar(t);

            return null;

        }

        public string Actualizar(Tecnico t)

        {

            string error = Validar(t);

            if (error != null) return error;

            datos.Actualizar(t);

            return null;

        }

        public void Eliminar(int id)

        {

            datos.Eliminar(id);

        }

        private string Validar(Tecnico t)

        {

            if (string.IsNullOrWhiteSpace(t.Nombre))

                return "El nombre es obligatorio.";

            return null;

        }

    }

}
