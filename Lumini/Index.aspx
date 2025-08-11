<%--<%@ Page Language="C#" MasterPageFile="~/Contenedor.Master" AutoEventWireup="true"--%>
    CodeBehind="Index.aspx.cs" Inherits="Lumini.Index" Title="Index Referencia" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="App_Themes/Principal/default.css" rel="stylesheet" type="text/css" />
    
    <link href="App_Themes/Principal/jquery-ui-1.8.1.custom.css" rel="stylesheet" type="text/css" />

    <script type="text/javascript" src="Controles/AutoComplete/jquery142.js"></script>
    <script type="text/javascript" src="Controles/AutoComplete/jquery.ui.core.js"></script>
    <script type="text/javascript" src="Controles/AutoComplete/jquery.ui.widget.js"></script>
    <script type="text/javascript" src="Controles/AutoComplete/jquery.ui.position.js"></script>
    <script type="text/javascript" src="Controles/AutoComplete/jquery.ui.autocomplete.js"></script>
    
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="body" runat="server">
    <div class="contenido">
        <!-- Panel Titulo -->
        <cc1:RoundedCornersExtender ID="RoundedCornersExtender1" runat="server" TargetControlID="divTitulo"
            Radius="8" Corners="All">
        </cc1:RoundedCornersExtender>
        <div class="roundedBox beige" id="divTitulo" runat="server">
            <span class="titAreas">Titulo</span>
        </div>
        <br />
        <!-- Panel Grilla o edición ( Esto mismo se utiliza para el filtro ) -->
        <cc1:RoundedCornersExtender ID="RoundedCornersExtender3" runat="server" TargetControlID="divDataFilter"
            Radius="8" Corners="All">
        </cc1:RoundedCornersExtender>
        <div class="roundedBox" id="divDataFilter" runat="server">
            <table> <!-- siempre poner el contenido dentro de una tabla -->
                <tr>
                    <td>
                    <input id="txtNombresTags" runat="server" style="background-color: White;" />
                    </td>
                </tr>
            </table>
        </div>
        <br />
        <cc1:RoundedCornersExtender ID="RoundedCornersExtender2" runat="server" TargetControlID="divButton"
            Radius="8" Corners="All">
        </cc1:RoundedCornersExtender>
        <div class="roundedBox beige divButton" id="divButton" runat="server">
            <table width="100%">
                <tr>
                    <td>                    
                    <asp:Button id="btnAceptar" runat="server" Text="Aceptar" />                    
                    <asp:Button id="btnCancelar" runat="server" Text="Cancelar" />
                    </td>
                </tr>
            </table>
        </div>
    </div>
</asp:Content>
