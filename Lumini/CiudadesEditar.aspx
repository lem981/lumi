<%@ Page Language="C#" MasterPageFile="~/Contenedor.Master" AutoEventWireup="true"
    CodeBehind="CiudadesEditar.aspx.cs" Inherits="Lumini.CiudadesEditar" Title="Ciudades - Edición" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>

<%--Head Content--%>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="App_Themes/Principal/default.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript">
    
    function ValidarPais(source, arg) {
        ddlPais = document.getElementById('<%= ddlPais.ClientID %>');
        valorSeleccione = '<%= ConfigurationSettings.AppSettings["VALOR_COMBOS_SIN_SELECCION"]%>';
        if (ddlPais.value != valorSeleccione) {
            arg.IsValid = true;
        }
        else {
            arg.IsValid = false;
        }
    }



    </script>
</asp:Content>

<%--Body Content--%>
<asp:Content ID="Content2" ContentPlaceHolderID="body" runat="server">
    <div class="contenido">
        <!-- Panel Titulo -->
        <cc1:RoundedCornersExtender ID="RoundedCornersExtender1" TargetControlID="divTitulo" Radius="8" Corners="All" runat="server"></cc1:RoundedCornersExtender>
        <div id="divTitulo" class="roundedBox beige" runat="server">
            <span id="spaTitulo" class="titAreas" runat="server">Ciudades - Edición</span>
        </div>
        <br />
        <!-- Panel Atributos -->
        <cc1:RoundedCornersExtender ID="RoundedCornersExtender2" TargetControlID="divAtributos" Radius="8" Corners="All" runat="server"></cc1:RoundedCornersExtender>
        <div id="divAtributos" class="roundedBox" align="left" runat="server">
        <table>
            <tr>
                <td>
                    <asp:Label ID="lblDescripcion" Text="Descripción" runat="server"></asp:Label>
                </td>
                <td>
                    <asp:TextBox ID="txtDescripcion" width="400px" cssclass="textForm" maxlength="50" runat="server"></asp:TextBox>
                    <asp:RequiredFieldValidator id="rfvDescripcion" width="1px" ControlToValidate="txtDescripcion" ValidationGroup="vgEdicion" Runat="server">*</asp:RequiredFieldValidator>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="lblPais" Text="País" runat="server"></asp:Label>
                </td>
                <td>
                    <asp:DropDownList ID="ddlPais" Width="200px" cssclass="textForm" runat="server"></asp:DropDownList>
                    <asp:CustomValidator ID="cvPais" Width="1px" ClientValidationFunction="ValidarPais" ValidationGroup="vgEdicion" runat="server">*</asp:CustomValidator>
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
