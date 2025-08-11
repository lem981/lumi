<%@ Page Language="C#" MasterPageFile="~/Contenedor.Master" AutoEventWireup="true"
    CodeBehind="TiposMaterialEditar.aspx.cs" Inherits="Lumini.TiposMaterialEditar" Title="Tipos de Material - Editar" %>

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
            <span id="spaTitulo" class="titAreas" runat="server">Tipo de Material - Editar</span>
        </div>
        <br />
        <!-- Panel Atributos -->
        <cc1:RoundedCornersExtender ID="RoundedCornersExtender2" TargetControlID="divAtributos" Radius="8" Corners="All" runat="server"></cc1:RoundedCornersExtender>
        <div id="divAtributos" class="roundedBox" align="left" runat="server">
        <table>
            <tr>
                <td>
                    <asp:Label ID="lblDescripcion" CssClass="labelForm" Text="Descripción" runat="server"></asp:Label>
                </td>
                <td>
                    <asp:TextBox ID="txtDescripcion" cssclass="textForm" width="150px" Enabled="false" maxlength="100" runat="server"></asp:TextBox>
                </td>
                <td width="20px"></td>
                <td>
                    <asp:Label ID="lblDescripcionCorta" CssClass="labelForm" Text="Descripción Corta" runat="server"></asp:Label>
                </td>
                <td>
                    <asp:TextBox ID="txtDescripcionCorta" cssclass="textForm" width="150px" maxlength="50" runat="server"></asp:TextBox>
                </td>
                <td width="20px"></td>
                <td>
                    <asp:Label ID="lblDescripcionIngles" CssClass="labelForm" Text="Descripción Inglés" runat="server"></asp:Label>
                </td>
                <td>
                    <asp:TextBox ID="txtDescripcionIngles" cssclass="textForm" width="150px" maxlength="100" runat="server"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="lblCedeDerechos" CssClass="labelForm" Text="Cede derechos" runat="server"></asp:Label>
                </td>
                <td>
                    <asp:DropDownList ID="ddlCedeDerechos" cssclass="textForm" Width="150px" runat="server"></asp:DropDownList>
                </td>
                <td width="20px"></td>
                <td>
                    <asp:Label ID="lblPiePagina" Text="Pie de página" CssClass="labelForm" runat="server"></asp:Label>
                </td>
                <td>
                    <asp:DropDownList ID="ddlPiePagina" cssclass="textForm" Width="150px" runat="server"></asp:DropDownList>
                </td>
                <td width="20px"></td>
                <td>
                    <asp:Label ID="lblISBN" Text="ISBN" CssClass="labelForm" runat="server"></asp:Label>
                </td>
                <td>
                    <asp:DropDownList ID="ddlISBN" cssclass="textForm" Width="150px" runat="server"></asp:DropDownList>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="lblMaterialProvisorio" CssClass="labelForm" Text="Material provisorio" runat="server"></asp:Label>
                </td>
                <td>
                    <asp:DropDownList ID="ddlMaterialProvisorio" cssclass="textForm" Width="150px" runat="server"></asp:DropDownList>
                </td>
                <td width="20px"></td>
                <td>
                    <asp:Label ID="lblDocumentoObligatorio" Text="Documento obligatorio" CssClass="labelForm" runat="server"></asp:Label>
                </td>
                <td>
                    <asp:DropDownList ID="ddlDocumentoObligatorio" cssclass="textForm" Width="150px" runat="server"></asp:DropDownList>
                </td>
                <td width="20px"></td>
                <td>
                    <asp:Label ID="Label1" Text="Excluye Novedad" CssClass="labelForm" runat="server"></asp:Label>
                </td>
                <td>
                    <asp:CheckBox ID="chkExcluirNovedad" runat="server" />
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="lblPublishing" CssClass="labelForm" Text="IAE Publishing" runat="server"></asp:Label>
                </td>
                <td>
                    <asp:DropDownList ID="ddlPublishing" cssclass="textForm" Width="150px" runat="server"></asp:DropDownList>
                </td>
                <td width="20px"></td>
                <td>
                    <asp:Label ID="lblSIPLAC" Text="SIPLAC" CssClass="labelForm" runat="server"></asp:Label>
                </td>
                <td>
                    <asp:DropDownList ID="ddlSIPLAC" cssclass="textForm" Width="150px" runat="server"></asp:DropDownList>
                </td>
                <td width="20px"></td>
                <td>
                    <asp:Label ID="lblLumini" Text="Lumini" CssClass="labelForm" runat="server"></asp:Label>
                </td>
                <td>
                    <asp:DropDownList ID="ddlLumini" cssclass="textForm" Width="150px" runat="server"></asp:DropDownList>
                </td>
            </tr>
            <%--<tr height="10"><td>&nbsp;</td></tr>
            <tr>
                <td colspan="2">
                    <asp:ValidationSummary ID="ValidationSummary" HeaderText="Campos inválidos" ShowMessageBox="false" ShowSummary="true" ValidationGroup="vgEdicion" runat="server" />
                </td>
            </tr>--%>
        </table>
        </div>
        <br />
        <!-- Panel Botones -->
        <cc1:RoundedCornersExtender ID="RoundedCornersExtender3" TargetControlID="divBotonera" Radius="8" Corners="All" runat="server"></cc1:RoundedCornersExtender>
        <div id="divBotonera" class="roundedBox beige" runat="server">
            <table width="100%" border="0" cellpadding="0" cellspacing="0">
                <tr>
                    <td style="text-align:center;">
                        <asp:ImageButton ID="imbGrabar" ToolTip="Grabar" ImageUrl="~/Imagenes/bot_grabar.gif" onmouseover="this.src='../Imagenes/bot_grabar_f2.gif'" onmouseout="this.src='../Imagenes/bot_grabar.gif'" ValidationGroup="vgEdicion" runat="server" />
                        &nbsp;&nbsp;
                        <asp:ImageButton ID="btnCancelar" ToolTip="Cancelar" ImageUrl="~/Imagenes/bot_cancelar.gif" onmouseover="this.src='../Imagenes/bot_cancelar_f2.gif'" onmouseout="this.src='../Imagenes/bot_cancelar.gif'" runat="server" />
                    </td>
                </tr>
            </table>
        </div>
    </div>
</asp:Content>
