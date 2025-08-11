<%@ Page Language="C#" MasterPageFile="~/Contenedor.Master" AutoEventWireup="true"
    EnableEventValidation="false" CodeBehind="HistorialEnvioMaterialAcademico.aspx.cs"
    Inherits="Lumini.HistorialEnvioMaterialAcademico" Title="Envíos" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>
<%@ Register Src="Controles/MensajeProcesando.ascx" TagName="CuadroMensaje" TagPrefix="cc2" %>
<%@ Register Src="Controles/CuadroMensaje.ascx" TagName="CuadroMensaje" TagPrefix="uc2" %>
<%--Head Content--%>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="App_Themes/Principal/default.css" rel="stylesheet" type="text/css" />

    <script src="../Scripts/Funciones.js" type="text/javascript"></script>

    <script type="text/javascript">

    
    </script>

</asp:Content>
<%--Body Content--%>
<asp:Content ID="Content2" ContentPlaceHolderID="body" runat="server">
    <div class="contenido">
        <!-- Panel Titulo -->
        <cc1:RoundedCornersExtender ID="RoundedCornersExtender1" TargetControlID="divTitulo"
            Radius="8" Corners="All" runat="server">
        </cc1:RoundedCornersExtender>
        <div id="divTitulo" class="roundedBox beige" runat="server">
            <span id="spaTitulo" class="titAreas">Envíos</span> <a name="titulo"></a>
        </div>
        <br />
        <cc2:CuadroMensaje ID="cm1" runat="server" UpdatePanelAsociado="up1" />
        <asp:UpdatePanel ID="up1" runat="server">
            <ContentTemplate>
                <!-- Panel Filtro -->
                <cc1:RoundedCornersExtender ID="RoundedCornersExtender3" TargetControlID="divFiltro"
                    Radius="8" Corners="All" runat="server">
                </cc1:RoundedCornersExtender>
                <div id="divFiltro" class="roundedBox" align="left" runat="server">
                    <table align="center">
                        <tr>
                            <td class="labelForm">
                                Usuario
                            </td>
                            <td>
                                <asp:TextBox ID="txtUsuario" Width="100px" CssClass="textForm" runat="server"></asp:TextBox>
                            </td>
                            <td class="labelForm">
                                Fecha de envío
                            </td>
                            <td>
                                <telerik:RadDatePicker ID="dteFechaEnvio" Width="100px" MinDate="1/1/1900" runat="server">
                                </telerik:RadDatePicker>
                            </td>
                            <td class="labelForm">
                                Documento
                            </td>
                            <td>
                                <asp:TextBox ID="txtTitulo" Width="100px" CssClass="textForm" runat="server"></asp:TextBox>
                            </td>
                            <td width="10px">
                            </td>
                            <td style="text-align: right;">
                                <asp:ImageButton ID="btnFiltrar" ToolTip="Filtrar" ImageUrl="../Imagenes/bot_filtrar.gif"
                                    onmouseover="this.src='../Imagenes/bot_filtrar_f2.gif'" onmouseout="this.src='../Imagenes/bot_filtrar.gif'"
                                    runat="server" />
                            </td>
                            <td style="text-align: right;">
                                <asp:ImageButton ID="btnLimpiar" runat="server" ImageUrl="~/Imagenes/bot_limpiar.jpg" />
                            </td>
                        </tr>
                    </table>
                </div>
                <br />
                <!-- Panel Atributos -->
                <cc1:RoundedCornersExtender ID="RoundedCornersExtender2" TargetControlID="divAtributos"
                    Radius="8" Corners="All" runat="server">
                </cc1:RoundedCornersExtender>
                <div id="divAtributos" class="roundedBox" align="left" runat="server">
                    <%--ENVIOS--%>
                    <cc2:CuadroMensaje ID="loadingEnvios" runat="server" UpdatePanelAsociado="upEnvios" />
                    <asp:UpdatePanel ID="upEnvios" runat="server">
                        <ContentTemplate>
                            <br />
                            <table align="center" border="0" cellpadding="0" cellspacing="0">
                                <tr>
                                    <td>
                                        <asp:GridView ID="grdEnvios" AutoGenerateColumns="false" AllowPaging="true" PageSize="8"
                                            CssClass="tablaMarco" runat="server" Width="900px" OnRowUpdating="grdEnvios_RowUpdating">
                                            <HeaderStyle CssClass="GridHeaderStyle" />
                                            <RowStyle CssClass="GridRowStyle" Height="10px" />
                                            <PagerStyle CssClass="GridPaginado" />
                                            <PagerSettings Mode="NumericFirstLast" LastPageText="Última" FirstPageText="Primera"
                                                PageButtonCount="10" />
                                            <EmptyDataTemplate>
                                                <asp:Label ID="lblDelegadosVacia" Text="(no hay registros)" CssClass="labelForm"
                                                    runat="server"></asp:Label>
                                            </EmptyDataTemplate>
                                            <Columns>
                                                <asp:TemplateField HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                    <HeaderTemplate>
                                                        Fecha de envio
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <%# Eval("FechaEnvio") %>
                                                    </ItemTemplate>
                                                    <EditItemTemplate>
                                                        <asp:HiddenField ID="grdId" runat="server" Value='<%# Eval("id") %>' />
                                                        <%# Eval("FechaEnvio") %>
                                                    </EditItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField>
                                                    <HeaderTemplate>
                                                        Usuario
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <%# Eval("Usuario") %>
                                                    </ItemTemplate>
                                                    <EditItemTemplate>
                                                        <%# Eval("Usuario") %>
                                                    </EditItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField>
                                                    <HeaderTemplate>
                                                        E-mail
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <%# Eval("Mail") %>
                                                    </ItemTemplate>
                                                    <EditItemTemplate>
                                                        <%# Eval("Mail") %>
                                                    </EditItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField>
                                                    <HeaderTemplate>
                                                        Título
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <%# Eval("Titulo") %>
                                                    </ItemTemplate>
                                                    <EditItemTemplate>
                                                        <%# Eval("Titulo") %>
                                                    </EditItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="20px">
                                                    <HeaderTemplate>
                                                        P/ Lec.
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <input id="chkPLectura" runat="server" type="checkbox" checked='<%# (bool) Eval("PermiteLectura") %>'
                                                            style="background-color: White;" disabled="disabled" />
                                                    </ItemTemplate>
                                                    <EditItemTemplate>
                                                        <input id="chkELectura" runat="server" type="checkbox" checked='<%# (bool) Eval("PermiteLectura") %>'
                                                            style="background-color: White;" disabled="disabled" />
                                                    </EditItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="20px">
                                                    <HeaderTemplate>
                                                        P/ Imp.
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <input type="checkbox" id="chkPImpresion" runat="server" checked='<%# (bool) Eval("PermiteImpresion") %>'
                                                            style="background-color: White" disabled="disabled" />
                                                    </ItemTemplate>
                                                    <EditItemTemplate>
                                                        <input id="chkEImpresion" type="checkbox" runat="server" checked='<%# (bool) Eval("PermiteImpresion") %>'
                                                            style="background-color: White" disabled="disabled" />
                                                    </EditItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center" HeaderStyle-Width="20px">
                                                    <HeaderTemplate>
                                                        Copias Restantes
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <%# Eval("CopiasDisponibles") %>
                                                    </ItemTemplate>
                                                    <EditItemTemplate>
                                                        <%# Eval("CopiasDisponibles") %>
                                                    </EditItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="20px">
                                                    <HeaderTemplate>
                                                        Fecha Expiración
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <%# Eval("FechaVto") %>
                                                    </ItemTemplate>
                                                    <EditItemTemplate>
                                                        <%# Eval("FechaVto") %>
                                                    </EditItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                    <HeaderTemplate>
                                                        Estado
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <img alt='<%# ((bool)Eval("Enviado"))?"Enviado":"No Enviado" %>' src='<%# ((bool)Eval("Enviado"))?"Imagenes/mail_send.png":"Imagenes/mail_pending-2.png" %>' />
                                                    </ItemTemplate>
                                                    <EditItemTemplate>
                                                        <img alt='<%# (!(bool)Eval("Enviado"))?"Enviado":"No Enviado" %>' src='<%# (!(bool)Eval("Enviado"))?"Imagenes/mail_send.png":"Imagenes/mail_pending-2.png" %>' />
                                                    </EditItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField ItemStyle-Width="50px" ItemStyle-HorizontalAlign="Center">
                                                    <HeaderTemplate>
                                                        Reenviar
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:ImageButton ID="btnEditar" runat="server" ImageUrl="~/Imagenes/mail_reenviar.png"
                                                            CommandName="edit" Visible='<%# (bool)Eval("Enviado")%>' />
                                                    </ItemTemplate>
                                                    <EditItemTemplate>
                                                        <asp:ImageButton ID="btnUpdatePeriodo" runat="server" CommandName="Update" ImageUrl="~/Imagenes/confirmar_2020.jpg"
                                                            ToolTip="Confirmar envio" />
                                                        <asp:ImageButton ID="btnCancelarPeriodo" runat="server" CommandName="Cancel" ImageUrl="~/Imagenes/volver_2020.jpg"
                                                            ToolTip="Cancelar envio" />
                                                    </EditItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </td>
                                </tr>
                            </table>
                        </ContentTemplate>
                        <Triggers>
                            <%--<asp:AsyncPostBackTrigger ControlID="upEnvios" />--%>
                        </Triggers>
                    </asp:UpdatePanel>
                </div>
                <br />
                <cc1:RoundedCornersExtender ID="RoundedCornersExtender4" TargetControlID="divButton"
                    Radius="8" Corners="All" runat="server">
                </cc1:RoundedCornersExtender>
                <div id="divButton" runat="server" class="roundedBox" align="center">
                    <table border="0" cellpadding="10" cellspacing="5" align="center">
                        <tr>
                            <td>
                                <asp:ImageButton ID="btnGrabar" runat="server" ImageUrl="~/Imagenes/bot_grabar.gif" />
                            </td>
                        </tr>
                    </table>
                </div>
                <br />
            </ContentTemplate>
            <Triggers>
                <asp:AsyncPostBackTrigger ControlID="btnFiltrar" />
                <asp:AsyncPostBackTrigger ControlID="btnLimpiar" />
                <asp:AsyncPostBackTrigger ControlID="grdEnvios" />
                <asp:AsyncPostBackTrigger ControlID="btnGrabar" />
            </Triggers>
        </asp:UpdatePanel>
    </div>
</asp:Content>
