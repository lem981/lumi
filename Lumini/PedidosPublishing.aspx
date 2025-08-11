<%@ Page Language="C#" MasterPageFile="~/Contenedor.Master" AutoEventWireup="true"
    CodeBehind="PedidosPublishing.aspx.cs" Inherits="Lumini.PedidosPublishing" Title="Administración de Pedidos Publishing" %>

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
    <telerik:RadAjaxLoadingPanel ID="LoadPannel1" runat="server" Skin="Default" />
    <telerik:RadAjaxManager ID="ram1" runat="server">
        <AjaxSettings>
            <telerik:AjaxSetting AjaxControlID="btnLimpiar">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="rdpFechaDesde" LoadingPanelID="LoadPannel1" />
                    <telerik:AjaxUpdatedControl ControlID="rdpFechaHasta" LoadingPanelID="LoadPannel1" />
                    <telerik:AjaxUpdatedControl ControlID="ddlEstado" LoadingPanelID="LoadPannel1" />
                    <telerik:AjaxUpdatedControl ControlID="ddlFacturacion" LoadingPanelID="LoadPannel1" />
                    <telerik:AjaxUpdatedControl ControlID="txtBuscadorPersona" LoadingPanelID="LoadPannel1" />
                    <telerik:AjaxUpdatedControl ControlID="ddlTipoUsuario" LoadingPanelID="LoadPannel1" />
                    <telerik:AjaxUpdatedControl ControlID="grdListado" LoadingPanelID="LoadPannel1" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnFiltrar">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdListado" LoadingPanelID="LoadPannel1" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnFacturar">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdListado" LoadingPanelID="LoadPannel1" />
                    <telerik:AjaxUpdatedControl ControlID="txtNumeroFactura" LoadingPanelID="LoadPannel1" />
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <div class="contenido">
        <!-- Panel Titulo -->
        <cc1:RoundedCornersExtender ID="RoundedCornersExtender1" TargetControlID="divTitulo" Radius="8" Corners="All" runat="server"></cc1:RoundedCornersExtender>
        <div class="roundedBox beige" id="divTitulo" runat="server">
            <span id="spaTitulo" class="titAreas" runat="server">Administración de Pedidos Publishing</span>
        </div>
        <br />
        <!-- Panel Filtro -->
        <cc1:RoundedCornersExtender ID="RoundedCornersExtender2" TargetControlID="divFiltro" Radius="8" Corners="All" runat="server"></cc1:RoundedCornersExtender>
        <div id="divFiltro" class="roundedBox" align="left" runat="server">
            <table>
                <tr>
                    <td class="labelForm">Fecha desde</td>
                    <td><telerik:RadDatePicker ID="rdpFechaDesde"  Width="100px" MinDate="1/1/1900" runat="server" ></telerik:RadDatePicker></td>
                    <td width="20px">&nbsp;</td>
                    <td class="labelForm">Fecha hasta</td>
                    <td><telerik:RadDatePicker ID="rdpFechaHasta"  Width="100px" MinDate="1/1/1900" runat="server" ></telerik:RadDatePicker></td>
                    <td width="20px">&nbsp;</td>
                    <td class="labelForm">Estado</td>
                    <td><asp:DropDownList ID="ddlEstado" runat="server" CssClass="textForm" Width="150px"></asp:DropDownList></td>
                    <td width="20px">&nbsp;</td>
                    <td class="labelForm">Facturación</td>
                    <td><asp:DropDownList ID="ddlFacturacion" runat="server" CssClass="textForm" Width="100px"></asp:DropDownList></td>
                </tr>
                <tr height="5px"><td></td></tr>
                <tr>
                    <td class="labelForm">Usuario</td>
                    <td colspan="4"><input id="txtBuscadorPersona" width="300px" style="background-color: White;" runat="server" /></td>
                    <td width="20px">&nbsp;</td>
                    <td class="labelForm">Tipo de Usuario</td>
                    <td><asp:DropDownList ID="ddlTipoUsuario" runat="server" CssClass="textForm" Width="150px"></asp:DropDownList></td>
                    <td></td>
                    <td></td>
                    <td style="text-align:right;"><asp:ImageButton ID="btnFiltrar" ToolTip="Filtrar" ImageUrl="../Imagenes/bot_filtrar.gif" onmouseover="this.src='../Imagenes/bot_filtrar_f2.gif'" onmouseout="this.src='../Imagenes/bot_filtrar.gif'" runat="server" /></td>
                    <td style="text-align:right;"><asp:ImageButton ID="btnLimpiar" ToolTip="Limpiar" ImageUrl="~/Imagenes/bot_limpiar.jpg" runat="server" /></td>
                </tr>
            </table>
        </div>
        <br />
        <!-- Panel Listado -->
        <cc1:RoundedCornersExtender ID="RoundedCornersExtender3" TargetControlID="divListado" Radius="8" Corners="All" runat="server"></cc1:RoundedCornersExtender>
        <div class="roundedBox" id="divListado" runat="server" align="center">
            <table>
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
                                <asp:TemplateField HeaderText="Facturar" HeaderStyle-HorizontalAlign="Center"
                                    ItemStyle-HorizontalAlign="Center">
                                    <HeaderTemplate>
                                        Facturar
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chkFacturar" Checked="false" AutoPostBack="false" runat="server" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Fecha" ItemStyle-HorizontalAlign="Right">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFecha" Text='<%#(Eval("Fecha")) %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="Id" ItemStyle-HorizontalAlign="Center" HeaderText="Código">
                                    <ItemStyle Width="80px" />
                                </asp:BoundField>
                                <asp:BoundField DataField="TipoUsuario" HeaderText="Tipo Usuario">
                                    <ItemStyle Width="130px" />
                                </asp:BoundField>
                                <asp:BoundField DataField="Usuario" HeaderText="Usuario">
                                    <ItemStyle Width="130px" />
                                </asp:BoundField>
                                <asp:BoundField DataField="Estado" HeaderText="Estado">
                                    <ItemStyle Width="130px" />
                                </asp:BoundField>
                                <asp:BoundField DataField="NroFactura" ItemStyle-HorizontalAlign="Center" HeaderText="NroFactura" />
                                <asp:TemplateField ItemStyle-HorizontalAlign="Center" HeaderText="Facturado">
                                    <ItemTemplate>
                                        <asp:Label Text='<%#ValorBooleano(Eval("Facturado")) %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField ItemStyle-Width="50px">
                                    <ItemTemplate>
                                        <asp:HiddenField ID="hfIf" Value='<%# Eval("Id") %>' runat="server" />
                                        <asp:HiddenField ID="hdnFacturado" Value='<%# Eval("Facturado") %>' runat="server" />
                                        <asp:LinkButton ID="btnEditar" CommandName="Update"  Visible='<%# VisualizarEditar(Eval("Id")) %>' Text="Ver" runat="server" ></asp:LinkButton>
                                    </ItemTemplate>                                    
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </td>
                </tr>
                <tr id="trFacturar" style="display:none" runat="server">
                    <td>
                        <table align="left">
                            <tr><td><br /></td></tr>
                            <tr>
                                <td class="labelForm">Nro. Factura</td>
                                <td><asp:TextBox ID="txtNumeroFactura" style="text-align:right" CssClass="textForm" runat="server"></asp:TextBox></td>
                                <td width="10px"></td>
                                <td>
                                    <asp:Button ID="btnFacturar" Width="80px" Text="Facturar" ToolTip="Facturar" runat="server" />
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
        </div>
    </div>
</asp:Content>
