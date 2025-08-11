<%@ Page Language="C#" MasterPageFile="~/Contenedor.Master" AutoEventWireup="true"
    CodeBehind="UsuariosEditar.aspx.cs" Inherits="Lumini.UsuariosEditar" Title="Usuarios - Alta" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>

<%--Head Content--%>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="App_Themes/Principal/default.css" rel="stylesheet" type="text/css" />
    <link href="App_Themes/Principal/jquery-ui-1.8.1.custom.css" rel="stylesheet" type="text/css" />
    <script src="../Scripts/Funciones.js" type="text/javascript"></script>
    <script type="text/javascript" src="Controles/AutoComplete/jquery142.js"></script>
    <script type="text/javascript" src="Controles/AutoComplete/jquery.ui.core.js"></script>
    <script type="text/javascript" src="Controles/AutoComplete/jquery.ui.widget.js"></script>
    <script type="text/javascript" src="Controles/AutoComplete/jquery.ui.position.js"></script>
    <script type="text/javascript" src="Controles/AutoComplete/jquery.ui.autocomplete.js"></script>
</asp:Content>

<%--Body Content--%>
<asp:Content ID="Content2" ContentPlaceHolderID="body" runat="server">

    <telerik:RadAjaxManager ID="ram1" runat="server">
        <AjaxSettings>
            <telerik:AjaxSetting AjaxControlID="chkAcademico">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtOrigen" />
                    <telerik:AjaxUpdatedControl ControlID="txtProcedencia" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="ddlSexo">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="ddlPais" />
                    <telerik:AjaxUpdatedControl ControlID="txtDocumento" />
                    <telerik:AjaxUpdatedControl ControlID="txtCuil" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="ddlPais">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="ddlSexo" />
                    <telerik:AjaxUpdatedControl ControlID="txtDocumento" />
                    <telerik:AjaxUpdatedControl ControlID="txtCuil" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtDocumento">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="ddlSexo" />
                    <telerik:AjaxUpdatedControl ControlID="ddlPais" />
                    <telerik:AjaxUpdatedControl ControlID="txtCuil" />
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManager>

    <div class="contenido">
        <!-- Panel Titulo -->
        <cc1:RoundedCornersExtender ID="RoundedCornersExtender1" TargetControlID="divTitulo" Radius="8" Corners="All" runat="server"></cc1:RoundedCornersExtender>
        <div id="divTitulo" class="roundedBox beige" runat="server">
            <span id="spaTitulo" class="titAreas" runat="server">Usuarios - Alta</span>
        </div>
        <br />
        <!-- Panel Atributos -->
        <cc1:RoundedCornersExtender ID="RoundedCornersExtender2" TargetControlID="divAtributos" Radius="8" Corners="All" runat="server"></cc1:RoundedCornersExtender>
        <div id="divAtributos" class="roundedBox" align="left" runat="server">
        <table>
            <tr>
                <td>
                    <asp:Label ID="lblNombre" CssClass="labelForm" Text="Nombre" runat="server"></asp:Label>
                </td>
                <td>
                    <asp:TextBox ID="txtNombre" cssclass="textForm" width="150px" maxlength="20" runat="server"></asp:TextBox>
                    <%--<asp:RequiredFieldValidator id="rfvNombre" width="1px" ControlToValidate="txtNombre" ValidationGroup="vgEdicion" Runat="server">*</asp:RequiredFieldValidator>--%>
                </td>
                <%--<td width="20px"></td>
                <td>
                    <asp:Label ID="lblSegundoNombre" CssClass="labelForm" Text="Segundo nombre" runat="server"></asp:Label>
                </td>
                <td>
                    <asp:TextBox ID="txtSegundoNombre" cssclass="textForm" width="150px" maxlength="20" runat="server"></asp:TextBox>
                </td>--%>
                <td width="20px"></td>
                <td>
                    <asp:Label ID="lblApellido" CssClass="labelForm" Text="Apellido" runat="server"></asp:Label>
                </td>
                <td>
                    <asp:TextBox ID="txtApellido" cssclass="textForm" width="150px" maxlength="50" runat="server"></asp:TextBox>
                    <%--<asp:RequiredFieldValidator id="rfvDescripcion" width="1px" ControlToValidate="txtDescripcion" ValidationGroup="vgEdicion" Runat="server">*</asp:RequiredFieldValidator>--%>
                </td>
            </tr>
            <%--<tr>
                <td>
                    <asp:Label ID="lblTipoIdentificacion" CssClass="labelForm" Text="Tipo Identificación" runat="server"></asp:Label>
                </td>
                <td>
                    <asp:DropDownList ID="ddlTipoIdentificacion" Width="150px" runat="server"></asp:DropDownList>
                    <asp:CustomValidator ID="cvRegion" Width="1px" ClientValidationFunction="ValidarRegion" ValidationGroup="vgEdicion" runat="server">*</asp:CustomValidator>
                </td>
            </tr>--%>
            <%--<tr>
                <td>
                    <asp:Label ID="lblFechaNacimiento" CssClass="labelForm" Text="Fecha Nac." runat="server"></asp:Label>
                </td>
                <td>
                    <telerik:RadDatePicker ID="rdpFechaNacimiento" Width="150px" MinDate="1/1/1900" runat="server"></telerik:RadDatePicker>
                </td>
                <td width="20px"></td>
                <td>
                    <asp:Label ID="lblSexo" Text="Sexo" CssClass="labelForm" runat="server"></asp:Label>
                </td>
                <td>
                    <asp:DropDownList ID="ddlSexo" cssclass="textForm" Width="200px" AutoPostBack="true" runat="server"></asp:DropDownList>
                </td>
                <td width="20px"></td>
                <td>
                    <asp:Label ID="lblPais" Text="Nacionalidad" CssClass="labelForm" runat="server"></asp:Label>
                </td>
                <td>
                    <asp:DropDownList ID="ddlPais" cssclass="textForm" Width="200px" AutoPostBack="true" runat="server"></asp:DropDownList>
                </td>
            </tr>--%>
            <%--<tr>
                <td>
                    <asp:Label ID="lblTipoDocumento" CssClass="labelForm" Text="Tipo Documento" runat="server"></asp:Label>
                </td>
                <td>
                    <asp:DropDownList ID="ddlTipoDocumento" cssclass="textForm" Width="150px" runat="server"></asp:DropDownList>
                </td>
                <td width="20px"></td>
                <td>
                    <asp:Label ID="lblDocumento" CssClass="labelForm" Text="Documento" runat="server"></asp:Label>
                </td>
                <td>
                    <asp:TextBox ID="txtDocumento" cssclass="textForm" width="150px" maxlength="50" AutoPostBack="true" runat="server"></asp:TextBox>
                </td>
                <td width="20px"></td>
                <td>
                    <asp:Label ID="lblCuil" CssClass="labelForm" Text="CUIL" runat="server"></asp:Label>
                </td>
                <td>
                    <asp:TextBox ID="txtCuil" cssclass="textForm" width="150px" maxlength="13" runat="server"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td></td>
                <td>
                    <asp:CheckBox ID="chkAcademico" CssClass="labelForm" Text="Es Académico" AutoPostBack="true" runat="server" />
                </td>
                <td width="20px"></td>
                <td>
                    <asp:Label ID="lblProcedencia" CssClass="labelForm" Text="Procedencia" runat="server"></asp:Label>
                </td>
                <td>
                    <input id="txtProcedencia" width="500px" style="background-color: White;" runat="server" />
                </td>
            </tr>--%>
            <tr>
                <td>
                    <asp:Label ID="lblUsuario" CssClass="labelForm" Text="Usuario" runat="server"></asp:Label>
                </td>
                <td>
                    <asp:TextBox ID="txtUsuario" cssclass="textForm" width="150px" maxlength="100" runat="server"></asp:TextBox>
                </td>
                <td width="20px"></td>
                <td>
                    <asp:Label ID="lblPassword" CssClass="labelForm" Text="Password" runat="server"></asp:Label>
                </td>
                <td>
                    <asp:TextBox ID="txtPassword" cssclass="textForm" width="150px" maxlength="100" runat="server"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="lblPrograma" CssClass="labelForm" Text="Programa" runat="server"></asp:Label>
                </td>
                <td>
                    <asp:TextBox ID="txtPrograma" cssclass="textForm" width="150px" maxlength="100" runat="server"></asp:TextBox>
                </td>
                <td width="20px"></td>
                <td>
                    <asp:Label ID="lblAnio" CssClass="labelForm" Text="Año" runat="server"></asp:Label>
                </td>
                <td>
                    <asp:TextBox ID="txtAnio" cssclass="textForm" width="150px" maxlength="100" runat="server"></asp:TextBox>
                </td>
                <td width="20px"></td>
                <td>
                    <asp:Label ID="lblEmail" CssClass="labelForm" Text="E-mail" runat="server"></asp:Label>
                </td>
                <td>
                    <asp:TextBox ID="txtEmail" cssclass="textForm" width="150px" maxlength="100" runat="server"></asp:TextBox>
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
                        <asp:ImageButton ID="imbGrabar" ToolTip="Grabar" ImageUrl="~/Imagenes/bot_grabar.gif" onmouseover="this.src='../Imagenes/bot_grabar_f2.gif'" onmouseout="this.src='../Imagenes/bot_grabar.gif'" ValidationGroup="vgEdicion" runat="server" />
                        &nbsp;&nbsp;
                        <asp:ImageButton ID="btnCancelar" ToolTip="Cancelar" Visible="false" ImageUrl="~/Imagenes/bot_cancelar.gif" onmouseover="this.src='../Imagenes/bot_cancelar_f2.gif'" onmouseout="this.src='../Imagenes/bot_cancelar.gif'" runat="server" />
                    </td>
                </tr>
            </table>
        </div>
    </div>
</asp:Content>
