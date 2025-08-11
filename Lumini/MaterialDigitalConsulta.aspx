<%@ Page Title="" Language="C#" MasterPageFile="~/Contenedor.Master" AutoEventWireup="true"
    CodeBehind="MaterialDigitalConsulta.aspx.cs" Inherits="Lumini.MaterialDigitalConsulta" %>

<%@ Register TagName="ucFiltros" TagPrefix="md" Src="~/Controles/MaterialDigital/FiltrosConsulta.ascx" %>
<%@ Register TagName="ucGrillaConsulta" TagPrefix="md" Src="~/Controles/MaterialDigital/GrillaConsultaEnvio.ascx" %>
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
        <md:ucGrillaConsulta ID="pnlGrilla" runat="server"></md:ucGrillaConsulta>
    </div>
    <asp:updateprogress id="UpdateProgress1" runat="server"  >
                        <progresstemplate>
                            <div id="progressBackgroundFilterTabs"></div>
                            <div id="processMessage" style="text-align:center"> Cargando…<br /><br /><img alt="Loading" src="Imagenes/EnvioDigital/loading.gif" style="width:30px; height:30px;" /></div>
                        </progresstemplate>
                    </asp:updateprogress>
</asp:Content>
