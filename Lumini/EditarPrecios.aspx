<%@ Page EnableEventValidation="false" Title="" Language="C#" MasterPageFile="~/Contenedor.Master"
    AutoEventWireup="true" CodeBehind="EditarPrecios.aspx.cs" Inherits="Lumini.EditarPrecios" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>
<%@ Register Src="Controles/MensajeProcesando.ascx" TagName="CuadroMensaje" TagPrefix="cc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <title>Edición Lista de Precios</title>
    <link href="App_Themes/Principal/default.css" rel="stylesheet" type="text/css" />
    <link href="App_Themes/Principal/jquery-ui-1.8.1.custom.css" rel="stylesheet" type="text/css" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="body" runat="server">
    <cc2:CuadroMensaje ID="Loadind1" runat="server" UpdatePanelAsociado="up1" />
    <asp:UpdatePanel ID="up1" runat="server">
        <ContentTemplate>
            <div class="contenido">
                <cc1:RoundedCornersExtender ID="RoundedCornersExtender1" runat="server" TargetControlID="divTitulo"
                    Radius="8" Corners="All">
                </cc1:RoundedCornersExtender>
                <div class="roundedBox beige" id="divTitulo" runat="server">
                    <span class="titAreas">Edición Lista de Precios</span>
                </div>
                <br />
                <cc1:RoundedCornersExtender ID="RoundedCornersExtender3" runat="server" TargetControlID="divContenido"
                    Radius="8" Corners="All">
                </cc1:RoundedCornersExtender>
                <div class="roundedBox" id="divContenido" runat="server" style="text-align: center;">
                    <table width="900px">
                        <tr>
                            <td align="left">
                                <table>
                                    <tr>
                                        <td class="labelForm" style="width: 79px;">
                                            Tipo Material
                                        </td>
                                        <td>
                                            <asp:DropDownList ID="cboTipoMaterial" runat="server" Width="200px" CssClass="textForm">
                                            </asp:DropDownList>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <table width="900px">
                                    <tr>
                                        <td class="labelForm" style="vertical-align: top; text-align: left;">
                                            Tipos Usuario
                                        </td>
                                        <td style="vertical-align: top;">
                                            <asp:GridView ID="grdTipoUsuario" runat="server" AutoGenerateColumns="false" AllowPaging="true"
                                                PageSize="10" CssClass="tablaMarco" Width="800px" OnRowUpdating="grdTipoUsuario_RowUpdating">
                                                <HeaderStyle CssClass="GridHeaderStyle" HorizontalAlign="Left" />
                                                <RowStyle CssClass="GridRowStyle" />
                                                <AlternatingRowStyle CssClass="GridAlternatingRowStyle" />
                                                <PagerSettings Mode="NumericFirstLast" LastPageText="Última" FirstPageText="Primera"
                                                    Position="TopAndBottom" />
                                                <PagerStyle CssClass="paginador" />
                                                <Columns>
                                                    <asp:TemplateField>
                                                        <HeaderTemplate>
                                                            Tipo Usuario
                                                        </HeaderTemplate>
                                                        <ItemTemplate>
                                                            <asp:HiddenField ID="grdId" runat="server" Value='<%# Eval("idTipoUsuario") %>' />
                                                            <asp:HiddenField ID="grdUSD" runat="server" Value='<%# Eval("PrecioUSD") %>' />
                                                            <%# Eval("TipoUsuarioNombre")%>
                                                        </ItemTemplate>
                                                        <EditItemTemplate>
                                                            <%# Eval("TipoUsuarioNombre")%>
                                                        </EditItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField ItemStyle-Width="80px" ItemStyle-HorizontalAlign="Right">
                                                        <HeaderTemplate>
                                                            Precio
                                                        </HeaderTemplate>
                                                        <ItemTemplate>
                                                            <%# decimal.Round((decimal) Eval("PrecioUSD"),4) %>
                                                        </ItemTemplate>
                                                        <EditItemTemplate>
                                                            <table cellpadding="0" cellspacing="0">
                                                                <tr>
                                                                    <td style="border: solid 0px White;">
                                                                        <asp:TextBox ID="txtEditPrecio" runat="server" Width="70px" BorderStyle="Solid" BorderWidth="1px"></asp:TextBox>
                                                                    </td>
                                                                    <td style="border: solid 0px White;" valign="middle">
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                        </EditItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField ItemStyle-Width="50px" ItemStyle-HorizontalAlign="Center">
                                                        <ItemTemplate>
                                                            <asp:ImageButton ID="btnEditar" runat="server" ImageUrl="~/Imagenes/icon_editar.gif"
                                                                CommandName="edit" />
                                                        </ItemTemplate>
                                                        <EditItemTemplate>
                                                            <asp:ImageButton ID="btnUpdatePeriodo" runat="server" CommandName="Update" ImageUrl="~/Imagenes/confirmar_2020.jpg" />
                                                            <asp:ImageButton ID="btnCancelarPeriodo" runat="server" CommandName="Cancel" ImageUrl="~/Imagenes/volver_2020.jpg" />
                                                        </EditItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </table>
                </div>
                <br />
            </div>
            <br />
            <cc1:RoundedCornersExtender ID="RoundedCornersExtender2" runat="server" TargetControlID="divButton"
                Radius="8" Corners="All">
            </cc1:RoundedCornersExtender>
            <div class="roundedBox beige divButton" id="divButton" runat="server">
                <table width="100%">
                    <tr>
                        <td>
                            <asp:Button ID="btnAceptar" runat="server" Text="Aceptar" />
                            <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" />
                        </td>
                    </tr>
                </table>
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="grdTipoUsuario" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>
