<%@ Page Language="C#" MasterPageFile="~/Contenedor.Master" AutoEventWireup="true"
    CodeBehind="Roles.aspx.cs" Inherits="Lumini.Roles" Title="Roles" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>
<%@ Register Src="Controles/MensajeProcesando.ascx" TagName="CuadroMensaje" TagPrefix="cc2" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="App_Themes/Principal/default.css" rel="stylesheet" type="text/css" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="body" runat="server">
    <cc2:CuadroMensaje ID="loadingAutoria" runat="server" UpdatePanelAsociado="up1" />
    <div class="contenido">
        <!-- Panel Titulo -->
        <cc1:RoundedCornersExtender ID="RoundedCornersExtender1" runat="server" TargetControlID="divTitulo"
            Radius="8" Corners="All">
        </cc1:RoundedCornersExtender>
        <div class="roundedBox beige" id="divTitulo" runat="server">
            <span class="titAreas">Roles</span>
        </div>
        <br />        
        <asp:UpdatePanel ID="up1" runat="server">
            <ContentTemplate>
                <cc1:RoundedCornersExtender ID="RoundedCornersExtender2" runat="server" TargetControlID="divFiltro"
                    Radius="8" Corners="All">
                </cc1:RoundedCornersExtender>
                <div class="roundedBox" id="divFiltro" runat="server" align="left">
                    <table>
                        <tr>
                            <td>
                                Nombre
                            </td>
                            <td>
                                <asp:TextBox ID="txtNombre" runat="server" Width="100px"></asp:TextBox>
                            </td>
                            <td style="text-align: right;">
                                <asp:ImageButton ID="btnFiltro" runat="server" ToolTip="Filtro" ImageUrl="~/Imagenes/bot_filtrar.gif" />
                            </td>
                        </tr>
                    </table>
                </div>
                <br />
                <cc1:RoundedCornersExtender ID="RoundedCornersExtender3" runat="server" TargetControlID="divDataFilter"
                    Radius="8" Corners="All">
                </cc1:RoundedCornersExtender>
                <div class="roundedBox" id="divDataFilter" runat="server" align="center">
                    <table>
                        <tr>
                            <td style="text-align: right;">
                                <asp:ImageButton ID="btnNuevo" runat="server" ImageUrl="~/Imagenes/bot_agregar.gif"
                                    ToolTip="Nuevo" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:GridView ID="grdRoles" runat="server" AutoGenerateColumns="false" AllowPaging="true"
                                    PageSize="10" CssClass="tablaMarco">
                                    <HeaderStyle CssClass="GridHeaderStyle" />
                                    <RowStyle CssClass="GridRowStyle" />
                                    <AlternatingRowStyle CssClass="GridAlternatingRowStyle" />
                                    <PagerSettings Mode="NumericFirstLast" LastPageText="Última" FirstPageText="Primera"
                                        Position="TopAndBottom" />
                                    <PagerStyle CssClass="paginador" />
                                    <Columns>
                                        <asp:TemplateField HeaderStyle-Width="500px">
                                            <HeaderTemplate>
                                                Nombre
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <%#Eval("Rol_Nombre") %>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField>
                                            <ItemTemplate>
                                                <asp:HiddenField ID="hfIf" runat="server" Value='<%# Eval("Rol_Id") %>' />
                                                <asp:ImageButton ID="btnEditar" ToolTip="Editar" CommandName="Edit" runat="server"
                                                    ImageUrl="~/Imagenes/icon_editar.gif" Visible='<%# PermitirEditar() %>' />
                                                <asp:ImageButton ID="btnDelete" ToolTip="Eliminar" CommandName="Delete" runat="server"
                                                    ImageUrl="~/Imagenes/icon_borrar.gif" Visible='<%#  PermitirEliminar() %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </td>
                        </tr>
                    </table>
                </div>
            </ContentTemplate>
            <Triggers>
                <asp:AsyncPostBackTrigger ControlID="btnFiltro" />
                <asp:AsyncPostBackTrigger ControlID="grdRoles" />
                <asp:AsyncPostBackTrigger ControlID="btnNuevo" />
            </Triggers>
        </asp:UpdatePanel>
    </div>
</asp:Content>
