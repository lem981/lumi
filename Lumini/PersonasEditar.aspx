<%@ Page Language="C#" MasterPageFile="~/Contenedor.Master" AutoEventWireup="true"
    CodeBehind="PersonasEditar.aspx.cs" Inherits="Lumini.PersonasEditar" Title="Personas - Alta" %>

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
            <span id="spaTitulo" class="titAreas" runat="server">Personas - Alta</span>
        </div>
        <br />
        <!-- Panel Atributos -->
        <cc1:RoundedCornersExtender ID="RoundedCornersExtender2" TargetControlID="divAtributos" Radius="8" Corners="All" runat="server"></cc1:RoundedCornersExtender>
        <div id="divAtributos" class="roundedBox" align="center" runat="server">
        <table cellspacing="3" width="850px">
            <tr>
                <td style="width:100px;" align="right">
                    <asp:Label ID="lblNombre" CssClass="labelForm" Text="Nombre" runat="server"></asp:Label>
                </td>
                <td align="left">
                    <asp:TextBox ID="txtNombre" cssclass="textForm" width="150px" maxlength="20" runat="server"></asp:TextBox>
                    <%--<asp:RequiredFieldValidator id="rfvNombre" width="1px" ControlToValidate="txtNombre" ValidationGroup="vgEdicion" Runat="server">*</asp:RequiredFieldValidator>--%>
                </td>
                <td style="width:150px;" align="right">
                    <asp:Label ID="lblSegundoNombre" CssClass="labelForm" Text="Segundo nombre" runat="server"></asp:Label>
                </td>
                <td align="left">
                    <asp:TextBox ID="txtSegundoNombre" cssclass="textForm" width="150px" maxlength="20" runat="server"></asp:TextBox>
                    <%--<asp:RequiredFieldValidator id="rfvDescripcion" width="1px" ControlToValidate="txtDescripcion" ValidationGroup="vgEdicion" Runat="server">*</asp:RequiredFieldValidator>--%>
                </td>
                <td style="width:100px;" align="right">
                    <asp:Label ID="lblApellido" CssClass="labelForm" Text="Apellido" runat="server"></asp:Label>
                </td>
                <td align="left">
                    <asp:TextBox ID="txtApellido" cssclass="textForm" width="150px" maxlength="50" runat="server"></asp:TextBox>
                    <%--<asp:RequiredFieldValidator id="rfvDescripcion" width="1px" ControlToValidate="txtDescripcion" ValidationGroup="vgEdicion" Runat="server">*</asp:RequiredFieldValidator>--%>
                </td>
            </tr>
            <tr>
                <td style="width:100px;" align="right">
                    <asp:Label ID="lblFechaNacimiento" CssClass="labelForm" Text="Fecha Nac." runat="server"></asp:Label>
                </td>
                <td align="left">
                    <telerik:RadDatePicker ID="rdpFechaNacimiento" Width="160px" MinDate="1/1/1900" runat="server"></telerik:RadDatePicker>
                </td>                
                <td style="width:100px;" align="right">
                    <asp:Label ID="lblSexo" Text="Sexo" CssClass="labelForm" width="150px" runat="server"></asp:Label>
                </td>
                <td align="left">
                    <asp:DropDownList ID="ddlSexo" cssclass="textForm" Width="155px" AutoPostBack="true" runat="server"></asp:DropDownList>
                </td>
                <td style="width:100px;" align="right">
                    <asp:Label ID="lblPais" Text="Nacionalidad" CssClass="labelForm" runat="server"></asp:Label>
                </td>
                <td align="left">
                    <asp:DropDownList ID="ddlPais" cssclass="textForm" Width="155px" AutoPostBack="true" runat="server"></asp:DropDownList>
                </td>
            </tr>
            <tr>
                <td style="width:100px;" align="right">
                    <asp:Label ID="lblTipoDocumento" CssClass="labelForm" Text="Tipo Documento" runat="server"></asp:Label>
                </td>
                <td align="left">
                    <asp:DropDownList ID="ddlTipoDocumento" cssclass="textForm" Width="155px" runat="server"></asp:DropDownList>
                </td>
                <td style="width:150px;" align="right">
                    <asp:Label ID="lblDocumento" CssClass="labelForm" Text="Documento" runat="server"></asp:Label>
                </td>
                <td align="left">
                    <asp:TextBox ID="txtDocumento" cssclass="textForm" width="150px" maxlength="50" AutoPostBack="true" runat="server"></asp:TextBox>
                </td>
                <td style="width:100px;" align="right">
                    <asp:Label ID="lblCuil" CssClass="labelForm" Text="CUIL" runat="server"></asp:Label>
                </td>
                <td align="left">
                    <asp:TextBox ID="txtCuil" cssclass="textForm" width="150px" maxlength="13" runat="server"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td style="width:100px;" align="right">
                    <asp:Label ID="lblEsAcademico" CssClass="labelForm" Text="Es Academico" runat="server"></asp:Label>
                </td>
                <td align="left">
                    <asp:CheckBox ID="chkAcademico" CssClass="labelForm" Text="" AutoPostBack="true" runat="server" />
                </td>
                <td style="width:150px;" align="right">
                    <asp:Label ID="lblProcedencia" CssClass="labelForm" Text="Procedencia" runat="server"></asp:Label>
                </td>
                <td align="left">
                    <input id="txtProcedencia" width="500px" style="background-color: White;" runat="server" />
                </td>
                <td style="width:100px;" align="right">
                    <asp:Label ID="lblDear" CssClass="labelForm" Text="Dear" runat="server"></asp:Label>
                </td>
                <td align="left">
                    <asp:DropDownList ID="ddlDear" runat="server" Width="155px" CssClass="textForm"></asp:DropDownList>
                </td>
            </tr>
            <tr>
                <td style="width:100px;" align="right">
                    <asp:Label ID="lblUsuarioNT" CssClass="labelForm" Text="Usuario NT" runat="server"></asp:Label>
                </td>
                <td>
                    <asp:TextBox ID="txtUsuarioNT" cssclass="textForm" width="150px" maxlength="100" runat="server"></asp:TextBox>
                </td>
                <td align="right">
                    <asp:Label ID="lblEmail" CssClass="labelForm" Text="E-mail" runat="server"></asp:Label>
                </td>
                <td colspan="3" align="left">
                    <asp:TextBox ID="txtEmail" cssclass="textForm" width="150px" maxlength="100" runat="server"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td colspan="6">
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
