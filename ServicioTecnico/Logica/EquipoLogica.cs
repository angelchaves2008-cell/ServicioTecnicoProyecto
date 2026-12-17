using System.Collections.Generic;
using ServicioTecnico.Datos;
using ServicioTecnico.Modelos;
namespace ServicioTecnico.Logica
{
    public class EquipoLogica
    {
        private EquipoDatos datos = new EquipoDatos();
        public List<Equipo> Listar()
        {
            return datos.Listar();
        }
        public string Insertar(Equipo e)
        {
            string error = Validar(e);
            if (error != null) return error;
            datos.Insertar(e);
            return null;
        }
        public string Actualizar(Equipo e)
        {
            string error = Validar(e);
            if (error != null) return error;
            datos.Actualizar(e);
            return null;
        }
        public void Eliminar(int id)
        {
            datos.Eliminar(id);
        }
        private string Validar(Equipo e)
        {
            if (string.IsNullOrWhiteSpace(e.TipoEquipo))
                return "El tipo de equipo es obligatorio.";
            if (string.IsNullOrWhiteSpace(e.Modelo))
                return "El modelo es obligatorio.";
            if (e.UsuarioID <= 0)
                return "Debe seleccionar un usuario.";
            return null;
        }
    }
}