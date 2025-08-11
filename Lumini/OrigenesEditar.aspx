<%@ Page Language="C#" MasterPageFile="~/Contenedor.Master" AutoEventWireup="true"
    CodeBehind="OrigenesEditar.aspx.cs" Inherits="Lumini.OrigenesEditar" Title="Orígenes - Listado" %>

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
            <span id="spaTitulo" class="titAreas" runat="server">Orígenes</span>
        </div>
        <br />
        <!-- Panel Atributos -->
        <cc1:RoundedCornersExtender ID="RoundedCornersExtender2" TargetControlID="divAtributos" Radius="8" Corners="All" runat="server"></cc1:RoundedCornersExtender>
        <div id="divAtributos" class="roundedBox" align="left" runat="server">
        <table>
            <tr>
                <td>
                    <asp:Label ID="lblDescripcion" cssclass="lblForm" Text="Descripción" runat="server"></asp:Label>
                </td>
                <td>
                    <asp:TextBox ID="txtDescripcion" cssclass="textForm" width="450px" maxlength="100" runat="server"></asp:TextBox>
                    <asp:RequiredFieldValidator id="rfvDescripcion" ControlToValidate="txtDescripcion" ValidationGroup="vgEdicion" width="1px" Runat="server">*</asp:RequiredFieldValidator>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="lblDescripcionCorta" cssclass="lblForm" Text="Descripción corta" runat="server"></asp:Label>
                </td>
                <td>
                    <asp:TextBox ID="txtDescripcionCorta" cssclass="textForm" width="450px" maxlength="50" runat="server" />
                    <asp:RequiredFieldValidator id="rfvDescripcionCorta" ControlToValidate="txtDescripcionCorta" ValidationGroup="vgEdicion" width="1px" Runat="server">*</asp:RequiredFieldValidator>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="lblTieneConvenio" cssclass="lblForm" Text="Tiene convenio" runat="server"></asp:Label>
                </td>
                <td>
                    <asp:CheckBox ID="chkTieneConvenio" runat="server" />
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
                        <asp:ImageButton ID="btnGrabar" ToolTip="Grabar" ImageUrl="~/Imagenes/bot_grabar.gif" onmouseover="this.src='../Imagenes/bot_grabar_f2.gif'" onmouseout="this.src='../Imagenes/bot_grabar.gif'" ValidationGroup="vgEdicion" runat="server" />
                        &nbsp;&nbsp;
                        <asp:ImageButton ID="btnCancelar" ToolTip="Cancelar" ImageUrl="~/Imagenes/bot_cancelar.gif" onmouseover="this.src='../Imagenes/bot_cancelar_f2.gif'" onmouseout="this.src='../Imagenes/bot_cancelar.gif'" runat="server" />
                    </td>
                </tr>
            </table>
        </div>
    </div>
</asp:Content>
