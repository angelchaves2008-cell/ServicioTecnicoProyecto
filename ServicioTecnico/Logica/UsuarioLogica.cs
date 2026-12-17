using System;
using System.Collections.Generic;
using System.Security.Policy;
using ServicioTecnico.Datos;
using ServicioTecnico.Modelos;
namespace ServicioTecnico.Logica
{
    public class UsuarioLogica
    {
        private UsuarioDatos datos = new UsuarioDatos();
        public List<Usuario> Listar()
        {
            return datos.Listar();
        }
        public string Insertar(Usuario u)
        {
            string error = Validar(u);
            if (error != null) return error;
            datos.Insertar(u);
            return null;
        }
        public string Actualizar(Usuario u)
        {
            string error = Validar(u);
            if (error != null) return error;
            datos.Actualizar(u);
            return null;
        }
        public void Eliminar(int id)
        {
            datos.Eliminar(id);
        }
        private string Validar(Usuario u)
        {
            if (string.IsNullOrWhiteSpace(u.Nombre))
                return "El nombre es obligatorio.";
            if (string.IsNullOrWhiteSpace(u.CorreoElectronico) || !u.CorreoElectronico.Contains("@"))
                return "El correo no es válido.";
            return null;
        }
    }
}