<%@ Page Language="C#" MasterPageFile="~/Contenedor.Master" AutoEventWireup="true"
    CodeBehind="Origenes.aspx.cs" Inherits="Lumini.Origenes" Title="Orígenes - Listado" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>

<%--Head Content--%>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="App_Themes/Principal/default.css" rel="stylesheet" type="text/css" />
</asp:Content>

<%--Body Content--%>
<asp:Content ID="Content2" ContentPlaceHolderID="body" runat="server">
    <telerik:RadAjaxManager ID="ram1" runat="server">
        <AjaxSettings>
            <telerik:AjaxSetting AjaxControlID="btnFiltrar">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtDescripcion" />
                    <telerik:AjaxUpdatedControl ControlID="grdListado" LoadingPanelID="LoadPannel1" />
                </UpdatedControls>
            </telerik:AjaxSetting> 
        </AjaxSettings>
    </telerik:RadAjaxManager>
     <telerik:RadAjaxLoadingPanel ID="LoadPannel1" runat="server" Skin="Default" />
    <div class="contenido">
        <!-- Panel Titulo -->
        <cc1:RoundedCornersExtender ID="RoundedCornersExtender1" TargetControlID="divTitulo" Radius="8" Corners="All" runat="server"></cc1:RoundedCornersExtender>
        <div class="roundedBox beige" id="divTitulo" runat="server">
            <span id="spaTitulo" class="titAreas" runat="server">Orígenes</span>
        </div>
        <br />
        <!-- Panel Filtro -->
        <cc1:RoundedCornersExtender ID="RoundedCornersExtender2" TargetControlID="divFiltro" Radius="8" Corners="All" runat="server"></cc1:RoundedCornersExtender>
        <div id="divFiltro" class="roundedBox" align="left" runat="server">
            <table>
                <tr>
                    <td>Descripción</td>
                    <td><asp:TextBox ID="txtDescripcion" cssclass="textForm" Width="100px" runat="server"></asp:TextBox></td>
                    <td style="text-align:right;"><asp:ImageButton ID="btnFiltrar" ToolTip="Filtrar" ImageUrl="../Imagenes/bot_filtrar.gif" onmouseover="this.src='../Imagenes/bot_filtrar_f2.gif'" onmouseout="this.src='../Imagenes/bot_filtrar.gif'" runat="server" /></td>
                </tr>               
            </table>
        </div>
        <br />
        <!-- Panel Listado -->
        <cc1:RoundedCornersExtender ID="RoundedCornersExtender3" TargetControlID="divListado" Radius="8" Corners="All" runat="server"></cc1:RoundedCornersExtender>
        <div class="roundedBox" id="divListado" runat="server" align="center">
            <table>
                <tr>
                    <td style="text-align:right;">
                        <asp:ImageButton ID="btnAgregar" ToolTip="Agregar" ImageUrl="../Imagenes/bot_agregar.gif" onmouseover="this.src='../Imagenes/bot_agregar_f2.gif'" onmouseout="this.src='../Imagenes/bot_agregar.gif'" runat="server"/>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:GridView ID="grdListado" runat="server" 
                            AutoGenerateColumns="false" 
                            AllowPaging="true"
                            PageSize="10">
                            <HeaderStyle CssClass="GridHeaderStyle" />                            
                            <RowStyle CssClass="GridRowStyle" />
                            <AlternatingRowStyle CssClass="GridAlternatingRowStyle" />
                            <PagerStyle CssClass="GridPaginado" />
                            <PagerSettings Mode="NumericFirstLast" LastPageText="Última" FirstPageText="Primera" PageButtonCount="10" Position="Bottom" />
                            <Columns>                 
                                <asp:BoundField DataField="DescripcionCorta" HeaderText="Descripción corta" />
                                <asp:BoundField DataField="Descripcion" HeaderText="Descripción" />
                                <asp:TemplateField ItemStyle-HorizontalAlign="Center">
                                    <HeaderTemplate>
                                        Tiene Convenio
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <%# ValorBooleano(Eval("TieneConvenio"))%>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField ItemStyle-Width="50px">
                                    <ItemTemplate>
                                        <asp:HiddenField ID="hfIf" Value='<%# Eval("Id") %>' runat="server" />
                                        <asp:ImageButton ID="btnEditar" CommandName="Edit" Visible='<%# VisualizarEditar(Eval("Id")) %>' ToolTip="Editar" ImageUrl="~/Imagenes/icon_editar.gif" runat="server" />
                                        <asp:ImageButton ID="btnEliminar" CommandName="Delete" Visible='<%# VisualizarEliminar(Eval("Id")) %>' ToolTip="Eliminar" ImageUrl="~/Imagenes/icon_borrar.gif" runat="server" />
                                    </ItemTemplate>                                    
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </td>
                </tr>
            </table>
        </div>
    </div>
</asp:Content>
