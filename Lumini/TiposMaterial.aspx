<%@ Page Language="C#" MasterPageFile="~/Contenedor.Master" AutoEventWireup="true"
    CodeBehind="TiposMaterial.aspx.cs" Inherits="Lumini.TiposMaterial" Title="Tipos de Material" %>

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
            <span id="spaTitulo" class="titAreas" runat="server">Tipos de Material</span>
        </div>
        <br />
        <!-- Panel Filtro -->
        <cc1:RoundedCornersExtender ID="RoundedCornersExtender2" TargetControlID="divFiltro" Radius="8" Corners="All" runat="server"></cc1:RoundedCornersExtender>
        <div id="divFiltro" class="roundedBox" align="left" runat="server">
            <table>
                <tr>
                    <td>Tipo de Material</td>
                    <td><asp:TextBox  id="txtDescripcion" width="300px" cssclass="textForm" maxlength="200" runat="server" /></td>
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
                    <td>
                        <asp:GridView ID="grdListado" runat="server" 
                            AutoGenerateColumns="false" 
                            AllowPaging="false"
                            PageSize="10">
                            <HeaderStyle CssClass="GridHeaderStyle" />                            
                            <RowStyle CssClass="GridRowStyle" />
                            <AlternatingRowStyle CssClass="GridAlternatingRowStyle" />
                            <PagerStyle CssClass="GridPaginado" />
                            <PagerSettings Mode="NumericFirstLast" LastPageText="Última" FirstPageText="Primera" PageButtonCount="10" Position="Bottom" />
                            <Columns>                 
                                <asp:BoundField DataField="Descripcion" HeaderText="Tipo de Material" ItemStyle-HorizontalAlign="Left" />
                                <asp:TemplateField ItemStyle-HorizontalAlign="Center">
                                    <HeaderTemplate>
                                        Cede Derechos
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <%# ValorAmbito(Eval("CedeDerechos"))%>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField ItemStyle-HorizontalAlign="Center">
                                    <HeaderTemplate>
                                        Pie de Página
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <%# ValorAmbito(Eval("PiePagina"))%>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField ItemStyle-HorizontalAlign="Center">
                                    <HeaderTemplate>
                                        ISBN
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <%# ValorAmbito(Eval("ISBN"))%>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField ItemStyle-HorizontalAlign="Center">
                                    <HeaderTemplate>
                                        Mat. Provisorio
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <%# ValorBooleano(Eval("MaterialProvisorio"))%>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField ItemStyle-HorizontalAlign="Center">
                                    <HeaderTemplate>
                                        Doc. Obligatorio
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <%# ValorBooleano(Eval("DocOblig"))%>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField ItemStyle-HorizontalAlign="Center">
                                    <HeaderTemplate>
                                        Publishing
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <%# ValorBooleano(Eval("Publishing"))%>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField ItemStyle-HorizontalAlign="Center">
                                    <HeaderTemplate>
                                        SIPLAC
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <%# ValorBooleano(Eval("SIPLAC"))%>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField ItemStyle-HorizontalAlign="Center">
                                    <HeaderTemplate>
                                        Lumini
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <%# ValorBooleano(Eval("Lumini"))%>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField ItemStyle-HorizontalAlign="Center">
                                    <HeaderTemplate>
                                        Exc/Nov
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <%# ValorExcluirNovedad(Eval("ExcluyeNovedad"))%>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField ItemStyle-Width="50px" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:ImageButton ID="btnEditar" ToolTip="Editar" CommandName="Edit" ImageUrl="~/Imagenes/icon_editar.gif" Visible='<%# PermitirEditar() %>' runat="server" />
                                        <asp:HiddenField ID="hfIf" Value='<%# Eval("Id") %>' runat="server" />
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
