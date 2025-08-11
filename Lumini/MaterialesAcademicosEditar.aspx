<%@ Page Language="C#" MasterPageFile="~/Contenedor.Master" AutoEventWireup="true"
    CodeBehind="MaterialesAcademicosEditar.aspx.cs" Inherits="Lumini.MaterialesAcademicosEditar"
    Title="Lumini - Materiales Académicos - Agregar / Editar" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>
<%@ Register Src="Controles/MensajeProcesando.ascx" TagName="CuadroMensaje" TagPrefix="cc2" %>
<%@ Register Src="Controles/CuadroMensaje.ascx" TagName="CuadroMensaje" TagPrefix="uc2" %>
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

    <script type="text/javascript" language="javascript">
        function checkShortcut(objClientID) {
            var obj = document.getElementById(objClientID);
            if (!obj.ReadOnly)
                return;

            if (event.keyCode == 8 || event.keyCode == 13) {
                return false;
            }
        }

        function responsejs(url) {
            window.open(url, 'VisualizarMaterial');
        }

        function MostarDocumentoWaring(mostar) {
            document.getElementById("tdDocumentWaring").style.display.length = "0";
        }

    </script>

</asp:Content>

   

<%--Body Content--%>
<asp:Content ID="Content2" ContentPlaceHolderID="body" runat="server">

    <script type="text/javascript">

        function btnCerrarBusqueda_click() {
            var btn = document.getElementById('<%= btnCargarMS.ClientID %>');
            if (btn != null) { btn.click(); }
        }

        function imbAgregarPersona_click() {
            var ifrAltaPersona = document.getElementById('ifrAltaPersona');
            var url = "PersonasEditar.aspx?ocultarHeader=1";
            if (ifrAltaPersona.src == "")
                ifrAltaPersona.src = url;
        }

        function imbBuscarMaterialRelacionado_click() {
            var ifrBusqueda = document.getElementById('ifrBusqueda');
            var url = "BusquedaMaterialAcademico.aspx?ocultarHeader=1&busquedaasignacion=1";
            if (ifrBusqueda.src == "")
                ifrBusqueda.src = url;
        }

        function btnAuditoria_click(id, objectid) {
            var ifrAudirotia = document.getElementById(objectid);
            var url = "auditoria.aspx?ocultarHeader=1&id=" + id.toString();
            if (ifrAudirotia.src == "")
                ifrAudirotia.src = url;
        }
    
    </script>

    <telerik:RadAjaxManager ID="ram1" runat="server">
        <AjaxSettings>
            <telerik:AjaxSetting AjaxControlID="chkAutorizacionUsoProf">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="ddlOrigen" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="chkMaterialProvisorio">
                <UpdatedControls>
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imbAgregarAA">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="lstAreasAcademicasAsignados" LoadingPanelID="LoadPannel1" />
                    <telerik:AjaxUpdatedControl ControlID="lstAreasAcademicasSeleccion" LoadingPanelID="LoadPannel1" />
                    <telerik:AjaxUpdatedControl ControlID="txtCodigo" LoadingPanelID="LoadPannel1" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imbQuitarAA">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="lstAreasAcademicasAsignados" LoadingPanelID="LoadPannel1" />
                    <telerik:AjaxUpdatedControl ControlID="lstAreasAcademicasSeleccion" LoadingPanelID="LoadPannel1" />
                    <telerik:AjaxUpdatedControl ControlID="txtCodigo" LoadingPanelID="LoadPannel1" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imbAgregarGA">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="lstGruposAcademicosAsignados" LoadingPanelID="LoadPannel1" />
                    <telerik:AjaxUpdatedControl ControlID="lstGruposAcademicosSeleccion" LoadingPanelID="LoadPannel1" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imbQuitarGA">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="lstGruposAcademicosAsignados" LoadingPanelID="LoadPannel1" />
                    <telerik:AjaxUpdatedControl ControlID="lstGruposAcademicosSeleccion" LoadingPanelID="LoadPannel1" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imbAgregarPC">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="lstPalabrasClaveAsignadas" LoadingPanelID="LoadPannel1" />
                    <telerik:AjaxUpdatedControl ControlID="lstPalabrasClaveSeleccion" LoadingPanelID="LoadPannel1" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imbQuitarPC">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="lstPalabrasClaveAsignadas" LoadingPanelID="LoadPannel1" />
                    <telerik:AjaxUpdatedControl ControlID="lstPalabrasClaveSeleccion" LoadingPanelID="LoadPannel1" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="ddlOrigen">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtCodigo" LoadingPanelID="LoadPannel1" />
                    <telerik:AjaxUpdatedControl ControlID="ddlTipoMaterial" />
                    <telerik:AjaxUpdatedControl ControlID="ddlIdioma" />
                    <telerik:AjaxUpdatedControl ControlID="lstAreasAcademicasAsignados" />
                    <telerik:AjaxUpdatedControl ControlID="chkAutorizacionUsoProf" />
                    <telerik:AjaxUpdatedControl ControlID="chkTieneConvenio" />
                    <telerik:AjaxUpdatedControl ControlID="chkMaterialProvisorio" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="ddlTipoMaterial">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtCodigo" LoadingPanelID="LoadPannel1" />
                    <telerik:AjaxUpdatedControl ControlID="ddlOrigen" />
                    <telerik:AjaxUpdatedControl ControlID="ddlIdioma" />
                    <telerik:AjaxUpdatedControl ControlID="lstAreasAcademicasAsignados" />
                    <telerik:AjaxUpdatedControl ControlID="chkMaterialProvisorio" />
                    <telerik:AjaxUpdatedControl ControlID="rdpFec" LoadingPanelID="LoadPannel1" />
                    <telerik:AjaxUpdatedControl ControlID="chkExcluyeNovedad" LoadingPanelID="LoadPannel1" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <%--<telerik:AjaxSetting AjaxControlID="rdpFechaEscritura">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="rdpFechaImpresionACES" />
                </UpdatedControls>
            </telerik:AjaxSetting>--%>
            <telerik:AjaxSetting AjaxControlID="ddlIdioma">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtCodigo" LoadingPanelID="LoadPannel1" />
                    <telerik:AjaxUpdatedControl ControlID="ddlOrigen" />
                    <telerik:AjaxUpdatedControl ControlID="ddlTipoMaterial" />
                    <telerik:AjaxUpdatedControl ControlID="lstAreasAcademicasAsignados" />
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <telerik:RadAjaxLoadingPanel ID="LoadPannel1" runat="server" Skin="Outlook" />
    <asp:Literal ID="ltrl" runat="server"> 
          
          </asp:Literal>

    <div class="contenido">
        <!-- Panel Titulo -->
        <cc1:RoundedCornersExtender ID="RoundedCornersExtender1" TargetControlID="divTitulo"
            Radius="8" Corners="All" runat="server">
        </cc1:RoundedCornersExtender>
        <div id="divTitulo" class="roundedBox beige" runat="server">
            <span id="spaTitulo" class="titAreas">Lumini - Materiales Académicos - Agregar / Editar</span>
            <a name="titulo"></a>
        </div>
        <br />
        <!-- Panel Atributos -->
        <cc1:RoundedCornersExtender ID="RoundedCornersExtender2" TargetControlID="divAtributos"
            Radius="8" Corners="All" runat="server">
        </cc1:RoundedCornersExtender>
        <div id="divAtributos" class="roundedBox" align="left" runat="server">
            <%--<asp:Panel id="panEstado" GroupingText=&nbsp; runat="server">--%>
            <table id="tblEstado" border="0" width="100%" cellpadding="0" cellspacing="0">
                <!-- FILA ESTADO, FECHA VENCIMIENTO, ACTIVO -->
                <tr>
                    <td width="10px">
                        &nbsp;
                    </td>
                    <td width="250px">
                        <asp:Label ID="lblEstado" Font-Bold="true" Text="Estado: " runat="server"></asp:Label>
                    </td>
                    <td width="420px">
                        &nbsp;
                    </td>
                    <td align="right">
                        <asp:CheckBox ID="chkActivo" CssClass="labelForm" Text="Activo" runat="server" />
                    </td>
                    <td>
                        &nbsp;
                    </td>                    
                    <td align="right">
                        <asp:CheckBox ID="chkComercializable" CssClass="labelForm" Text="Comercializable" runat="server" />
                    </td>                    
                    <td width="10px">
                        &nbsp;
                    </td>
                </tr>
            </table>
            <%--</asp:Panel>--%>
            <!-- PANEL MATERIAL ACADEMICO -->
            <asp:Panel ID="panMaterialAcademico" CssClass="panel" GroupingText="Identificación del Material Académico"
                runat="server">
                <table id="tblMaterialAcademico" align="center" width="900px" border="0" cellpadding="0"
                    cellspacing="0">
                    <!-- FILA TIPO DE MATERIAL, ORIGEN, IDIOMA -->
                    <tr>
                        <td>
                            <asp:Label ID="lblTipoMaterial" Text="Tipo de Material" CssClass="labelForm" runat="server"></asp:Label>
                        </td>
                        <td>
                            <asp:DropDownList ID="ddlTipoMaterial" CssClass="textForm" Width="200px" runat="server"
                                AutoPostBack="true">
                            </asp:DropDownList>
                        </td>
                        <td>
                            <table>
                                <tr>
                                    <td>
                                        <asp:Label ID="lblOrigen" Text="Origen" CssClass="labelForm" runat="server"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="ddlOrigen" CssClass="textForm" Width="200px" runat="server"
                                            AutoPostBack="true">
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                            </table>
                        </td>
                        <td>
                            <table>
                                <tr>
                                    <td>
                                        <asp:Label ID="lblIdioma" Text="Idioma" CssClass="labelForm" runat="server"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="ddlIdioma" CssClass="textForm" Width="200px" runat="server"
                                            AutoPostBack="true">
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <!-- FILA MATERIAL PROVISORIO, AUTORIZACI�N DE USO -->
                    <tr>
                        <td align="left">
                            <asp:CheckBox ID="chkMaterialProvisorio" Text="Uso Interno" CssClass="labelForm"
                                TextAlign="Left" runat="server" AutoPostBack="true" />
                        </td>
                        <td align="left">
                            <asp:CheckBox ID="chkAutorizacionUsoProf" Text="Autorización de uso" CssClass="labelForm"
                                TextAlign="Left" AutoPostBack="true" Visible="false" runat="server" />
                        </td>
                        <td align="left">
                            <asp:CheckBox ID="chkExcluyeNovedad" runat="server" Enabled="false" Text="Novedad"
                                Visible="false" TextAlign="Left" CssClass="labelForm" />
                        </td>
                    </tr>
                    <!-- FILA ISBN, CONVENIO DE COMERCIALIZACI�N, CODIGO -->
                    <tr>
                        <td>
                            <asp:Label ID="lblISBN" Text="ISBN" CssClass="labelForm" runat="server"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtISBN" CssClass="textForm" Width="200px" MaxLength="20" runat="server"></asp:TextBox>
                        </td>
                        <td>
                            <asp:CheckBox ID="chkTieneConvenio" Text="Convenio de comercialización" CssClass="labelForm"
                                Visible="false" runat="server" />
                        </td>
                        <td align="left">
                            <table>
                                <tr>
                                    <td>
                                        <asp:Label ID="lblCodigo" Text="Código/Versión" CssClass="labelForm" runat="server"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtCodigo" CssClass="textForm" ReadOnly="true" Width="150px" MaxLength="50"
                                            runat="server"></asp:TextBox>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtVersion" CssClass="textForm" Enabled="false" Width="30px" runat="server"></asp:TextBox>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
                <!-- PANEL TITULO -->
                <asp:Panel ID="panTitulo" GroupingText="&nbsp;" runat="server">
                    <table id="tblTitulo" border="0" cellpadding="0" cellspacing="0">
                        <!-- FILA TITULO, ALFABETIZACION -->
                        <tr>
                            <td>
                                <asp:Label ID="lblTitulo" Text="Título" CssClass="labelForm" runat="server"></asp:Label>
                                &nbsp;
                                <asp:TextBox ID="txtTitulo" CssClass="textForm" Width="750px" MaxLength="150" runat="server"></asp:TextBox>
                            </td>
                            <td width="10px">
                                &nbsp;
                            </td>
                            <td>
                                <asp:Label ID="lblAlfabetizacion" Text="Alfabetización" CssClass="labelForm" runat="server"></asp:Label>
                                &nbsp;
                                <asp:TextBox ID="txtAlfabetizacion" CssClass="textForm" Width="20px" MaxLength="3"
                                    runat="server"></asp:TextBox>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
                <table width="100%" border="0" cellpadding="0" cellspacing="0">
                    <tr>
                        <td>
                            <table border="0" cellpadding="0" cellspacing="0">
                                <tr>
                                    <td>
                                        <!-- PANEL AREAS ACADEMICAS -->
                                        <asp:Panel ID="panAreasAcademicas" CssClass="panel" GroupingText="Areas Académicas"
                                            runat="server">
                                            <table id="tblAreasAcademicas" width="50%" border="0" cellpadding="0" cellspacing="0">
                                                <!-- FILA DISPONIBLES, ASIGNADAS -->
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="lblSeleccionAA" Text="Disponibles" CssClass="labelForm" runat="server"></asp:Label>
                                                    </td>
                                                    <td>
                                                        &nbsp;
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="lblAsignadosAA" Text="Asignadas" CssClass="labelForm" runat="server"></asp:Label>
                                                    </td>
                                                </tr>
                                                <!-- FILA LISTA DISPONIBLES, BOTONES, LISTA ASIGNADAS -->
                                                <tr>
                                                    <td width="50%">
                                                        <asp:ListBox ID="lstAreasAcademicasSeleccion" CssClass="textForm" Width="220px" Height="90px"
                                                            SelectionMode="Multiple" runat="server"></asp:ListBox>
                                                    </td>
                                                    <td width="20px">
                                                        <asp:ImageButton ID="imbAgregarAA" ToolTip="Agregar Area Académica" ImageUrl="~/Imagenes/btn_agregar.png"
                                                            Style="height: 20px; width: 20px; border-width: 0px; cursor: pointer;" runat="server" />
                                                        <asp:ImageButton ID="imbQuitarAA" ToolTip="Quitar Area Académica" ImageUrl="~/Imagenes/btn_quitar.png"
                                                            Style="height: 20px; width: 20px; border-width: 0px;" runat="server" />
                                                    </td>
                                                    <td width="50%">
                                                        <asp:ListBox ID="lstAreasAcademicasAsignados" CssClass="textForm" Width="220px" Height="90px"
                                                            SelectionMode="Multiple" runat="server"></asp:ListBox>
                                                    </td>
                                                </tr>
                                            </table>
                                        </asp:Panel>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <!-- PANEL GRUPOS ACADEMICOS -->
                                        <asp:Panel ID="panGruposAcademicos" CssClass="panel" Visible="false" GroupingText="Grupos Académicos"
                                            runat="server">
                                            <table id="tblGruposAcademicos" width="50%" border="0" cellpadding="0" cellspacing="0">
                                                <!-- FILA DISPONIBLES, ASIGNADAS -->
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="lblSeleccionGA" Text="Disponibles" CssClass="labelForm" runat="server"></asp:Label>
                                                    </td>
                                                    <td>
                                                        &nbsp;
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="lblAsignadosGA" Text="Asignados" CssClass="labelForm" runat="server"></asp:Label>
                                                    </td>
                                                </tr>
                                                <!-- FILA LISTA DISPONIBLES, BOTONES, LISTA ASIGNADOS -->
                                                <tr>
                                                    <td>
                                                        <asp:ListBox ID="lstGruposAcademicosSeleccion" CssClass="textForm" Width="220px"
                                                            Height="70px" SelectionMode="Multiple" runat="server"></asp:ListBox>
                                                    </td>
                                                    <td width="20px">
                                                        <asp:ImageButton ID="imbAgregarGA" ToolTip="Agregar Grupo Académico" ImageUrl="~/Imagenes/btn_agregar.png"
                                                            Style="height: 20px; width: 20px; border-width: 0px;" runat="server" />
                                                        <asp:ImageButton ID="imbQuitarGA" ToolTip="Quitar Grupo Académico" ImageUrl="~/Imagenes/btn_quitar.png"
                                                            Style="height: 20px; width: 20px; border-width: 0px;" runat="server" />
                                                    </td>
                                                    <td>
                                                        <asp:ListBox ID="lstGruposAcademicosAsignados" CssClass="textForm" Width="220px"
                                                            Height="70px" SelectionMode="Multiple" runat="server"></asp:ListBox>
                                                    </td>
                                                </tr>
                                            </table>
                                        </asp:Panel>
                                    </td>
                                </tr>
                            </table>
                        </td>
                        <td valign="top">
                            <!-- PANEL PALABRAS CLAVE -->
                            <asp:Panel ID="panPalabrasClave" CssClass="panel" GroupingText="Palabras Clave" runat="server">
                                <table id="tblPalabrasClave" border="0" cellpadding="0" cellspacing="0">
                                    <!-- FILA DISPONIBLES, ASIGNADAS -->
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblSeleccionPC" Text="Disponibles" CssClass="labelForm" runat="server"></asp:Label>
                                        </td>
                                        <td>
                                            &nbsp;
                                        </td>
                                        <td>
                                            <asp:Label ID="lblAsignadosPC" Text="Asignadas" CssClass="labelForm" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                    <!-- FILA DISPONIBLES, ASIGNADAS -->
                                    <tr>
                                        <td>
                                            <asp:ListBox ID="lstPalabrasClaveSeleccion" CssClass="textForm" Width="220px" Height="90px"
                                                SelectionMode="Multiple" runat="server"></asp:ListBox>
                                        </td>
                                        <td width="20px">
                                            <asp:ImageButton ID="imbAgregarPC" ToolTip="Agregar Palabra Clave" ImageUrl="~/Imagenes/btn_agregar.png"
                                                Style="height: 20px; width: 20px; border-width: 0px;" runat="server" />
                                            <asp:ImageButton ID="imbQuitarPC" ToolTip="Quitar Palabra Clave" ImageUrl="~/Imagenes/btn_quitar.png"
                                                Style="height: 20px; width: 20px; border-width: 0px;" runat="server" />
                                        </td>
                                        <td>
                                            <asp:ListBox ID="lstPalabrasClaveAsignadas" CssClass="textForm" Width="220px" Height="90px"
                                                SelectionMode="Multiple" runat="server"></asp:ListBox>
                                        </td>
                                    </tr>
                                </table>
                            </asp:Panel>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <!-- TABLA ABSTRACT Y AUTORES -->
            <table width="100%" border="0" cellpadding="0" cellspacing="0">
                <tr>
                    <td width="65%">
                        <asp:Panel ID="panAbstract" CssClass="panel" GroupingText="Abstract" runat="server">
                            <table id="tblAbstract" width="100%" border="0" cellpadding="0" cellspacing="0" runat="server">
                                <%--<tr>
                                    <td>
                                        <asp:Label ID="lblAbstract" Text="Abstract" CssClass="labelForm" runat="server"></asp:Label>
                                    </td>
                                </tr>--%>
                                <tr>
                                    <td>
                                        <asp:TextBox ID="txtAbstract" Width="600px" Height="90px" MaxLength="1300" TextMode="MultiLine"
                                            CssClass="textForm" runat="server"></asp:TextBox>
                                    </td>
                                </tr>
                            </table>
                        </asp:Panel>
                    </td>
                    <td width="35%" valign="center">
                        <!-- PANEL AUTORES -->
                        <asp:Panel ID="panAutores" CssClass="panel" GroupingText="Autores" runat="server">
                            <table id="tblAutores" width="100%" border="0" cellpadding="0" cellspacing="0">
                                <!-- FILA LISTA -->
                                <tr>
                                    <td>
                                        <asp:ListBox ID="lstAutores" CssClass="textForm" Width="100%" Height="97px" SelectionMode="Multiple"
                                            runat="server"></asp:ListBox>
                                    </td>
                                </tr>
                                <tr visible="false">
                                    <td>
                                        <asp:Label ID="lblAplicacion" Text="Aplicación" Visible="false" CssClass="labelForm"
                                            runat="server"></asp:Label>
                                        <%--&nbsp;--%>
                                        <asp:DropDownList ID="ddlTipoTituloAplicacion" Visible="false" CssClass="textForm"
                                            Width="200px" runat="server">
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                            </table>
                        </asp:Panel>
                    </td>
                </tr>
            </table>
            <!-- PANEL FECHAS -->
            <asp:Panel ID="panFechas" CssClass="panel" GroupingText="Fechas" runat="server">
                <cc2:CuadroMensaje ID="loadingFechas" runat="server" UpdatePanelAsociado="upFechas" />
                <asp:UpdatePanel ID="upFechas" RenderMode="Inline" runat="server">
                    <ContentTemplate>
                        <table id="tblFechas" border="0" cellpadding="0" cellspacing="0">
                            <!-- FILA FECHAS -->
                            <tr>
                                <td width="200px">
                                    <asp:Label ID="lblFechaEscritura" Text="Fecha Escritura" CssClass="labelForm" runat="server"></asp:Label>&nbsp;
                                    <telerik:RadDatePicker ID="rdpFechaEscritura" AutoPostBack="true" Width="100px" MinDate="1/1/1900"
                                        runat="server">
                                    </telerik:RadDatePicker>
                                </td>
                                <td width="250px">
                                    <asp:Label ID="lblFechaImpresionACES" Text="Fecha Impresión ACES" CssClass="labelForm"
                                        runat="server"></asp:Label>&nbsp;
                                    <telerik:RadDatePicker ID="rdpFechaImpresionACES" Width="100px" MinDate="1/1/1900"
                                        runat="server">
                                    </telerik:RadDatePicker>
                                </td>
                                <td width="200px">
                                    <asp:Label ID="lblFechaRevisionActualizacion" Text="Fecha Revisión" CssClass="labelForm"
                                        runat="server"></asp:Label>&nbsp;
                                    <telerik:RadDatePicker ID="rdpFechaRevisionActualizacion" Width="100px" Enabled="false"
                                        MinDate="1/1/1900" runat="server">
                                    </telerik:RadDatePicker>
                                </td>
                                <td width="200px">
                                    <asp:Label ID="lblFechaCatalogacionCopyright" Text="Fecha Cat. Copy" CssClass="labelForm"
                                        runat="server"></asp:Label>&nbsp;
                                    <telerik:RadDatePicker ID="rdpFechaCatalogacionCopyright" Width="100px" MinDate="1/1/1900"
                                        DateInput-DateFormat="yyyy" runat="server">
                                    </telerik:RadDatePicker>
                                </td>
                            </tr>
                        </table>
                    </ContentTemplate>
                    <Triggers>
                        <asp:AsyncPostBackTrigger ControlID="rdpFechaEscritura" />
                    </Triggers>
                </asp:UpdatePanel>
            </asp:Panel>
            <br />
            <%--MODAL POP UP DE ALTA PERSONA--%>
            <asp:Panel ID="pnlAltaPersona" CssClass="messageBox" Width="990px" Height="300px"
                runat="server" Style="display: none;">
                <iframe id="ifrAltaPersona" width="100%" height="275px"></iframe>
                <br />
                <br />
                <asp:Button ID="btnCerrarAlta" ToolTip="Cerrar" Text="Cerrar" runat="server" />
            </asp:Panel>
            <%--MODAL POP UP DE MATERIALES ASOCIADOS--%>
            <asp:Panel ID="pnlBusqueda" CssClass="messageBox" Width="990px" Height="500px" runat="server"
                Style="display: none;">
                <iframe id="ifrBusqueda" width="100%" height="470px"></iframe>
                <br />
                <br />
                <asp:Button ID="btnCerrarBusqueda" ToolTip="Aceptar" Text="Aceptar" runat="server" />
                <asp:Button ID="btnCancelarBusqueda" ToolTip="Cancelar" Text="Cancelar" runat="server" />
            </asp:Panel>
            <%--CONTENEDOR DE TABS--%>
            <asp:UpdatePanel ID="upSolapas" runat="server">
                <ContentTemplate>
                    <cc1:TabContainer ID="tcSolapas" Height="150px" ActiveTabIndex="0" TabStripPlacement="Top"
                        ScrollBars="Vertical" runat="server">
                        <%--SOLAPA AUTORIA--%>
                        <cc1:TabPanel ID="tpAutoria" HeaderText="Autoría" runat="server">
                            <ContentTemplate>
                                <cc2:CuadroMensaje ID="loadingAutoria" runat="server" UpdatePanelAsociado="upAutoria" />
                                <asp:UpdatePanel ID="upAutoria" runat="server">
                                    <ContentTemplate>
                                        <table border="0" cellpadding="0" cellspacing="0">
                                            <tr>
                                                <td>    
                                                    
                                                </td>
                                                <td>                                                                                                        
                                                </td>
                                                <td>
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblMencionAutor" Text="Mención" CssClass="labelForm" runat="server"></asp:Label>
                                                </td>
                                                <td>
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblObservacionesAutor" Text="Observaciones" CssClass="labelForm" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:DropDownList ID="cboDear" CssClass="textForm" runat="server" Width="100px"></asp:DropDownList>
                                                </td>
                                                <td>
                                                    <input id="txtBuscadorAutor" width="300px" style="background-color: White;" runat="server" />
                                                </td>
                                                <td width="10px">
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="ddlMencion" CssClass="textForm" Width="200px" runat="server">
                                                    </asp:DropDownList>
                                                </td>
                                                <td width="10px">
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtObservacionesAutor" CssClass="textForm" align="right" Width="200px"
                                                        MaxLength="50" runat="server"></asp:TextBox>
                                                </td>
                                                <td width="10px">
                                                </td>
                                                <td>
                                                    <asp:ImageButton ID="imbAsignarAutor" ToolTip="Agregar" ImageUrl="~/Imagenes/bot_agregar_persona.gif"
                                                        onmouseover="this.src='../Imagenes/bot_agregar_f2_persona.gif'" onmouseout="this.src='../Imagenes/bot_agregar_persona.gif'"
                                                        runat="server" />
                                                </td>
                                                <td width="150px">
                                                </td>
                                                <td>
                                                    <%--BOTON QUE ABRE EL MODAL POP UP DE ALTA DE PERSONA--%>
                                                    <asp:ImageButton ID="imbAgregarPersona" ToolTip="Crear Persona" ImageUrl="~/Imagenes/bot_agregar_nueva_persona.jpg"
                                                        OnClientClick="imbAgregarPersona_click();" onmouseover="this.src='../Imagenes/bot_agregar_nueva_persona1.jpg'"
                                                        onmouseout="this.src='../Imagenes/bot_agregar_nueva_persona.jpg'" runat="server" />
                                                    <%--ESTE ES EL OBJETO MODAL POP UP--%>
                                                    <cc1:ModalPopupExtender ID="modalPopupPersonas" BackgroundCssClass="modalBackground"
                                                        TargetControlID="imbAgregarPersona" PopupControlID="pnlAltaPersona" OkControlID="btnCerrarAlta"
                                                        runat="server" />
                                                </td>
                                            </tr>
                                        </table>
                                        <table align="center" border="0" cellpadding="0" cellspacing="0">
                                            <tr>
                                                <td align="left">
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:GridView ID="grdAutoria" Width="900px" AutoGenerateColumns="false" AllowPaging="false"
                                                        CssClass="tablaMarco" runat="server">
                                                        <HeaderStyle CssClass="GridHeaderStyleSolapa" />
                                                        <RowStyle CssClass="GridRowStyleSolapa" Height="10px" />
                                                        <%--<EmptyDataTemplate>
                                                            (no hay registros)</EmptyDataTemplate>--%>
                                                        <EmptyDataTemplate>
                                                            <asp:Label ID="lblAutoriaVacia" Text="(no hay registros)" CssClass="labelForm" runat="server"></asp:Label>
                                                        </EmptyDataTemplate>
                                                        <Columns>
                                                            <asp:BoundField DataField="DescripcionEspanol" HeaderText="Dear" ItemStyle-HorizontalAlign="Center" />
                                                            <asp:BoundField DataField="Nombre" HeaderText="Nombre" ItemStyle-HorizontalAlign="Center" />
                                                            <asp:BoundField DataField="SegundoNombre" HeaderText="Segundo Nombre" ItemStyle-HorizontalAlign="Center" />
                                                            <asp:BoundField DataField="Apellido" HeaderText="Apellido" ItemStyle-HorizontalAlign="Center" />
                                                            <asp:BoundField DataField="Mencion" HeaderText="Mención" ItemStyle-HorizontalAlign="Center" />
                                                            <asp:BoundField DataField="CUIL" HeaderText="CUIL" ItemStyle-HorizontalAlign="Center" />
                                                            <asp:BoundField DataField="TipoDocumento" HeaderText="Tipo" ItemStyle-HorizontalAlign="Center" />
                                                            <asp:BoundField DataField="Documento" HeaderText="Documento" ItemStyle-HorizontalAlign="Center" />
                                                            <asp:BoundField DataField="Observaciones" HeaderText="Observaciones" ItemStyle-HorizontalAlign="Center" />
                                                            <asp:BoundField DataField="Procedencia" HeaderText="Origen" ItemStyle-HorizontalAlign="Center" />
                                                            <asp:TemplateField HeaderText="Contrato de Cesión" ItemStyle-HorizontalAlign="Center">
                                                                <HeaderTemplate>
                                                                    Contrato Cesión
                                                                </HeaderTemplate>
                                                                <ItemTemplate>
                                                                    <asp:CheckBox ID="grdchkFirmaSecionProf" Checked='<%# Eval("ContratoFirmadoCheckProf") %>'
                                                                        AutoPostBack="false" Text="Enviado" Visible='<%# MostarCheckBoxCecionContraro(Eval("IdMencion")) %>'
                                                                        runat="server" />
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField ItemStyle-HorizontalAlign="Center">
                                                                <ItemTemplate>
                                                                    <asp:HiddenField ID="hfIf" Value='<%# Eval("Id") %>' runat="server" />
                                                                    <asp:ImageButton ID="imbEliminarAutor" CommandName="Eliminar" CommandArgument="<%# ((GridViewRow) Container).RowIndex %>"
                                                                        ToolTip="Eliminar" ImageUrl="~/Imagenes/icon_borrar.gif" Width="18px" Height="18px"
                                                                        runat="server" />
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField ItemStyle-HorizontalAlign="Center">
                                                                <ItemTemplate>
                                                                    <asp:ImageButton ID="imbSubirAutor" CommandName="Subir" CommandArgument="<%# ((GridViewRow) Container).RowIndex %>"
                                                                        ToolTip="Subir Orden de Prioridad" Width="18px" Height="18px" ImageUrl="~/Imagenes/flecha_subir.png"
                                                                        runat="server" />
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField ItemStyle-HorizontalAlign="Center">
                                                                <ItemTemplate>
                                                                    <asp:ImageButton ID="imbBajarAutor" CommandName="Bajar" CommandArgument="<%# ((GridViewRow) Container).RowIndex %>"
                                                                        ToolTip="Bajar Orden de Prioridad" Width="18px" Height="18px" ImageUrl="~/Imagenes/flecha_bajar.png"
                                                                        runat="server" />
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                        </Columns>
                                                    </asp:GridView>
                                                </td>
                                            </tr>
                                        </table>
                                    </ContentTemplate>
                                    <Triggers>
                                        <asp:AsyncPostBackTrigger ControlID="grdAutoria" />
                                        <asp:AsyncPostBackTrigger ControlID="imbAsignarAutor" />
                                    </Triggers>
                                </asp:UpdatePanel>
                            </ContentTemplate>
                        </cc1:TabPanel>
                        <%--SOLAPA CONTENIDO DEL MATERIAL--%>
                        <cc1:TabPanel ID="tpContenidoMaterial" HeaderText="Datos del contenido del material"
                            runat="server">
                            <ContentTemplate>
                                <cc2:CuadroMensaje ID="loadingRegionPais" runat="server" UpdatePanelAsociado="upRegionPais" />
                                <table border="0" cellpadding="0" cellspacing="0">
                                    <tr>
                                        <td width="90px">
                                            <asp:Label ID="lblNroPaginas" Text="Nro. páginas" CssClass="labelForm" runat="server"></asp:Label>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtNroPaginas" CssClass="textForm" align="right" Width="50px" MaxLength="3"
                                                runat="server"></asp:TextBox>
                                        </td>
                                        <td width="10px">
                                            &nbsp;
                                        </td>
                                        <td width="90px">
                                            <asp:Label ID="lblPaginaDesde" CssClass="labelForm" Text="Página desde" runat="server"></asp:Label>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtPaginaDesde" CssClass="textForm" Width="40px" MaxLength="3" runat="server"></asp:TextBox>
                                        </td>
                                        <td width="10px">
                                            &nbsp;
                                        </td>
                                        <td width="100px">
                                            <asp:Label ID="lblPaginaHasta" CssClass="labelForm" Text="Página hasta" runat="server"></asp:Label>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtPaginaHasta" CssClass="textForm" Width="40px" MaxLength="3" runat="server"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="8">
                                            <table>
                                                <tr>
                                                    <td>
                                                        <asp:UpdatePanel ID="upRegionPais" runat="server">
                                                            <ContentTemplate>
                                                                <td style="width: 85px">
                                                                    <asp:Label ID="lblRegion" Text="Región" CssClass="labelForm" runat="server"></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:DropDownList ID="ddlRegion" CssClass="textForm" AutoPostBack="true" Width="200px"
                                                                        runat="server">
                                                                    </asp:DropDownList>
                                                                </td>
                                                                <td width="13px">
                                                                    &nbsp;
                                                                </td>
                                                                <td style="width: 87px">
                                                                    <asp:Label ID="lblPais" CssClass="labelForm" Text="País" runat="server"></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:DropDownList ID="ddlPais" CssClass="textForm" AutoPostBack="true" Width="200px"
                                                                        runat="server">
                                                                    </asp:DropDownList>
                                                                </td>
                                                                <td width="8px">
                                                                    &nbsp;
                                                                </td>
                                                                <td style="width: 92px">
                                                                    <asp:Label ID="lblCiudad" CssClass="labelForm" Text="Ciudad" runat="server"></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:DropDownList ID="ddlCiudad" CssClass="textForm" Width="200px" runat="server">
                                                                    </asp:DropDownList>
                                                                </td>
                                                            </ContentTemplate>
                                                            <Triggers>
                                                                <asp:AsyncPostBackTrigger ControlID="ddlRegion" />
                                                                <asp:AsyncPostBackTrigger ControlID="ddlPais" />
                                                            </Triggers>
                                                        </asp:UpdatePanel>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="5">
                                            <cc2:CuadroMensaje ID="loadingSector" runat="server" UpdatePanelAsociado="upSectorIndustria" />
                                            <asp:UpdatePanel ID="upSectorIndustria" runat="server">
                                                <ContentTemplate>
                                                    <table>
                                                        <tr>
                                                            <td style="width: 85px">
                                                                <asp:Label ID="lblSector" Text="Sector" CssClass="labelForm" runat="server"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:DropDownList ID="ddlSector" CssClass="textForm" AutoPostBack="true" Width="200px"
                                                                    runat="server">
                                                                </asp:DropDownList>
                                                            </td>
                                                            <td width="10px">
                                                                &nbsp;
                                                            </td>
                                                            <td width="87px">
                                                                <asp:Label ID="lblIndustria" CssClass="labelForm" Text="Industria" runat="server"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:DropDownList ID="ddlIndustria" CssClass="textForm" Width="200px" runat="server">
                                                                </asp:DropDownList>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </ContentTemplate>
                                                <Triggers>
                                                    <asp:AsyncPostBackTrigger ControlID="ddlSector" />
                                                </Triggers>
                                            </asp:UpdatePanel>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblNombreEmpresa" Text="Nombre empresa" CssClass="labelForm" runat="server"></asp:Label>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtEmpresaProtagonista" CssClass="textForm" align="right" Width="200px"
                                                MaxLength="50" runat="server"></asp:TextBox>
                                        </td>
                                        <td width="10px">
                                            &nbsp;
                                        </td>
                                        <td>
                                            <asp:Label ID="lblFacturacionAnual" CssClass="labelForm" Text="Fact. Anual" runat="server"></asp:Label>
                                        </td>
                                        <td>
                                            <asp:DropDownList ID="ddlFacturacionAnual" CssClass="textForm" Width="200px" runat="server">
                                            </asp:DropDownList>
                                        </td>
                                        <td width="10px">
                                            &nbsp;
                                        </td>
                                        <td>
                                            <asp:Label ID="lblCantidadEmpleados" CssClass="labelForm" Text="Cant. Empleados"
                                                runat="server"></asp:Label>
                                        </td>
                                        <td>
                                            <asp:DropDownList ID="ddlCantidadEmpleados" CssClass="textForm" Width="200px" runat="server">
                                            </asp:DropDownList>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblFuenteContexto" Text="Fuente" CssClass="labelForm" runat="server"></asp:Label>
                                        </td>
                                        <td>
                                            <asp:DropDownList ID="ddlFuenteContexto" CssClass="textForm" Width="200px" AutoPostBack="True"
                                                runat="server">
                                            </asp:DropDownList>
                                        </td>
                                        <td width="10px">
                                            &nbsp;
                                        </td>
                                        <td>
                                            <asp:Label ID="lblAutorizacionEmpresaProf" CssClass="labelForm" Text="Autoriz. Empresa"
                                                runat="server"></asp:Label>
                                        </td>
                                        <td>
                                            <asp:DropDownList ID="ddlAutorizacionEmpresaProf" CssClass="textForm" Width="200px"
                                                runat="server">
                                            </asp:DropDownList>
                                        </td>
                                        <td width="10px">
                                            &nbsp;
                                        </td>
                                        <td>
                                            <asp:Label ID="lblFechaOcurrencia" Text="Fecha de los hechos" CssClass="labelForm"
                                                runat="server"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadDatePicker ID="rdpFechaOcurrencia" Width="100px" 
                                                MinDate="1900-01-01" runat="server" Culture="Spanish (Spain)">
                                                <Calendar UseColumnHeadersAsSelectors="False" UseRowHeadersAsSelectors="False" 
                                                    ViewSelectorText="x">
                                                </Calendar>
                                                <DateInput DateFormat="yyyy" DisplayDateFormat="yyyy" LabelCssClass="">
                                                </DateInput>
                                                <DatePopupButton CssClass="" HoverImageUrl="" ImageUrl="" />
                                            </telerik:RadDatePicker>
                                        </td>
                                    </tr>
                                </table>
                            </ContentTemplate>
                        </cc1:TabPanel>
                        <%--SOLAPA DELEGADOS--%>
                        <cc1:TabPanel ID="tpDelegados" HeaderText="Delegados" runat="server">
                            <ContentTemplate>
                                <cc2:CuadroMensaje ID="loadingDelegado" runat="server" UpdatePanelAsociado="upDelegado" />
                                <asp:UpdatePanel ID="upDelegado" runat="server">
                                    <ContentTemplate>
                                        <table border="0" cellpadding="0" cellspacing="0">
                                            <tr>
                                                <td width="165px">
                                                    <asp:Label ID="lblUsuario" Text="Estos datos han sido cargados por" CssClass="labelForm"
                                                        runat="server"></asp:Label>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtPersonaCreacion" CssClass="textForm" Width="250px" ReadOnly="true"
                                                        MaxLength="150" runat="server"></asp:TextBox>
                                                </td>
                                            </tr>
                                        </table>
                                        <br />
                                        <table border="0" cellpadding="0" cellspacing="0">
                                            <tr>
                                                <td width="300px">
                                                    &nbsp;
                                                </td>
                                                <td width="45px">
                                                    <asp:Label ID="lblPersona" Text="Persona" CssClass="labelForm" runat="server"></asp:Label>
                                                </td>
                                                <td>
                                                    <input id="txtBuscadorPersona" width="300px" style="background-color: White;" runat="server" />
                                                </td>
                                                <td width="10px">
                                                    &nbsp;
                                                </td>
                                                <td>
                                                    <asp:ImageButton ID="imbAsignarDelegado" ToolTip="Asignar" ImageUrl="~/Imagenes/bot_agregar.gif"
                                                        onmouseover="this.src='../Imagenes/bot_agregar_f2.gif'" onmouseout="this.src='../Imagenes/bot_agregar.gif'"
                                                        runat="server" />
                                                </td>
                                            </tr>
                                            <tr height="10px">
                                                <td>
                                                    &nbsp;
                                                </td>
                                            </tr>
                                        </table>
                                        <table align="center" border="0" cellpadding="0" cellspacing="0">
                                            <tr>
                                                <td>
                                                    <asp:Label ID="lblDelegados" Text="Delegados para la gestión" CssClass="labelForm"
                                                        runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:GridView ID="grdDelegados" Width="500px" AutoGenerateColumns="false" AllowPaging="false"
                                                        CssClass="tablaMarco" runat="server">
                                                        <HeaderStyle CssClass="GridHeaderStyleSolapa" />
                                                        <RowStyle CssClass="GridRowStyleSolapa" Height="10px" />
                                                        <EmptyDataTemplate>
                                                            <asp:Label ID="lblDelegadosVacia" Text="(no hay registros)" CssClass="labelForm"
                                                                runat="server"></asp:Label>
                                                        </EmptyDataTemplate>
                                                        <Columns>
                                                            <asp:BoundField DataField="PrimerNombre" HeaderText="Nombre" ItemStyle-HorizontalAlign="Center" />
                                                            <asp:BoundField DataField="SegundoNombre" HeaderText="Segundo Nombre" ItemStyle-HorizontalAlign="Center" />
                                                            <asp:BoundField DataField="Apellidos" HeaderText="Apellido" ItemStyle-HorizontalAlign="Center" />
                                                            <asp:TemplateField ItemStyle-HorizontalAlign="Center">
                                                                <ItemTemplate>
                                                                    <asp:HiddenField ID="hfIf" Value='<%# Eval("Id") %>' runat="server" />
                                                                    <asp:ImageButton ID="imbEliminarDelegado" CommandName="Delete" ToolTip="Eliminar"
                                                                        ImageUrl="~/Imagenes/icon_borrar.gif" runat="server" />
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                        </Columns>
                                                    </asp:GridView>
                                                </td>
                                            </tr>
                                        </table>
                                    </ContentTemplate>
                                    <Triggers>
                                        <asp:AsyncPostBackTrigger ControlID="imbAsignarDelegado" />
                                        <asp:AsyncPostBackTrigger ControlID="grdDelegados" />
                                    </Triggers>
                                </asp:UpdatePanel>
                            </ContentTemplate>
                        </cc1:TabPanel>
                        <%--SOLAPA MATERIAL RELACIONADO--%>
                        <cc1:TabPanel ID="tpMaterialRelacionado" HeaderText="Material Relacionado" runat="server">
                            <ContentTemplate>
                                <cc2:CuadroMensaje ID="loadingMaterialRelacionado" runat="server" UpdatePanelAsociado="upMaterialRelacionado" />
                                <asp:UpdatePanel ID="upMaterialRelacionado" runat="server">
                                    <ContentTemplate>
                                        <table border="0" cellpadding="0" cellspacing="0">
                                            <tr align="right">
                                                <td width="700px">
                                                    <%--BOTON QUE ABRE EL MODAL POP UP DE BUSQUEDA DE MATERIALES--%>
                                                    <asp:ImageButton ID="imbBuscarMaterialRelacionado" ToolTip="Buscar" ImageUrl="~/Imagenes/bot_agregar.gif"
                                                        OnClientClick="imbBuscarMaterialRelacionado_click();" onmouseover="this.src='../Imagenes/bot_agregar_f2.gif'"
                                                        onmouseout="this.src='../Imagenes/bot_agregar.gif'" runat="server" />
                                                    <%--ESTE ES EL OBJETO MODAL POP UP--%>
                                                    <cc1:ModalPopupExtender ID="modalPopupMateriales" BackgroundCssClass="modalBackground"
                                                        TargetControlID="imbBuscarMaterialRelacionado" PopupControlID="pnlBusqueda" OkControlID="btnCerrarBusqueda"
                                                        OnOkScript="btnCerrarBusqueda_click()" CancelControlID="btnCancelarBusqueda"
                                                        runat="server" />
                                                </td>
                                            </tr>
                                        </table>
                                        <br />
                                        <%--ESTE BOTON CARGA LOS MATERIALES RELACIONADOS--%>
                                        <asp:Button ID="btnCargarMS" runat="server" Style="display: none" />
                                        <table align="center" border="0" cellpadding="0" cellspacing="0">
                                            <tr>
                                                <td>
                                                    <asp:GridView ID="grdMaterialRelacionado" Width="500px" AutoGenerateColumns="false"
                                                        AllowPaging="false" CssClass="tablaMarco" runat="server">
                                                        <HeaderStyle CssClass="GridHeaderStyleSolapa" />
                                                        <RowStyle CssClass="GridRowStyleSolapa" />
                                                        <EmptyDataTemplate>
                                                            <asp:Label ID="lblMaterialRelacionadoVacia" Text="(no hay registros)" CssClass="labelForm"
                                                                runat="server"></asp:Label>
                                                        </EmptyDataTemplate>
                                                        <Columns>
                                                            <asp:BoundField DataField="Codigo" HeaderText="Código" ItemStyle-HorizontalAlign="Center" />
                                                            <asp:BoundField DataField="Titulo" HeaderText="Título" ItemStyle-HorizontalAlign="Center" />
                                                            <asp:BoundField DataField="TipoMaterialNombre" HeaderText="Tipo" ItemStyle-HorizontalAlign="Center" />
                                                            <asp:TemplateField ItemStyle-HorizontalAlign="Center">
                                                                <ItemTemplate>
                                                                    <asp:HiddenField ID="hfIf" Value='<%# Eval("IdMAterialAcademicoRelacion") %>' runat="server" />
                                                                    <asp:ImageButton ID="imbEliminarMaterialRelacionado" CommandName="Delete" ToolTip="Eliminar"
                                                                        ImageUrl="~/Imagenes/icon_borrar.gif" runat="server" />
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                        </Columns>
                                                    </asp:GridView>
                                                </td>
                                            </tr>
                                        </table>
                                    </ContentTemplate>
                                    <Triggers>
                                        <asp:AsyncPostBackTrigger ControlID="btnCargarMS" />
                                    </Triggers>
                                </asp:UpdatePanel>
                            </ContentTemplate>
                        </cc1:TabPanel>
                        <%--SOLAPA OBSERVACIONES--%>
                        <cc1:TabPanel ID="tabObservaciones" HeaderText="Observaciones" runat="server">
                            <ContentTemplate>
                                <table align="center">
                                    <tr>
                                        <td valign="top">
                                            <table>
                                                <tr>
                                                    <td align="left">
                                                        <asp:CheckBox ID="chkDestacado" runat="server" Text="Destacado" TextAlign="Left"
                                                            CssClass="labelForm" />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left">
                                                        <asp:CheckBox ID="chkNovedad" runat="server" Text="Excluir Novedad" TextAlign="Left" CssClass="labelForm" />
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                        <td>
                                            <table align="center" border="0" cellpadding="0" cellspacing="0">
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="lblObservacionesPublishing" Text="Observaciones Publishing" CssClass="labelForm"
                                                            runat="server"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td width="500px">
                                                        <asp:TextBox ID="txtObservaciones" Width="100%" Height="90px" MaxLength="400" TextMode="MultiLine"
                                                            runat="server"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td col>
                                                        <asp:CheckBox ID="chkRegeneraDoc" Text="Regenera encabezado y pie de página" CssClass="labelForm"
                                                            runat="server" />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="center">
                                                        <asp:Button ID="btnGenerarPiePagina" Width="140px" Text="Generar pie de página" runat="server" />
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                </table>
                            </ContentTemplate>
                        </cc1:TabPanel>
                        <%--SOLAPA VERSIONADO--%>
                        <cc1:TabPanel ID="TabVersionado" HeaderText="Versionado" runat="server">
                            <ContentTemplate>
                                <%--<asp:Panel ID="panVersionado" CssClass="panel" GroupingText="&nbsp;" runat="server">--%>
                                <table align="center" border="0" cellpadding="0" cellspacing="0">
                                    <tr>
                                        <td>
                                            <asp:GridView ID="grdVersionado" Width="500px" AutoGenerateColumns="false" AllowPaging="false"
                                                CssClass="tablaMarco" runat="server">
                                                <HeaderStyle CssClass="GridHeaderStyleSolapa" />
                                                <RowStyle CssClass="GridRowStyleSolapa" Height="10px" />
                                                <EmptyDataTemplate>
                                                    <asp:Label ID="lblVersionadoVacia" Text="(no hay registros)" CssClass="labelForm"
                                                        runat="server"></asp:Label>
                                                </EmptyDataTemplate>
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Versión" ItemStyle-HorizontalAlign="Center">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblVersion" onmouseover="this.style.cursor='pointer';" onmouseout="this.style.cursor='cursor';"
                                                                Text='<%# Eval("Version") %>' runat="server" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:BoundField DataField="FechaCreacion" HeaderText="Fecha" ItemStyle-HorizontalAlign="Center" />
                                                    <asp:BoundField DataField="Observaciones" HeaderText="Observaciones" ItemStyle-HorizontalAlign="Center" />
                                                    <asp:TemplateField HeaderText="Estado" ItemStyle-HorizontalAlign="Center">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblVersionEstado" Text='<%# Eval("IdEstado") %>' runat="server" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Habilitado" ItemStyle-HorizontalAlign="Center">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblHabilitado" runat="server" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </td>
                                    </tr>
                                </table>
                                <%--</asp:Panel>--%>
                            </ContentTemplate>
                        </cc1:TabPanel>
                        <%--SOLAPA DOCUMENTO--%>
                        <cc1:TabPanel ID="tabDocumento" runat="server" HeaderText="Documento">
                            <ContentTemplate>
                                <asp:UpdatePanel ID="loading" runat="server">
                                    <ContentTemplate>
                                        <asp:Panel ID="panDoc" runat="server">
                                            <table align="center" border="0" cellpadding="0" cellspacing="0">
                                                <tr>
                                                    <td>
                                                        <table align="center" border="0" cellpadding="0" cellspacing="0">
                                                            <tr>
                                                                <td>
                                                                    <asp:Panel ID="pnlWord" runat="server">
                                                                        <table align="center" border="1" cellpadding="0" cellspacing="0">
                                                                            <tr valign="middle">
                                                                                <td align="center" valign="middle">
                                                                                    <asp:ImageButton ID="imbIcono" Visible="false" ToolTip="Descargar" Width="20px" Height="20px"
                                                                                        runat="server" />
                                                                                    <asp:Label ID="lblDocumentoNombre" Text="" CssClass="labelForm" Visible="false" runat="server"></asp:Label>
                                                                                    <%--<asp:LinkButton ID="lblDocumentoNombre" Text="" CssClass="labelForm" Visible="false" runat="server"></asp:LinkButton>--%>
                                                                                </td>
                                                                            </tr>
                                                                            <tr height="10px">
                                                                                <td>
                                                                                </td>
                                                                            </tr>
                                                                            <tr>
                                                                                <td align="center">
                                                                                    <asp:FileUpload ID="fupAdjuntarDocumento" runat="server" />
                                                                                    &nbsp;&nbsp;
                                                                                    <asp:Button ID="btnAdjuntar" Text="Adjuntar" runat="server"></asp:Button>                                                                                    
                                                                                </td>                                                                                
                                                                            </tr>
                                                                            <tr>                                                                            
                                                                                <td align="center" style="color: Red; font-size: 9px; padding:3px;" > Importante: el tamaño máximo del archivo a adjuntar es de 20MB</td></tr>
                                                                            <tr>
                                                                                <td>
                                                                                    <table>
                                                                                        <tr>
                                                                                            <td>
                                                                                                <asp:Panel ID="pnlDocumentoDOCWaring" runat="server">
                                                                                                    <table>
                                                                                                        <tr>
                                                                                                            <td>
                                                                                                                <img id="imgWaringDocumentoWord" runat="server" src="~/Imagenes/word_waring.jpg"
                                                                                                                    width="17" height="17" />
                                                                                                            </td>
                                                                                                            <td style="color: Red; font-size: 9px;">
                                                                                                                No se generará el pie de página debido a que se encuentra deshabilitada la opción
                                                                                                                'regenerar pie' en la solapa observación'.
                                                                                                            </td>
                                                                                                        </tr>
                                                                                                    </table>
                                                                                                </asp:Panel>
                                                                                            </td>
                                                                                        </tr>
                                                                                        <tr>
                                                                                            <td>
                                                                                                <asp:Panel ID="pnlDocumentoPDFWaring" runat="server">
                                                                                                    <table>
                                                                                                        <tr>
                                                                                                            <td>
                                                                                                                <img id="img1" runat="server" src="~/Imagenes/pdf_waring.jpg" width="17" height="17" />
                                                                                                            </td>
                                                                                                            <td style="color: Red; font-size: 9px;">
                                                                                                                El archivo definitivo se actualizará al grabar el Material.
                                                                                                            </td>
                                                                                                        </tr>
                                                                                                    </table>
                                                                                                </asp:Panel>
                                                                                            </td>
                                                                                        </tr>
                                                                                    </table>
                                                                                </td>
                                                                            </tr>
                                                                        </table>
                                                                    </asp:Panel>
                                                                </td>
                                                            </tr>
                                                            <tr height="40px">
                                                                <td>
                                                                    <hr />
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td>
                                                                    <table align="center" border="1" cellpadding="0" cellspacing="0">
                                                                        <tr valign="middle">
                                                                            <td align="center" valign="middle">
                                                                                <asp:ImageButton ID="imbIconoPDF" Visible="false" ToolTip="Descargar" Width="20px"
                                                                                    Height="20px" runat="server" />
                                                                                <asp:Label ID="lblDocumentoNombrePDF" Text="" CssClass="labelForm" Visible="false"
                                                                                    runat="server"></asp:Label>
                                                                            </td>
                                                                            <td width="20px">
                                                                            </td>
                                                                            <td>
                                                                                <asp:Button ID="btnGenerar" Text="Generar" runat="server"></asp:Button>
                                                                            </td>
                                                                        </tr>
                                                                    </table>
                                                                </td>
                                                            </tr>
                                                            <%--<tr>
                                                                <td>
                                                                    <table align="center" border="0" cellpadding="0" cellspacing="0">
                                                                        <tr>
                                                                            <td>
                                                                                <asp:Button ID="btnGenerar" Text="Generar" runat="server"></asp:Button>
                                                                            </td>
                                                                        </tr>
                                                                    </table>
                                                                </td>
                                                            </tr>--%>
                                                        </table>
                                                    </td>
                                                </tr>
                                            </table>
                                        </asp:Panel>
                                    </ContentTemplate>
                                    <Triggers>
                                        <asp:AsyncPostBackTrigger ControlID="ddlOrigen" />
                                        <asp:AsyncPostBackTrigger ControlID="chkAutorizacionUsoProf" />
                                        <asp:PostBackTrigger ControlID="btnAdjuntar" />
                                        <asp:PostBackTrigger ControlID="imbIcono" />
                                        <asp:PostBackTrigger ControlID="imbIconoPDF" />
                                    </Triggers>
                                </asp:UpdatePanel>
                            </ContentTemplate>
                        </cc1:TabPanel>
                        <%--SOLAPA REGISTRACI�N--%>
                        <cc1:TabPanel ID="tabRegistracion" HeaderText="Registración" runat="server">
                            <ContentTemplate>
                                <table border="0" cellpadding="0" cellspacing="0">
                                    <tr>
                                        <td valign="top" width="250px">
                                            <table border="0" cellpadding="0" cellspacing="0">
                                                <tr>
                                                    <td width="120px">
                                                        <asp:Label ID="lblAutorizacionEmpresaPI" Text="Autorización Empresa" CssClass="labelForm"
                                                            runat="server"></asp:Label>
                                                    </td>
                                                    <td>
                                                        <asp:DropDownList ID="ddlAutorizacionEmpresaPI" CssClass="textForm" Width="100px"
                                                            runat="server">
                                                        </asp:DropDownList>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="lblAutorizacionUsoPI" Text="Autorización de Uso" CssClass="labelForm"
                                                            runat="server"></asp:Label>
                                                    </td>
                                                    <td>
                                                        <asp:DropDownList ID="ddlAutorizacionUsoPI" CssClass="textForm" Width="100px" runat="server">
                                                        </asp:DropDownList>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="lblResguardoTitulo" Text="Resguardo de Título" CssClass="labelForm"
                                                            runat="server"></asp:Label>
                                                    </td>
                                                    <td>
                                                        <asp:DropDownList ID="ddlResguardoTitulo" CssClass="textForm" Width="100px" runat="server">
                                                        </asp:DropDownList>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="lblResguardoObra" Text="Resguardo de Obra" CssClass="labelForm" runat="server"></asp:Label>
                                                    </td>
                                                    <td>
                                                        <asp:DropDownList ID="ddlResguardoObra" CssClass="textForm" Width="100px" runat="server">
                                                        </asp:DropDownList>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                        <td width="15px">
                                        </td>
                                        <td width="600px">
                                            <table align="left" border="0" cellpadding="0" cellspacing="0">
                                                <tr>
                                                    <td width="100%">
                                                        <div style="overflow-y: scroll; height: 100px">
                                                            <asp:GridView ID="grdContratosCesion" Width="600px" AutoGenerateColumns="false" AllowPaging="false"
                                                                CssClass="tablaMarco" runat="server">
                                                                <HeaderStyle CssClass="GridHeaderStyleSolapa" />
                                                                <RowStyle CssClass="GridRowStyleSolapa" />
                                                                <EmptyDataTemplate>
                                                                    <asp:Label ID="lblContratosVacia" Text="(no hay registros)" CssClass="labelForm"
                                                                        runat="server"></asp:Label>
                                                                </EmptyDataTemplate>
                                                                <Columns>
                                                                    <asp:BoundField DataField="Nombre" HeaderText="Nombre" HeaderStyle-HorizontalAlign="Center"
                                                                        ItemStyle-HorizontalAlign="Center" />
                                                                    <asp:BoundField DataField="SegundoNombre" HeaderText="Segundo Nombre" HeaderStyle-HorizontalAlign="Center"
                                                                        ItemStyle-HorizontalAlign="Center" />
                                                                    <asp:BoundField DataField="Apellido" HeaderText="Apellido" HeaderStyle-HorizontalAlign="Center"
                                                                        ItemStyle-HorizontalAlign="Center" />
                                                                    <asp:BoundField DataField="Mencion" HeaderText="Mención" HeaderStyle-HorizontalAlign="Center"
                                                                        ItemStyle-HorizontalAlign="Center" />
                                                                    <asp:TemplateField HeaderText="Contrato de Cesión" HeaderStyle-HorizontalAlign="Center"
                                                                        ItemStyle-HorizontalAlign="Center">
                                                                        <HeaderTemplate>
                                                                            Contrato Cesión
                                                                        </HeaderTemplate>
                                                                        <ItemTemplate>
                                                                            <asp:CheckBox ID="grdchkFirmaSecionPI" Checked='<%# Eval("ContratoFirmadoCheckPI") %>'
                                                                                AutoPostBack="false" Text="Recibido" Visible='<%# MostarCheckBoxCecionContraro(Eval("IdMencion")) %>'
                                                                                runat="server" />
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField ItemStyle-HorizontalAlign="Center">
                                                                        <ItemTemplate>
                                                                            <asp:HiddenField ID="hfIf" Value='<%# Eval("Id") %>' runat="server" />
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                </Columns>
                                                            </asp:GridView>
                                                        </div>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="lblCatalogacion" Text="Catalogación" CssClass="labelForm" runat="server"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:TextBox ID="txtCatalogacion" Width="100%" Height="60px" MaxLength="1200" TextMode="MultiLine"
                                                            runat="server"></asp:TextBox>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                </table>
                            </ContentTemplate>
                        </cc1:TabPanel>
                        <%--SOLAPA FOTO--%>
                        <cc1:TabPanel ID="tabFoto" runat="server" HeaderText="Foto">
                            <ContentTemplate>
                                <asp:UpdatePanel ID="upFoto" runat="server">
                                    <ContentTemplate>
                                        <asp:Panel ID="panFoto" runat="server">
                                            <table align="center" border="0" cellpadding="0" cellspacing="0">
                                                <tr>
                                                    <td>
                                                        <table align="center" border="0" cellpadding="0" cellspacing="0">
                                                            <tr>
                                                                <td>
                                                                    <table align="center" border="0" cellpadding="0" cellspacing="0">
                                                                        <tr>
                                                                            <td align="center">
                                                                                <asp:LinkButton ID="lnkVerFoto" Visible="false" Text="Ver foto" runat="server"></asp:LinkButton>
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td colspan="2" align="center">
                                                                                <asp:FileUpload ID="fupAdjuntarFoto" runat="server" />
                                                                                &nbsp;&nbsp;
                                                                                <asp:Button ID="btnAdjuntarFoto" Text="Adjuntar" runat="server"></asp:Button>
                                                                            </td>
                                                                        </tr>
                                                                        <tr height="15px">
                                                                            <td>
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td>
                                                                                <asp:Label ID="lblURL" Text="URL" CssClass="labelForm" runat="server"></asp:Label>
                                                                            </td>
                                                                            <td>
                                                                                <asp:TextBox ID="txtURL" CssClass="textForm" Width="200px" MaxLength="200" runat="server"></asp:TextBox>
                                                                            </td>
                                                                        </tr>
                                                                    </table>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                            </table>
                                        </asp:Panel>
                                    </ContentTemplate>
                                    <Triggers>
                                        <asp:PostBackTrigger ControlID="btnAdjuntarFoto" />
                                        <asp:PostBackTrigger ControlID="lnkVerFoto" />
                                    </Triggers>
                                </asp:UpdatePanel>
                            </ContentTemplate>
                        </cc1:TabPanel>
                    </cc1:TabContainer>
                </ContentTemplate>
            </asp:UpdatePanel>
        </div>
        <br />
        <!-- Panel Botones -->
        <cc1:RoundedCornersExtender ID="RoundedCornersExtender3" TargetControlID="divBotonera"
            Radius="8" Corners="All" runat="server">
        </cc1:RoundedCornersExtender>
        <div id="divBotonera" class="roundedBox beige" runat="server">
            <table width="100%" border="0" cellpadding="10" cellspacing="5">
                <tr>
                    <td valign="top">
                        <table width="100%" border="0" cellpadding="10" cellspacing="5">
                            <tr>
                                <td>
                                    <%--<asp:Button ID="btnEditar" Width="110px" Visible="false" Text="Editar" runat="server" />--%>
                                    <asp:Button ID="btnCopiarFicha" Width="110px" Text="Copiar ficha" runat="server"  />
                                    <asp:Button ID="btnGenerarVersion" Width="110px" Text="Generar Versión" runat="server" />
                                    <asp:Button ID="btnGrabar" Width="110px" Text="Grabar" ToolTip="Grabar" ValidationGroup="vgEdicion"
                                        runat="server" />
                                    <asp:Button ID="btnCancelar" Width="110px" Text="Cancelar" ToolTip="Cancelar" runat="server" />
                                    <asp:Button ID="btnAuditoria" Width="110px" Text="Auditoría" ToolTip="ver auditoría"
                                        runat="server" />
                                    <asp:Button ID="btnRefrescar" Width="110px" Text="Refrescar" 
                                        ToolTip="Refrescar" runat="server" onclick="btnRefrescar_Click" />
                                </td>
                            </tr>
                        </table>
                    </td>
                    <td valign="top">
                        <table width="100%" border="0" cellpadding="10" cellspacing="5">
                            <tr align="right">
                                <td>
                                    <asp:Button ID="btnGrabarVerificar" Width="135px" Text="A Verificar por Editor" runat="server" />
                                </td>
                            </tr>
                            <tr align="right">
                                <td>
                                    <asp:Button ID="btnGrabarRevisar" Width="135px" Text="A Revisar por Profesor" runat="server" />
                                </td>
                            </tr>
                            <tr align="right">
                                <td>
                                    <asp:Button ID="btnGrabarPI" Width="135px" Text="A Registrar" runat="server" />
                                </td>
                            </tr>
                            <tr align="right">
                                <td>
                                    <asp:Button ID="btnGrabarPublicar" Width="135px" Text="A Publicado Interior" runat="server" />
                                </td>
                            </tr>
                            <tr align="right">
                                <td>
                                    <asp:Button ID="btnGrabarPublicarExt" Width="135px" Text="A Publicado Exterior" runat="server" />
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
        </div>
    </div>
    <cc1:ModalPopupExtender ID="ModalPopupExtender1" BackgroundCssClass="modalBackground"
        TargetControlID="btnAuditoria" PopupControlID="pnlAuditoria" OkControlID="btnCerrarAuditoria"
        runat="server" />
    <asp:Panel ID="pnlAuditoria" CssClass="messageBox" Width="990px" Height="510px" runat="server"
        Style="display: none;">
        <iframe id="IframeAudirotia" width="100%" height="480px" runat="server"></iframe>
        <br />
        <br />
        <asp:Button ID="btnCerrarAuditoria" ToolTip="Cerrar" Text="Cerrar" runat="server" />
    </asp:Panel>
    <cc1:ModalPopupExtender ID="ModalPopupMessageConBox" runat="server" TargetControlID="btnfakeBis1"
        CancelControlID="btnCerrarMsg" PopupControlID="pnlMessageBoxConfirm" BackgroundCssClass="modalBackground"
        BehaviorID="programmaticModalPopupBehavior1" />
    <asp:Button ID="btnfakeBis1" runat="server" Style="display: none" />
    <asp:Panel ID="pnlMessageBoxConfirm" CssClass="messageBox" runat="server" Style="display: none;">
        <table>
            <tr>
                <td>
                    <asp:Literal runat="server" ID="lblMessageConf"></asp:Literal>
                </td>
            </tr>
            <tr>
                <td align="center">
                    <table width="100px">
                        <tr>
                            <td>
                                <asp:Button ID="btnConfirmarVersionado" runat="server" Text="Aceptar" />
                            </td>
                            <td>
                                <input type="button" id="btnCerrarMsg" value="Cancelar" runat="server" />
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
    </asp:Panel>
</asp:Content>
