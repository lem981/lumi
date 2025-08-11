<%@ Page Language="C#" MasterPageFile="~/Contenedor.Master" AutoEventWireup="true"
    CodeBehind="AreasAcademicasEditar.aspx.cs" Inherits="Lumini.AreasAcademicasEditar" Title="Areas Académicas - Editar" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>

<%--Head Content--%>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="App_Themes/Principal/default.css" rel="stylesheet" type="text/css" />
</asp:Content>

<%--Body Content--%>
<asp:Content ID="Content2" ContentPlaceHolderID="body" runat="server">
    <div class="contenido">
        <!-- Panel Titulo -->
        <cc1:RoundedCornersExtender ID="RoundedCornersExtender1" TargetControlID="divTitulo" Radius="8" Corners="All" runat="server"></cc1:RoundedCornersExtender>
        <div id="divTitulo" class="roundedBox beige" runat="server">
            <span id="spaTitulo" class="titAreas" runat="server">Areas Académicas - Editar</span>
        </div>
        <br />
        <!-- Panel Atributos -->
        <cc1:RoundedCornersExtender ID="RoundedCornersExtender2" TargetControlID="divAtributos" Radius="8" Corners="All" runat="server"></cc1:RoundedCornersExtender>
        <div id="divAtributos" class="roundedBox" align="left" runat="server">
        <table>
            <tr>
                <td>
                    <asp:Label ID="lblDescripcionCorta" Text="Descripción corta" cssclass="lblForm" runat="server"></asp:Label>
                </td>
                <td>
                    <asp:TextBox ID="txtDescripcionCorta" width="300px" cssclass="textForm" maxlength="10" runat="server"></asp:TextBox>
                    <asp:RequiredFieldValidator id="rfvDescripcionCorta" ControlToValidate="txtDescripcionCorta" cssclass="textForm" ValidationGroup="vgEdicion" width="1px" Runat="server">*</asp:RequiredFieldValidator>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="lblDescripcionInterna" cssclass="lblForm" Text="Descripción interna" runat="server"></asp:Label>
                </td>
                <td>
                    <asp:TextBox ID="txtDescripcionInterna" cssclass="textForm" width="300px" maxlength="50" runat="server"></asp:TextBox>
                    <asp:RequiredFieldValidator id="rfvDescripcionInterna" ControlToValidate="txtDescripcionInterna" ValidationGroup="vgEdicion" width="1px" Runat="server">*</asp:RequiredFieldValidator>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="lblDescripcionExterna" cssclass="lblForm" Text="Descripción externa" runat="server"></asp:Label>
                </td>
                <td>
                    <asp:TextBox ID="txtDescripcionExterna" cssclass="textForm" width="300px" maxlength="50" runat="server"></asp:TextBox>
                    <asp:RequiredFieldValidator id="rfvDescripcionExterna" ControlToValidate="txtDescripcionExterna" ValidationGroup="vgEdicion" width="1px" Runat="server">*</asp:RequiredFieldValidator>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="lblDescripcionExtIngles" cssclass="lblForm" Text="Descripción externa inglés" runat="server"></asp:Label>
                </td>
                <td>
                    <asp:TextBox ID="txtDescripcionExtIngles" cssclass="textForm" width="300px" maxlength="50" runat="server"></asp:TextBox>
                </td>
            </tr>
            <tr height="10"><td>&nbsp;</td></tr>
            <tr>
                <td colspan="2">
                    <asp:ValidationSummary ID="ValidationSummary" HeaderText="Campos inválidos" ShowMessageBox="false" ShowSummary="true" ValidationGroup="vgEdicion" runat="server" />
                </td>
            </tr>
        </table>
        </div>
        <br />
        <!-- Panel Botones -->
        <cc1:RoundedCornersExtender ID="RoundedCornersExtender3" TargetControlID="divBotonera" Radius="8" Corners="All" runat="server"></cc1:RoundedCornersExtender>
        <div id="divBotonera" class="roundedBox beige" runat="server">
            <table width="100%" border="0" cellpadding="0" cellspacing="0">
                <tr>
                    <td style="text-align:center;">
                        <asp:ImageButton ID="btnGrabar" ToolTip="Grabar" ImageUrl="../Imagenes/bot_grabar.gif" onmouseover="this.src='../Imagenes/bot_grabar_f2.gif'" onmouseout="this.src='../Imagenes/bot_grabar.gif'" ValidationGroup="vgEdicion" runat="server" />
                        &nbsp;&nbsp;
                        <asp:ImageButton ID="btnCancelar" ToolTip="Cancelar" ImageUrl="../Imagenes/bot_cancelar.gif" onmouseover="this.src='../Imagenes/bot_cancelar_f2.gif'" onmouseout="this.src='../Imagenes/bot_cancelar.gif'" runat="server" />
                    </td>
                </tr>
            </table>
        </div>
    </div>
</asp:Content>
