<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="ServicioTecnico.Vistas.Login" %>
<!DOCTYPE html>
<html>
<head runat="server">
<meta charset="utf-8" />
<title>Iniciar sesión</title>
<link href="Estilos.css" rel="stylesheet" />
</head>
<body class="login-fondo">
<form id="form1" runat="server">
<div class="login-caja">
<h2>Servicio Técnico</h2>
<p>Iniciar sesión</p>
<label>Usuario</label>
<asp:TextBox ID="txtUsuario" runat="server" />
<label>Contraseña</label>
<asp:TextBox ID="txtClave" runat="server" TextMode="Password" />
<asp:Button ID="btnIngresar" runat="server" Text="Ingresar" CssClass="btn" OnClick="btnIngresar_Click" />
<asp:Label ID="lblMensaje" runat="server" CssClass="mensaje" />
</div>
</form>
</body>
</html>
 