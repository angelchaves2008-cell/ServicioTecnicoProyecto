using System;

using ServicioTecnico.Logica;

namespace ServicioTecnico.Vistas

{

    public partial class Login : System.Web.UI.Page

    {

        private LoginLogica logica = new LoginLogica();

        protected void Page_Load(object sender, EventArgs e)

        {

            if (!IsPostBack && Request.QueryString["salir"] == "1")

                Session.Clear();

        }

        protected void btnIngresar_Click(object sender, EventArgs e)

        {

            string error = logica.Iniciar(txtUsuario.Text, txtClave.Text);

            if (error != null)

            {

                lblMensaje.Text = error;

                return;

            }

            Session["Admin"] = txtUsuario.Text.Trim();

            Response.Redirect("~/Vistas/Usuarios.aspx");

        }

    }

}
 