<%@ Page Title="" Language="C#" MasterPageFile="~/Contenedor.Master" AutoEventWireup="true"
    CodeBehind="Auditoria.aspx.cs" Inherits="Lumini.Auditoria" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="Controles/MensajeProcesando.ascx" TagName="CuadroMensaje" TagPrefix="cc2" %>
<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>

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
<asp:Content ID="Content2" ContentPlaceHolderID="body" runat="server">
    <cc2:CuadroMensaje ID="loading1" runat="server" UpdatePanelAsociado="up1" />
    <cc1:RoundedCornersExtender ID="RoundedCornersExtender1" runat="server" TargetControlID="divTitulo"
        Radius="8" Corners="All">
    </cc1:RoundedCornersExtender>
    <div class="roundedBox beige" id="divTitulo" runat="server">
        <asp:Label ID="lblTitulo" runat="server" CssClass="titAreas"></asp:Label>        
    </div>
    <br />
    <cc1:RoundedCornersExtender ID="RoundedCornersExtender3" runat="server" TargetControlID="divDataFilter"
        Radius="8" Corners="All">
    </cc1:RoundedCornersExtender>
    <div class="roundedBox" id="divDataFilter" runat="server" align="center">
        <asp:UpdatePanel ID="up1" runat="server">
            <ContentTemplate>
                <table width="900px">
                    <tr>
                        <td colspan="2" align="left">
                            <div id="divFltro" runat="server" class="roundedBox beige" style="width: 900px; border: solid 1px Black;">
                                <table width="100%">
                                    <tr>
                                        <td>
                                            Fecha
                                        </td>
                                        <td>
                                            <telerik:raddatepicker id="dteFechaVto" width="100px" mindate="1/1/1900" runat="server">
                                            </telerik:raddatepicker>
                                        </td>
                                        <td>
                                            Usuario
                                        </td>
                                        <td>
                                            <input type="text" id="txtBuscarNombre" runat="server" style="border:solid 1px Black;" />
                                        </td>
                                        <td>
                                            <asp:ImageButton ID="btnFiltrar" runat="server" ImageUrl="~/Imagenes/bot_filtrar.gif" />
                                        </td>
                                    </tr>
                                </table>
                            </div>
                        </td>
                    </tr>
                    <tr>
                        <td valign="top">
                            <div style="overflow-x: hidden; overflow-y: scroll; height: 350px; width: 250px;
                                border: solid 1px Black;">
                                <asp:GridView ID="grd1" AutoGenerateColumns="false" AllowPaging="false" CssClass="tablaMarco"
                                    runat="server" Width="246px">
                                    <HeaderStyle CssClass="GridHeaderStyleSolapa" />
                                    <RowStyle CssClass="GridRowStyleSolapa" Height="10px" />
                                    <SelectedRowStyle BackColor="Beige" />
                                    <Columns>
                                        <asp:BoundField DataField="Fecha" HeaderText="Fecha" ItemStyle-Width="220px" />
                                        <asp:BoundField DataField="usuarioNombre" HeaderText="Usuario" ItemStyle-Width="230px" />
                                        <asp:CommandField ButtonType="Image" SelectImageUrl="~/Imagenes/db.png" ShowSelectButton="true"
                                            ItemStyle-Height="15px" ItemStyle-Width="15px" />
                                        <asp:TemplateField HeaderStyle-Width="15px" ItemStyle-Width="15px">
                                            <ItemTemplate>
                                                <asp:HiddenField ID="hid_DatoNegocio" runat="server" Value='<%# Eval("id_DatoNegocio") %>' />
                                                <asp:HiddenField ID="hfecha" runat="server" Value='<%# Eval("fecha") %>' />
                                                <asp:HiddenField ID="hid_Objeto" runat="server" Value='<%# Eval("id_Objeto") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </td>
                        <td valign="top">
                            <div style="overflow-x: hidden; overflow-y: scroll; height: 350px; width: 650px;
                                border: solid 1px Black;">
                                <table width="645px" border="1px">
                                    <tr>
                                        <td align="left" valign="top">
                                            <asp:GridView ID="grd2" AutoGenerateColumns="false" AllowPaging="false" CssClass="tablaMarco"
                                                runat="server">
                                                <HeaderStyle CssClass="GridHeaderStyleSolapa" />
                                                <RowStyle CssClass="GridRowStyle" Height="10px" />
                                                <AlternatingRowStyle CssClass="GridAlternatingRowStyle" />
                                                <Columns>
                                                    <asp:HyperLinkField DataTextField="Propiedad" HeaderText="Atributo" ItemStyle-Width="150px" />
                                                    <asp:HyperLinkField DataTextField="valorAnterior" HeaderText="Valor Anterior" ItemStyle-Width="250px" />
                                                    <asp:HyperLinkField DataTextField="valorNuevo" HeaderText="Valor Nuevo" ItemStyle-Width="250px" />
                                                </Columns>
                                            </asp:GridView>
                                        </td>
                                    </tr>
                                </table>
                            </div>
                        </td>
                    </tr>
                </table>
            </ContentTemplate>
            <Triggers>
                <asp:AsyncPostBackTrigger ControlID="grd1" />
                <asp:AsyncPostBackTrigger ControlID="btnFiltrar" />
            </Triggers>
        </asp:UpdatePanel>
    </div>
</asp:Content>
