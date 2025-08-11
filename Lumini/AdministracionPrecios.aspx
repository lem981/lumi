<%@ Page Title="" Language="C#" MasterPageFile="~/Contenedor.Master" AutoEventWireup="true"
    CodeBehind="AdministracionPrecios.aspx.cs" Inherits="Lumini.AdministracionPrecios" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>
<%@ Register Src="Controles/MensajeProcesando.ascx" TagName="CuadroMensaje" TagPrefix="cc2" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <title>Administraón de Precios</title>
    <link href="App_Themes/Principal/default.css" rel="stylesheet" type="text/css" />
    <link href="App_Themes/Principal/jquery-ui-1.8.1.custom.css" rel="stylesheet" type="text/css" />

    <script language="javascript" type="text/javascript">

        function itemSelect(id) {
            var shidden = document.getElementById("<%=inpid.ClientID %>");
            shidden.value = id.toString();
            __doPostBack("<%=btnRefresh.ClientID %>", 0)
        }
    </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="body" runat="server">
    <cc2:CuadroMensaje ID="loading" runat="server" UpdatePanelAsociado="up1" />
    <asp:UpdatePanel ID="up1" runat="server">
        <ContentTemplate>
            <div class="contenido">
                <cc1:RoundedCornersExtender ID="RoundedCornersExtender1" runat="server" TargetControlID="divTitulo"
                    Radius="8" Corners="All">
                </cc1:RoundedCornersExtender>
                <div class="roundedBox beige" id="divTitulo" runat="server">
                    <span class="titAreas">Administración de Precios</span>
                </div>
                <br />
                <cc1:RoundedCornersExtender ID="RoundedCornersExtender3" runat="server" TargetControlID="divData"
                    Radius="8" Corners="All">
                </cc1:RoundedCornersExtender>
                <div class="roundedBox" id="divData" runat="server" style="text-align: center;">
                    <table width="900px">
                        <tr>
                            <td align="right">
                                <asp:ImageButton ID="btnAgregar" runat="server" ImageUrl="~/Imagenes/bot_agregar.gif"  />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <cc1:RoundedCornersExtender ID="RoundedCornersExtender2" runat="server" TargetControlID="divGrid1"
                                    Radius="8" Corners="All">
                                </cc1:RoundedCornersExtender>
                                <div id="divGrid1" runat="server" class="roundedBox2" style="width: 900px; text-align: center;">
                                    <asp:DataGrid ID="grd1" runat="server" AutoGenerateColumns="true" Width="870px" CssClass="tablaMarco">
                                        <HeaderStyle CssClass="GridHeaderStyle" Font-Bold="true" />
                                        <ItemStyle CssClass="GridRowStyle" BorderStyle="Solid" BorderWidth="1" BorderColor="Black"
                                            HorizontalAlign="Right" />
                                        <AlternatingItemStyle CssClass="GridAlternatingRowStyle" HorizontalAlign="Right" />
                                        <PagerStyle Mode="NumericPages" />
                                    </asp:DataGrid>
                                </div>
                                <asp:HiddenField ID="idSeleccionado" runat="server" />
                                <input id="inpid" runat="server" type="text" class="hiddenInput" />
                                <asp:Button ID="btnRefresh" runat="server" CssClass="hiddenInput" />
                                <cc1:RoundedCornersExtender ID="RoundedCornersExtender4" runat="server" TargetControlID="divExcepciones"
                                    Radius="8" Corners="All">
                                </cc1:RoundedCornersExtender>
                                <div id="divExcepciones" runat="server" class="roundedBox2" style="width: 900px;
                                    vertical-align: top;">
                                    <asp:DataGrid ID="grdExcepciones" runat="server" AutoGenerateColumns="true" Width="870px"
                                        CssClass="tablaMarco" CaptionAlign="Left" ItemStyle-HorizontalAlign="Right">
                                        <HeaderStyle CssClass="GridHeaderStyle" Font-Bold="true" />
                                        <ItemStyle CssClass="GridRowStyle" BorderStyle="Solid" BorderWidth="1" BorderColor="Black"
                                            Font-Size="10px" />
                                        <AlternatingItemStyle CssClass="GridAlternatingRowStyle" />
                                        <PagerStyle Mode="NumericPages" />
                                    </asp:DataGrid>
                                </div>
                            </td>
                        </tr>
                    </table>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
