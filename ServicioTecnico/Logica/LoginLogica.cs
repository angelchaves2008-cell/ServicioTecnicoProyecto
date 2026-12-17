using ServicioTecnico.Datos;

namespace ServicioTecnico.Logica

{

    public class LoginLogica

    {

        private LoginDatos datos = new LoginDatos();

        public string Iniciar(string usuario, string clave)

        {

            if (string.IsNullOrWhiteSpace(usuario) || string.IsNullOrWhiteSpace(clave))

                return "Ingrese el usuario y la contraseña.";

            if (!datos.ValidarCredenciales(usuario.Trim(), clave))

                return "Usuario o contraseña incorrectos.";

            return null;

        }

    }

}
