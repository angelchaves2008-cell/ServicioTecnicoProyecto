using System;

using System.Web.UI.WebControls;

using ServicioTecnico.Logica;

using ServicioTecnico.Modelos;

namespace ServicioTecnico.Vistas

{

    public partial class Equipos : System.Web.UI.Page

    {

        private EquipoLogica logica = new EquipoLogica();

        private UsuarioLogica usuarios = new UsuarioLogica();

        protected void Page_Load(object sender, EventArgs e)

        {
            if (Session["Admin"] == null)

            {

                Response.Redirect("~/Vistas/Login.aspx");

                return;

            }


            if (!IsPostBack)

            {

                CargarUsuarios();

                CargarTabla();

            }

        }

        private void CargarUsuarios()

        {

            ddlUsuario.DataSource = usuarios.Listar();

            ddlUsuario.DataTextField = "Nombre";

            ddlUsuario.DataValueField = "UsuarioID";

            ddlUsuario.DataBind();

            ddlUsuario.Items.Insert(0, new ListItem("-- Seleccione --", "0"));

        }

        private void CargarTabla()

        {

            gvEquipos.DataSource = logica.Listar();

            gvEquipos.DataBind();

        }

        private void LimpiarCampos()

        {

            hdnId.Value = "";

            txtTipo.Text = "";

            txtModelo.Text = "";

            ddlUsuario.SelectedValue = "0";

        }

        protected void btnAgregar_Click(object sender, EventArgs e)

        {

            var eq = new Equipo

            {

                TipoEquipo = txtTipo.Text,

                Modelo = txtModelo.Text,

                UsuarioID = int.Parse(ddlUsuario.SelectedValue)

            };

            string error = logica.Insertar(eq);

            lblMensaje.Text = error ?? "Equipo agregado.";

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

                lblMensaje.Text = "Seleccione un equipo de la tabla primero.";

                return;

            }

            var eq = new Equipo

            {

                EquipoID = int.Parse(hdnId.Value),

                TipoEquipo = txtTipo.Text,

                Modelo = txtModelo.Text,

                UsuarioID = int.Parse(ddlUsuario.SelectedValue)

            };

            string error = logica.Actualizar(eq);

            lblMensaje.Text = error ?? "Equipo modificado.";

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

        protected void gvEquipos_SelectedIndexChanged(object sender, EventArgs e)

        {

            var fila = gvEquipos.SelectedRow;

            hdnId.Value = gvEquipos.SelectedDataKey.Values["EquipoID"].ToString();

            txtTipo.Text = Server.HtmlDecode(fila.Cells[1].Text);

            txtModelo.Text = Server.HtmlDecode(fila.Cells[2].Text);

            ddlUsuario.SelectedValue = gvEquipos.SelectedDataKey.Values["UsuarioID"].ToString();

        }

        protected void gvEquipos_RowDeleting(object sender, GridViewDeleteEventArgs e)

        {

            int id = (int)gvEquipos.DataKeys[e.RowIndex].Values["EquipoID"];

            try

            {

                logica.Eliminar(id);

                lblMensaje.Text = "Equipo eliminado.";

            }

            catch (Exception)

            {

                lblMensaje.Text = "No se puede eliminar: el equipo tiene reparaciones asociadas.";

            }

            CargarTabla();

        }

    }

}
