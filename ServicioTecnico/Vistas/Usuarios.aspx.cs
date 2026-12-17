using System;
using ServicioTecnico.Logica;
using ServicioTecnico.Modelos;
namespace ServicioTecnico.Presentacion
{
    public partial class Usuarios : System.Web.UI.Page
    {
        private UsuarioLogica logica = new UsuarioLogica();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Admin"] == null)

            {

                Response.Redirect("~/Vistas/Login.aspx");

                return;

            }

            if (!IsPostBack)
                CargarTabla();
        }
        private void CargarTabla()
        {
            gvUsuarios.DataSource = logica.Listar();
            gvUsuarios.DataBind();
        }
        private void LimpiarCampos()
        {
            hdnId.Value = "";
            txtNombre.Text = "";
            txtCorreo.Text = "";
            txtTelefono.Text = "";
        }
        protected void btnAgregar_Click(object sender, EventArgs e)
        {
            var u = new Usuario
            {
                Nombre = txtNombre.Text,
                CorreoElectronico = txtCorreo.Text,
                Telefono = txtTelefono.Text
            };
            string error = logica.Insertar(u);
            lblMensaje.Text = error ?? "Usuario agregado.";
            if (error == null)
            {
                LimpiarCampos();
                CargarTabla();
            }
        }
        protected void btnModificar_Click(object sender, EventArgs e)
        {
            if (hdnId.Value == "")
            {
                lblMensaje.Text = "Seleccione un usuario de la tabla primero.";
                return;
            }
            var u = new Usuario
            {
                UsuarioID = int.Parse(hdnId.Value),
                Nombre = txtNombre.Text,
                CorreoElectronico = txtCorreo.Text,
                Telefono = txtTelefono.Text
            };
            string error = logica.Actualizar(u);
            lblMensaje.Text = error ?? "Usuario modificado.";
            if (error == null)
            {
                LimpiarCampos();
                CargarTabla();
            }
        }
        protected void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            lblMensaje.Text = "";
        }
        protected void gvUsuarios_SelectedIndexChanged(object sender, EventArgs e)
        {
            var fila = gvUsuarios.SelectedRow;
            hdnId.Value = gvUsuarios.SelectedDataKey.Value.ToString();
            txtNombre.Text = Server.HtmlDecode(fila.Cells[1].Text);
            txtCorreo.Text = Server.HtmlDecode(fila.Cells[2].Text);
            txtTelefono.Text = Server.HtmlDecode(fila.Cells[3].Text);
        }
        protected void gvUsuarios_RowDeleting(object sender, System.Web.UI.WebControls.GridViewDeleteEventArgs e)
        {
            int id = (int)gvUsuarios.DataKeys[e.RowIndex].Value;
            try
            {
                logica.Eliminar(id);
                lblMensaje.Text = "Usuario eliminado.";
            }
            catch (Exception)
            {
                lblMensaje.Text = "No se puede eliminar: el usuario tiene equipos asociados.";
            }
            CargarTabla();
        }
    }
}