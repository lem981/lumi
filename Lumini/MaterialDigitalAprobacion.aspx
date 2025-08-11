<%@ Page Title="" Language="C#" MasterPageFile="~/Contenedor.Master" AutoEventWireup="true" CodeBehind="MaterialDigitalAprobacion.aspx.cs" Inherits="Lumini.MaterialDigitalAprobacion" %>
<%@ Register TagName="ucFiltros" TagPrefix="md" Src="~/Controles/MaterialDigital/FiltrosAprobar.ascx" %>
<%@ Register TagName="ucGrillaAprobar" TagPrefix="md" Src="~/Controles/MaterialDigital/GrillaAprobarEnvio.ascx" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
<script type="text/javascript" src="Scripts/jquery-1.9.1.js"></script>
    <link href="App_Themes/Principal/MaterialDigital.css" rel="stylesheet" type="text/css" />
    

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="body" runat="server">
    <div class="contentBox">
        <md:ucFiltros ID="pnlFiltros" runat="server"></md:ucFiltros>
        <md:ucGrillaAprobar ID="pnlGrilla" runat="server"></md:ucGrillaAprobar>
    </div>
    <asp:updateprogress id="UpdateProgress1" runat="server"  >
                        <progresstemplate>
                            <div id="progressBackgroundFilterTabs"></div>
                            <div id="processMessage" style="text-align:center"> Cargando…<br /><br /><img alt="Loading" src="Imagenes/EnvioDigital/loading.gif" style="width:30px; height:30px;" /></div>
                        </progresstemplate>
                    </asp:updateprogress>
</asp:Content>
