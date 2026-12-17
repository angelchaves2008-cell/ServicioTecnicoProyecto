using System;

using System.Web.UI.WebControls;

using ServicioTecnico.Logica;

using ServicioTecnico.Modelos;

namespace ServicioTecnico.Vistas

{

    public partial class Tecnicos : System.Web.UI.Page

    {

        private TecnicoLogica logica = new TecnicoLogica();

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

            gvTecnicos.DataSource = logica.Listar();

            gvTecnicos.DataBind();

        }

        private void LimpiarCampos()

        {

            hdnId.Value = "";

            txtNombre.Text = "";

            txtEspecialidad.Text = "";

        }

        protected void btnAgregar_Click(object sender, EventArgs e)

        {

            var t = new Tecnico

            {

                Nombre = txtNombre.Text,

                Especialidad = txtEspecialidad.Text

            };

            string error = logica.Insertar(t);

            lblMensaje.Text = error ?? "Técnico agregado.";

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

                lblMensaje.Text = "Seleccione un técnico de la tabla primero.";

                return;

            }

            var t = new Tecnico

            {

                TecnicoID = int.Parse(hdnId.Value),

                Nombre = txtNombre.Text,

                Especialidad = txtEspecialidad.Text

            };

            string error = logica.Actualizar(t);

            lblMensaje.Text = error ?? "Técnico modificado.";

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

        protected void gvTecnicos_SelectedIndexChanged(object sender, EventArgs e)

        {

            var fila = gvTecnicos.SelectedRow;

            hdnId.Value = gvTecnicos.SelectedDataKey.Value.ToString();

            txtNombre.Text = Server.HtmlDecode(fila.Cells[1].Text);

            txtEspecialidad.Text = Server.HtmlDecode(fila.Cells[2].Text);

        }

        protected void gvTecnicos_RowDeleting(object sender, GridViewDeleteEventArgs e)

        {

            int id = (int)gvTecnicos.DataKeys[e.RowIndex].Value;

            try

            {

                logica.Eliminar(id);

                lblMensaje.Text = "Técnico eliminado.";

            }

            catch (Exception)

            {

                lblMensaje.Text = "No se puede eliminar: el técnico tiene asignaciones.";

            }

            CargarTabla();

        }

    }

}
