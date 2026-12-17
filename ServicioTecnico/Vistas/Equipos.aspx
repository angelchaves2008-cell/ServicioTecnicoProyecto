<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Equipos.aspx.cs" Inherits="ServicioTecnico.Vistas.Equipos" %>
<!DOCTYPE html>
<html>
<head runat="server">
<meta charset="utf-8" />
<title>Equipos</title>
<link href="Estilos.css" rel="stylesheet" />
</head>
<body>
<form id="form1" runat="server">
<div class="barra">
<span class="marca">Servicio Técnico</span>
<nav>
<a href="Usuarios.aspx">Usuarios</a>
<a href="Equipos.aspx">Equipos</a>
<a href="Tecnicos.aspx">Técnicos</a>
<a href="Login.aspx?salir=1">Cerrar sesión</a>
</nav>
</div>
<div class="contenido">
<div class="tarjeta">
<h2>Equipos</h2>
<asp:HiddenField ID="hdnId" runat="server" />
<label>Tipo de equipo</label>
<asp:TextBox ID="txtTipo" runat="server" />
<label>Modelo</label>
<asp:TextBox ID="txtModelo" runat="server" />
<label>Usuario</label>
<asp:DropDownList ID="ddlUsuario" runat="server" />
<asp:Button ID="btnAgregar" runat="server" Text="Agregar" CssClass="btn" OnClick="btnAgregar_Click" />
<asp:Button ID="btnModificar" runat="server" Text="Modificar" CssClass="btn" OnClick="btnModificar_Click" />
<asp:Button ID="btnLimpiar" runat="server" Text="Limpiar" CssClass="btn btn-sec" OnClick="btnLimpiar_Click" />
<asp:Label ID="lblMensaje" runat="server" CssClass="mensaje" />
</div>
<div class="tarjeta">
<asp:GridView ID="gvEquipos" runat="server" AutoGenerateColumns="False"

                    CssClass="tabla" GridLines="None" DataKeyNames="EquipoID,UsuarioID"

                    OnSelectedIndexChanged="gvEquipos_SelectedIndexChanged"

                    OnRowDeleting="gvEquipos_RowDeleting">
<Columns>
<asp:BoundField DataField="EquipoID" HeaderText="ID" />
<asp:BoundField DataField="TipoEquipo" HeaderText="Tipo" />
<asp:BoundField DataField="Modelo" HeaderText="Modelo" />
<asp:BoundField DataField="NombreUsuario" HeaderText="Usuario" />
<asp:CommandField ShowSelectButton="True" SelectText="Seleccionar" />
<asp:CommandField ShowDeleteButton="True" DeleteText="Eliminar" />
</Columns>
</asp:GridView>
</div>
</div>
</form>
</body>
</html>
 