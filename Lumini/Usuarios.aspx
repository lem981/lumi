<%@ Page Language="C#" MasterPageFile="~/Contenedor.Master" AutoEventWireup="true"
    CodeBehind="Usuarios.aspx.cs" Inherits="Lumini.Usuarios" Title="Usuarios" %>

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
            <span id="spaTitulo" class="titAreas" runat="server">Usuarios</span>
        </div>
        <br />
        <!-- Panel Filtro -->
        <cc1:RoundedCornersExtender ID="RoundedCornersExtender2" TargetControlID="divFiltro" Radius="8" Corners="All" runat="server"></cc1:RoundedCornersExtender>
        <div id="divFiltro" class="roundedBox" align="left" runat="server">
            <table>
                <tr>
                    <td>Usuario</td>
                    <td><input id="txtNombreApellido" width="300px" cssclass="textForm" style="background-color: White;" maxlength="200" runat="server" /></td>
                    <%--<td>Región</td>
                    <td><asp:DropDownList ID="ddlRegion" Width="200px" runat="server"></asp:DropDownList></td>--%>
                    <td style="text-align:right;"><asp:ImageButton ID="btnFiltrar" ToolTip="Filtrar" ImageUrl="../Imagenes/bot_filtrar.gif" onmouseover="this.src='../Imagenes/bot_filtrar_f2.gif'" onmouseout="this.src='../Imagenes/bot_filtrar.gif'" runat="server" /></td>
                </tr>               
            </table>
        </div>
        <br />
        <!-- Panel Listado -->
        <cc1:RoundedCornersExtender ID="RoundedCornersExtender3" TargetControlID="divListado" Radius="8" Corners="All" runat="server"></cc1:RoundedCornersExtender>
        <div class="roundedBox" id="divListado" runat="server" align="center">
            <table id="tblListado" align="center" runat="server">
                <tr>
                    <td align="right">
                        <asp:ImageButton ID="btnAgregar" ToolTip="Agregar" ImageUrl="../Imagenes/bot_agregar.gif" onmouseover="this.src='../Imagenes/bot_agregar_f2.gif'" onmouseout="this.src='../Imagenes/bot_agregar.gif'" runat="server"/>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:GridView ID="grdListado" runat="server" CssClass="tablaEspacioLateral" AutoGenerateColumns="false" AllowPaging="true" PageSize="10">
                            <HeaderStyle CssClass="GridHeaderStyle" />                            
                            <RowStyle CssClass="GridRowStyle" />
                            <AlternatingRowStyle CssClass="GridAlternatingRowStyle" />
                            <PagerStyle CssClass="GridPaginado" />
                            <PagerSettings Mode="NumericFirstLast" LastPageText="Última" FirstPageText="Primera" PageButtonCount="10" Position="Bottom" />
                            <Columns>                 
                                <asp:BoundField DataField="PrimerNombre" HeaderText="Nombre" />
                                <asp:BoundField DataField="SegundoNombre" HeaderText="Segundo Nombre" />
                                <asp:BoundField DataField="Apellidos" HeaderText="Apellido" />
                                <asp:BoundField DataField="CUIL" HeaderText="CUIL" />
                                <asp:BoundField DataField="TipoDocumentoNombre" HeaderText="Tipo de Documento" />
                                <asp:BoundField DataField="Documento" HeaderText="Documento" />
                                <asp:BoundField DataField="Email" HeaderText="E-mail" />
                                <asp:TemplateField ItemStyle-Width="50px">
                                    <ItemTemplate>
                                        <asp:HiddenField ID="hfIf" Value='<%# Eval("Id") %>' runat="server" />
                                    </ItemTemplate>                                    
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Asignar" ItemStyle-HorizontalAlign="Center">                                    
                                    <HeaderTemplate>
                                        Asignar
                                    </HeaderTemplate>
                                    <ItemTemplate>                                        
                                        <asp:ImageButton ID="btnAsignarId" CommandName="Update" runat="server" ImageUrl="~/Imagenes/asignar.png" />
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
