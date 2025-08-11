<%@ Page Title="" Language="C#" MasterPageFile="~/Contenedor.Master" AutoEventWireup="true"
    CodeBehind="DRMConsulta.aspx.cs" Inherits="Lumini.DRMConsulta" %>

<%@ Register TagName="ucFiltros" TagPrefix="md" Src="~/Controles/DRM/FiltrosConsulta.ascx" %>
<%@ Register TagName="ucGrillaConsulta" TagPrefix="md2" Src="~/Controles/DRM/GrillaConsultaEnvio.ascx" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <script type="text/javascript" src="Scripts/jquery-1.9.1.js"></script>
    <link href="App_Themes/Principal/MaterialDigital.css" rel="stylesheet" type="text/css" />
    <link rel="stylesheet" href="App_Themes/Principal/jquery-ui.css" />
    <script type="text/javascript" src="Scripts/jquery-ui.js"></script>

    <script type="text/javascript" >
    

        $(document).ready(function () {
            $('.readOnlyDateTextBox').attr("readonly", "readonly");

            
        });
            
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="body" runat="server">
    <div class="contentBox">
        <md:ucFiltros ID="pnlFiltros" runat="server"></md:ucFiltros>
        <md2:ucGrillaConsulta ID="pnlGrilla" runat="server"></md2:ucGrillaConsulta>
    </div>
    <asp:updateprogress id="UpdateProgress1" runat="server"  >
                        <progresstemplate>
                            <div id="progressBackgroundFilterTabs"></div>
                            <div id="processMessage" style="text-align:center"> Cargando…<br /><br /><img alt="Loading" src="Imagenes/EnvioDigital/loading.gif" style="width:30px; height:30px;" /></div>
                        </progresstemplate>
                    </asp:updateprogress>
</asp:Content>
