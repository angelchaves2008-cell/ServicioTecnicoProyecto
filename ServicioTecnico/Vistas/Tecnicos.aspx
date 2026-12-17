<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Tecnicos.aspx.cs" Inherits="ServicioTecnico.Vistas.Tecnicos" %>
<!DOCTYPE html>
<html>
<head runat="server">
<meta charset="utf-8" />
<title>Técnicos</title>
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
<h2>Técnicos</h2>
<asp:HiddenField ID="hdnId" runat="server" />
<label>Nombre</label>
<asp:TextBox ID="txtNombre" runat="server" />
<label>Especialidad</label>
<asp:TextBox ID="txtEspecialidad" runat="server" />
<asp:Button ID="btnAgregar" runat="server" Text="Agregar" CssClass="btn" OnClick="btnAgregar_Click" />
<asp:Button ID="btnModificar" runat="server" Text="Modificar" CssClass="btn" OnClick="btnModificar_Click" />
<asp:Button ID="btnLimpiar" runat="server" Text="Limpiar" CssClass="btn btn-sec" OnClick="btnLimpiar_Click" />
<asp:Label ID="lblMensaje" runat="server" CssClass="mensaje" />
</div>
<div class="tarjeta">
<asp:GridView ID="gvTecnicos" runat="server" AutoGenerateColumns="False"
                   CssClass="tabla" GridLines="None" DataKeyNames="TecnicoID"
                   OnSelectedIndexChanged="gvTecnicos_SelectedIndexChanged"
                   OnRowDeleting="gvTecnicos_RowDeleting">
<Columns>
<asp:BoundField DataField="TecnicoID" HeaderText="ID" />
<asp:BoundField DataField="Nombre" HeaderText="Nombre" />
<asp:BoundField DataField="Especialidad" HeaderText="Especialidad" />
<asp:CommandField ShowSelectButton="True" SelectText="Seleccionar" />
<asp:CommandField ShowDeleteButton="True" DeleteText="Eliminar" />
</Columns>
</asp:GridView>
</div>
</div>
</form>
</body>
</html>