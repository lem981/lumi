<%@ Page Title="" Language="C#" MasterPageFile="~/Contenedor.Master" AutoEventWireup="true"
    CodeBehind="UsuariosIAEPublishing.aspx.cs" Inherits="Lumini.UsuariosIAEPublishing" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>
<%@ Register Src="Controles/MensajeProcesando.ascx" TagName="CuadroMensaje" TagPrefix="cc2" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <title>Usuarios IAE Publishing</title>
    <link href="App_Themes/Principal/default.css" rel="stylesheet" type="text/css" />
    <link href="App_Themes/Principal/jquery-ui-1.8.1.custom.css" rel="stylesheet" type="text/css" />

    <script src="../Scripts/Funciones.js" type="text/javascript"></script>

    <script type="text/javascript" src="Controles/AutoComplete/jquery142.js"></script>

    <script type="text/javascript" src="Controles/AutoComplete/jquery.ui.core.js"></script>

    <script type="text/javascript" src="Controles/AutoComplete/jquery.ui.widget.js"></script>

    <script type="text/javascript" src="Controles/AutoComplete/jquery.ui.position.js"></script>

    <script type="text/javascript" src="Controles/AutoComplete/jquery.ui.autocomplete.js"></script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="body" runat="server">
    <telerik:RadAjaxManager ID="ajax1" runat="server">
        <AjaxSettings>
            <telerik:AjaxSetting AjaxControlID="btnFiltrar">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdUsuarios" LoadingPanelID="ajaxLoading" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="grdUsuarios">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hieditarID" />
                    <telerik:AjaxUpdatedControl ControlID="hAdminPassId" />
                    <telerik:AjaxUpdatedControl ControlID="txtNombre" />
                    <telerik:AjaxUpdatedControl ControlID="txtApellido" />
                    <telerik:AjaxUpdatedControl ControlID="txtMail" />
                    <telerik:AjaxUpdatedControl ControlID="chkEditarExcentoDoNotCopy" />
                    <telerik:AjaxUpdatedControl ControlID="chkEditarPagoDiferido" />
                    <telerik:AjaxUpdatedControl ControlID="chkEditarAprobado" />
                    <telerik:AjaxUpdatedControl ControlID="hAdminPassId" />
                    <telerik:AjaxUpdatedControl ControlID="lblApNombre" />
                    <telerik:AjaxUpdatedControl ControlID="lblApApellido" />
                    <telerik:AjaxUpdatedControl ControlID="lblApmail" />
                    <telerik:AjaxUpdatedControl ControlID="chkApBloqueado" />
                    <telerik:AjaxUpdatedControl ControlID="chkEditarPagoDiferido" />
                    <telerik:AjaxUpdatedControl ControlID="chkApActivo" />
                    <telerik:AjaxUpdatedControl ControlID="cboEditarTipoUsuario" />                    
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <telerik:RadAjaxLoadingPanel ID="ajaxLoading" runat="server">
        <div id="progressBackgroundFilter">
        </div>
        <div class="processMessage">
            <asp:Image ID="Image14" runat="server" ImageUrl="~/Imagenes/Send.gif" />
            <br />
            <br />
            Cargando....
        </div>
    </telerik:RadAjaxLoadingPanel>
    <div class="contenido">
        <cc1:RoundedCornersExtender ID="RoundedCornersExtender1" runat="server" TargetControlID="divTitulo"
            Radius="8" Corners="All">
        </cc1:RoundedCornersExtender>
        <div class="roundedBox beige" id="divTitulo" runat="server">
            <span class="titAreas">Usuarios IAE Publishing</span>
        </div>
        <br />
        <cc1:RoundedCornersExtender ID="RoundedCornersExtender4" runat="server" TargetControlID="divFilter"
            Radius="8" Corners="All">
        </cc1:RoundedCornersExtender>
        <div class="roundedBox" id="divFilter" runat="server">
            <table align="center" width="900px">
                <tr>
                    <td class="labelForm">
                        Nombre
                    </td>
                    <td>
                        <input id="txtNombresTags" runat="server" class="textForm" style="width: 144px;" />
                    </td>
                    <td class="labelForm">
                        Apellido
                    </td>
                    <td>
                        <input id="txtApellidoTags" runat="server" class="textForm" style="width: 144px;" />
                    </td>
                    <td class="labelForm">
                        EMail
                    </td>
                    <td>
                        <input id="txtEmailTags" runat="server" class="textForm" style="width: 144px;" />
                    </td>
                    <td class="labelForm">
                        Tipo Usuario
                    </td>
                    <td>
                        <asp:DropDownList ID="cboTipoUsuario" runat="server" CssClass="textForm" Width="150px">
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td class="labelForm">
                        Bloqueado
                    </td>
                    <td>
                        <asp:DropDownList ID="cboBloqueado" runat="server" CssClass="textForm" Width="150px">
                            <asp:ListItem Value="2" Text="Todos" Selected="True"></asp:ListItem>
                            <asp:ListItem Value="1" Text="Bloqueado" Selected="False"></asp:ListItem>
                            <asp:ListItem Value="0" Text="Desbloqueado" Selected="False"></asp:ListItem>
                        </asp:DropDownList>
                    </td>
                    <td class="labelForm">
                        Activo
                    </td>
                    <td>
                        <asp:DropDownList ID="cboActivo" runat="server" CssClass="textForm" Width="150px">
                            <asp:ListItem Value="2" Text="Todos" Selected="True"></asp:ListItem>
                            <asp:ListItem Value="1" Text="Activo" Selected="False"></asp:ListItem>
                            <asp:ListItem Value="0" Text="Inactivo" Selected="False"></asp:ListItem>
                        </asp:DropDownList>
                    </td>
                    <td class="labelForm">
                        Aprobado
                    </td>
                    <td>
                        <asp:DropDownList ID="cboAprobado" runat="server" CssClass="textForm" Width="150px">
                            <asp:ListItem Value="2" Text="Todos" Selected="True"></asp:ListItem>
                            <asp:ListItem Value="1" Text="Aprobado" Selected="False"></asp:ListItem>
                            <asp:ListItem Value="0" Text="Pendiente Aprobación" Selected="False"></asp:ListItem>
                        </asp:DropDownList>
                    </td>
                    <td class="labelForm">
                        Pago Diferido
                    </td>
                    <td>
                        <asp:DropDownList ID="cboPagoDiferido" runat="server" CssClass="textForm" Width="150px">
                            <asp:ListItem Value="2" Text="Todos" Selected="True"></asp:ListItem>
                            <asp:ListItem Value="1" Text="Pago Diferido" Selected="False"></asp:ListItem>
                            <asp:ListItem Value="0" Text="pago no Diferido" Selected="False"></asp:ListItem>
                        </asp:DropDownList>
                    </td>
                    <td>
                        <asp:ImageButton ID="btnFiltrar" ToolTip="Buscar" runat="server" ImageUrl="~/Imagenes/buscar.png"
                            Width="15px" Height="15px" />
                    </td>
                </tr>
            </table>
        </div>
        <br />
        <cc1:RoundedCornersExtender ID="RoundedCornersExtender3" runat="server" TargetControlID="divDataFilter"
            Radius="8" Corners="All">
        </cc1:RoundedCornersExtender>
        <div class="roundedBox" id="divDataFilter" runat="server" style="height: 310px;">
            <table align="center">
                <tr>
                    <td>
                        <asp:GridView ID="grdUsuarios" runat="server" AutoGenerateColumns="false" AllowPaging="true"
                            PageSize="10" Width="900px" EmptyDataText="No se encontraron resultados para la busqueda ingresada">
                            <HeaderStyle CssClass="GridHeaderStyle" HorizontalAlign="Left" />
                            <RowStyle CssClass="GridRowStyle" />
                            <AlternatingRowStyle CssClass="GridAlternatingRowStyle" />
                            <PagerStyle CssClass="GridPaginado" />
                            <PagerSettings Mode="NumericFirstLast" LastPageText="Última" FirstPageText="Primera"
                                PageButtonCount="10" Position="Bottom" />
                            <Columns>
                                <asp:TemplateField>
                                    <HeaderTemplate>
                                        Login
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:HiddenField ID="hdId" runat="server" Value='<%# Eval("Usuario_id") %>' />
                                        <%# Eval("uLogin") %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField>
                                    <HeaderTemplate>
                                        Nombre - Seg. Nombre
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <%# Eval("Nombre") %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField>
                                    <HeaderTemplate>
                                        Apellido
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <%# Eval("Apellido") %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField>
                                    <HeaderTemplate>
                                        Bloqueado
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <%# Eval("isBloqueado") %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField>
                                    <HeaderTemplate>
                                        Activo
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <%# Eval("isActivo") %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField>
                                    <HeaderTemplate>
                                        Aprobado
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <%# Eval("isAprobado") %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField>
                                    <HeaderTemplate>
                                        Tipo Usuario
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <%# Eval("TipoUsuario") %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField>
                                    <HeaderTemplate>
                                        Pago Diferido
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <%# Eval("isPagoDiferido") %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField ItemStyle-HorizontalAlign="Center">
                                    <HeaderTemplate>
                                        Editar
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:ImageButton ID="btnEditar" CommandName="Select" runat="server" ToolTip="Editar usuario Externo"
                                            ImageUrl="~/Imagenes/icon_editar.gif" />
                                        <asp:ImageButton ID="btnAdminPassword" CommandName="Update" runat="server" ToolTip="Administrar password"
                                            ImageUrl="~/Imagenes/adm_password.png" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </td>
                </tr>
            </table>
        </div>
        <br />
    </div>
    <br />
    <cc1:ModalPopupExtender ID="mpEditarUsuarioP" runat="server" PopupControlID="pnlEditarUsuarioP"
        BackgroundCssClass="modalBackground" TargetControlID="hfalse" CancelControlID="btnEditar_Cancelar">
    </cc1:ModalPopupExtender>
    <asp:Panel ID="pnlEditarUsuarioP" runat="server" CssClass="messageBox">
        <asp:HiddenField ID="hieditarID" runat="server" />
        <table width="600px">
            <tr>
                <td>
                    <cc1:RoundedCornersExtender ID="RoundedCornersExtender2" runat="server" TargetControlID="divEditarUPTitulo"
                        Radius="8" Corners="All">
                    </cc1:RoundedCornersExtender>
                    <div class="roundedBox beige" id="divEditarUPTitulo" runat="server" style="text-align: left;">
                        <span class="titAreas">Edición Usuario Publishing</span>
                    </div>
                </td>
            </tr>
            <tr>
                <td>
                    <cc1:RoundedCornersExtender ID="RoundedCornersExtender5" runat="server" TargetControlID="divEditarUPContect"
                        Radius="8" Corners="All">
                    </cc1:RoundedCornersExtender>
                    <div class="roundedBox" id="divEditarUPContect" runat="server" style="text-align: left;">
                        <table align="center" cellspacing="10">
                            <tr>
                                <td style="width: 50px;" class="labelForm">
                                    Nombre:
                                </td>
                                <td align="left">
                                    <asp:TextBox ID="txtNombre" runat="server" Width="150px" CssClass="textForm"></asp:TextBox>
                                </td>
                                <td style="width: 50px;" class="labelForm">
                                    Apellido:
                                </td>
                                <td>
                                    <asp:TextBox ID="txtApellido" runat="server" Width="150px" CssClass="textForm"></asp:TextBox>
                                </td>
                                <td style="width: 50px;" class="labelForm">
                                    E-Mail:
                                </td>
                                <td style="width: 100px;">
                                    <asp:TextBox ID="txtMail" runat="server" Width="150px" CssClass="textForm"></asp:TextBox>
                                </td>
                                <td style="width: 80px;" class="labelForm">
                                    Tipo usuario
                                </td>
                                <td>
                                    <asp:DropDownList ID="cboEditarTipoUsuario" runat="server" CssClass="textForm">
                                    </asp:DropDownList>
                                </td>
                            </tr>
                            <tr>
                                <td style="width: 50px;" class="labelForm">
                                    Aprobado:
                                </td>
                                <td>
                                    <asp:CheckBox ID="chkEditarAprobado" runat="server" CssClass="textForm" />
                                </td>
                                <td style="width: 50px;" class="labelForm">
                                    Pago Diferido
                                </td>
                                <td>
                                    <asp:CheckBox ID="chkEditarPagoDiferido" runat="server" CssClass="textForm" />
                                </td>
                                <td style="width: 50px; display:none;" class="labelForm">
                                    ExcentoDoNotCopy
                                </td>
                                <td colspan="2">
                                    <asp:CheckBox ID="chkEditarExcentoDoNotCopy" runat="server" CssClass="textForm" Visible="false" />
                                </td>
                            </tr>
                        </table>
                    </div>
                </td>
            </tr>
            <tr>
                <td>
                    <cc1:RoundedCornersExtender ID="RoundedCornersExtender6" runat="server" TargetControlID="divEditarUPButton"
                        Radius="8" Corners="All">
                    </cc1:RoundedCornersExtender>
                    <div class="roundedBox" id="divEditarUPButton" runat="server" style="text-align: center;">
                        <table>
                            <tr>
                                <td>
                                    <asp:ImageButton ID="btnEditar_Grabar" runat="server" ImageUrl="~/Imagenes/bot_grabar.gif" />
                                </td>
                                <td>
                                    <img id="btnEditar_Cancelar" alt="Cerrar" src="Imagenes/bot_cancelar.gif" runat="server" />
                                </td>
                            </tr>
                        </table>
                    </div>
                </td>
            </tr>
        </table>
        <asp:HiddenField ID="hfalse" runat="server" />
    </asp:Panel>
    <cc1:ModalPopupExtender ID="mpAdminPassword" runat="server" PopupControlID="pnlAdminPassword"
        BackgroundCssClass="modalBackground" TargetControlID="hAPfalse" CancelControlID="btnAdminPassCancel">
    </cc1:ModalPopupExtender>
    <asp:Panel ID="pnlAdminPassword" runat="server" CssClass="messageBox">
        <asp:HiddenField ID="hAdminPassId" runat="server" />
        <table>
            <tr>
                <td>
                    <cc1:RoundedCornersExtender ID="RoundedCornersExtender7" runat="server" TargetControlID="divEditarAPTitulo"
                        Radius="8" Corners="All">
                    </cc1:RoundedCornersExtender>
                    <div class="roundedBox beige" id="divEditarAPTitulo" runat="server" style="text-align: left;">
                        <span class="titAreas">Administración de Password</span>
                    </div>
                </td>
            </tr>
            <tr>
                <td>
                    <cc1:RoundedCornersExtender ID="RoundedCornersExtender8" runat="server" TargetControlID="divEditarAPContect"
                        Radius="8" Corners="All">
                    </cc1:RoundedCornersExtender>
                    <div class="roundedBox" id="divEditarAPContect" runat="server" style="text-align: left;">
                        <table align="center" cellspacing="10">
                            <tr>
                                <td class="labelForm">
                                    Nombre:
                                </td>
                                <td align="left">
                                    <asp:Label ID="lblApNombre" runat="server"></asp:Label>
                                </td>
                                <td class="labelForm">
                                    Apellido:
                                </td>
                                <td>
                                    <asp:Label ID="lblApApellido" runat="server"></asp:Label>
                                </td>
                                <td class="labelForm">
                                    E-Mail:
                                </td>
                                <td>
                                    <asp:Label ID="lblApmail" runat="server"></asp:Label>
                                </td>
                                <td>
                                </td>
                            </tr>
                            <tr>
                                <td class="labelForm">
                                    Password
                                </td>
                                <td>
                                    <asp:TextBox ID="txtApPasword" runat="server" TextMode="Password"></asp:TextBox>
                                </td>
                                <td class="labelForm">
                                    Confirmar Password
                                </td>
                                <td>
                                    <asp:TextBox ID="txtApConfirmarPassword" runat="server" TextMode="Password"></asp:TextBox>
                                </td>
                                <td>
                                    <asp:CompareValidator ID="CompareValidator1" runat="server" ControlToCompare="txtApPasword"
                                        ControlToValidate="txtApConfirmarPassword" ErrorMessage="CompareValidator">
                                        <table>
                                            <tr>
                                                <td>
                                                    <img id="imgErrPass" runat="server" src="~/Imagenes/warning2.png" width="19" height="19"
                                                        alt="El password no coincide" />
                                                </td>
                                            </tr>
                                        </table>
                                    </asp:CompareValidator>
                                </td>
                                <td class="labelForm">
                                    Bloqueado
                                </td>
                                <td>
                                    <asp:CheckBox ID="chkApBloqueado" runat="server" CssClass="textForm" />
                                </td>
                                <td class="labelForm">
                                    Activo
                                </td>
                                <td>
                                    <asp:CheckBox ID="chkApActivo" runat="server" CssClass="textForm" />
                                </td>
                            </tr>
                        </table>
                    </div>
                </td>
            </tr>
            <tr>
                <td>
                    <cc1:RoundedCornersExtender ID="RoundedCornersExtender9" runat="server" TargetControlID="divEditarAPButton"
                        Radius="8" Corners="All">
                    </cc1:RoundedCornersExtender>
                    <div class="roundedBox" id="divEditarAPButton" runat="server" style="text-align: center;">
                        <table>
                            <tr>
                                <td>
                                    <asp:ImageButton ID="btnAdminPass_Grabar" runat="server" ImageUrl="~/Imagenes/bot_grabar.gif" />
                                </td>
                                <td>
                                    <img id="btnAdminPassCancel" runat="server" src="~/Imagenes/bot_cancelar.gif" />
                                </td>
                            </tr>
                        </table>
                    </div>
                </td>
            </tr>
        </table>
        <asp:HiddenField ID="hAPfalse" runat="server" />
    </asp:Panel>
</asp:Content>

