<%@ Page Title="" Language="C#" MasterPageFile="~/Contenedor.Master" AutoEventWireup="True"
    CodeBehind="MaterialDigitalDefault.aspx.cs" Inherits="Lumini.MaterialDigitalDefault" %>

<%@ Register TagName="ucFiltros" TagPrefix="md" Src="~/Controles/MaterialDigital/FiltrosEnvio.ascx" %>
<%@ Register TagName="ucGrid" TagPrefix="md" Src="~/Controles/MaterialDigital/GrillaEnvio.ascx" %>
<%@ Register TagName="ucDestinatarios" TagPrefix="md" Src="~/Controles/MaterialDigital/GrillaDestinatarios.ascx" %>
<%@ Register TagName="ucAprobadores" TagPrefix="md" Src="~/Controles/MaterialDigital/GrillaAprobadores.ascx" %>
<%@ Register TagName="ucEquipos" TagPrefix="md" Src="~/Controles/MaterialDigital/GrillaEquipos.ascx" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="App_Themes/Principal/MaterialDigital.css" rel="stylesheet" type="text/css" />
    <link rel="stylesheet" href="App_Themes/Principal/jquery-ui.css" />
    <script type="text/javascript" src="Scripts/jquery-1.9.1.js"></script>
    <script type="text/javascript" src="Scripts/jquery-ui.js"></script>
    <script type="text/javascript">
        function verifyDate(sender, args) {
            var d = new Date();
            d.setDate(d.getDate());
            if (sender._selectedDate < d) {
                alert("La fecha seleccionada debe ser mayor al día actual");
                sender._textbox.set_Value('');
            }
        }
        function uploadCompleteClient() {
            document.forms[0].target = "";
            $("#<%=btnUpload.ClientID %>").prop('disabled', false);
            $("#<%=lblUploadMessage.ClientID %>").text('El archivo se subió exitosamente');
            $("#<%=lblUploadMessage.ClientID %>").show();
        }
        function uploadError() {
            var messageLabel = $("#<%=lblUploadMessage.ClientID %>");

            if (messageLabel.text().trim() === '') {
                messageLabel.text('Error al subir el Archivo. Por favor reintente');

                messageLabel.show();
            }
        }
        function FileUpload_Started(sender, args) {
            $("#<%=lblUploadMessage.ClientID %>").hide();
            var filename = args.get_fileName();
            var ext = filename.substring(filename.lastIndexOf(".") + 1).toLowerCase();
            if (ext != 'pdf') {
                $("#<%=lblUploadMessage.ClientID %>").text('Archivo con extensión no válida. Solo se permiten archivos en PDF.');
                $("#<%=lblUploadMessage.ClientID %>").show();
                args.set_cancel(true);
                
                return false;
            }
            return true;
        }

        function FileUploadExtracurricular_Started(sender, args) {
      
            var filename = args.get_fileName();
            var ext = filename.substring(filename.lastIndexOf(".") + 1).toLowerCase();
            if (ext != 'pdf') {
                alert('Archivo con extensión no válida. Se admiten solo .pdf');
                throw new Exception();
            }
            return true;
        }

        function FileUploadExtracurricular_Error(sender, e) {
 
        }

        function FileUploadXLS_Started(sender, args) {
            
            var filename = args.get_fileName();
            var ext = filename.substring(filename.lastIndexOf(".") + 1).toLowerCase();
            if (ext != 'xls' && ext!='xlsx') {
                alert('Archivo con extensión no válida.Solo .xls/.xlsx');
                args.set_cancel(true);
                
               
                return false;
            }
            return true;
        }

        function BindEvents() {



            $(document).ready(function () {
                $('.readOnlyDateTextBox').attr("readonly", "readonly");
                var hdnValue = $(this).find("input[id*='tab_index']").val();
                if (hdnValue == "") {
                    hdnValue = 0;
                }
                $('#<%= tabs.ClientID %>').tabs({ active: hdnValue });
                $('#<%= tabs.ClientID %> a').click(function (e) {
                    var curTab = $('.ui-tabs-active');
                    curTabIndex = curTab.index();
                    $("input[id*='tab_index']").val(curTabIndex);
                });

            });
        }
        
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="body" runat="server">
    <div class="contentBox">
        <md:ucFiltros ID="pnlFiltros" runat="server"></md:ucFiltros>
        <asp:UpdatePanel ID="popUpUpdatePanel" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
                <asp:Panel ID="pnlMensaje" runat="server" Style="display: none;" CssClass="popUpPanel">
                    <div class="popUpHeader">
                        <asp:Label runat="server" Text="" ID="lblPopUpHeader" CssClass="popUpHeaderLabel"></asp:Label>
                    </div>
                    <table >
                        <tr>
                            <td style="padding: 2px;">
                                <asp:Label runat="server" ID="lblPopUpText" CssClass="popUpText"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td style="text-align: center; padding: 2px;">
                                <asp:Button ID="btnPopUpClose" runat="server" UseSubmitBehavior="false" Text="Aceptar"
                                    Width="80px" />
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
                <cc1:ModalPopupExtender ID="popUpExtender" runat="server" TargetControlID="popUpButton"
                    PopupControlID="pnlMensaje" BackgroundCssClass="popUpBackground" Drag="false"
                    CancelControlID="btnPopUpClose" />
                <asp:Button ID="popUpButton" runat="server" Style="display: none" OnClick="popUpButton_Click" />
                <asp:Panel ID="pnlADError" runat="server" Style="display: none;" CssClass="popUpPanel">
                    <div class="popUpHeader">
                        <asp:Label runat="server" Text="" ID="lblPopUpHeaderADError" CssClass="popUpHeaderLabel"></asp:Label>
                    </div>
                    <table >
                        <tr>
                            <td style="padding: 2px;">
                                <asp:Label runat="server" ID="lblPopUpTextADError" CssClass="popUpText"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td style="text-align: center; padding: 2px;">
                                <asp:Button ID="btnPopUpADErrorClose" runat="server" UseSubmitBehavior="false" Text="Aceptar"
                                    Width="80px" OnClick="popUpADButtonClose_Click" />
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
                <cc1:ModalPopupExtender ID="popUpADErrorExtender" runat="server" TargetControlID="popUpADButton"
                    PopupControlID="pnlADError" BackgroundCssClass="popUpBackground" Drag="false"
                     />
                <asp:Button ID="popUpADButton" runat="server" Style="display: none" OnClick="popUpADButton_Click" />
            </ContentTemplate>
        </asp:UpdatePanel> 
        <div id="estadoEnvio" runat="server" visible="false" >
        
        <table class="tblEstadoEnvio">
            
            <tr>
                <td>
                  <b>ID Envío:</b> <asp:Label ID="lblIdEnvio" runat="server"  ></asp:Label>  
                </td>
            </tr>
            <tr>
                <td>
                  <b>Estado:</b> <asp:Label ID="lblEstadoEnvio" runat="server"  ></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                  <b>Se muestra en:</b> <asp:Label ID="lblMuestraen" runat="server"  ></asp:Label>
                </td>
                 
            </tr>
            <tr>
                <td>
                    <asp:Button Text="Crear Nuevo" ID="btnNuevo" runat="server" OnClick="btnNuevo_Click"/>
                </td>
            </tr>
        </table>
        </div>
        <asp:UpdatePanel ID="tabsUpdatePanel" UpdateMode="Conditional" runat="server">
            <ContentTemplate>
                <script type="text/javascript">
                    Sys.Application.add_load(BindEvents);
                </script>
                <div id="tabs" runat="server" style="display: none">
                    <ul>
                        <li><a href="#tabs-1">Material a enviar</a></li>
                        <li><a href="#tabs-2">Material en clase</a></li>
                        <li><a href="#tabs-3">Destinatarios</a></li>
                        <li><a href="#tabs-4">E-Mail a enviar</a></li>
                        <li><a href="#tabs-5">Listado de aprobadores</a></li>
                        <li style="display:none"><a href="#tabs-6">Equipos</a></li>
                    </ul>
                    <div id="tabs-1" class="tabcontent">
                        <md:ucGrid ID="grillaEnvio" Solapa="MaterialAEnviar" runat="server"></md:ucGrid>
                    </div>
                    <div id="tabs-2">
                        <md:ucGrid ID="grillaMaterialEnClases" Solapa="MaterialEnClase" runat="server" />
                    </div>
                    <div id="tabs-3">
                        <md:ucDestinatarios ID="grillaDestinatarios" runat="server" />
                    </div>
                    <div id="tabs-4">
                        <table style="width: 100%">
                            <tr>
                                <td>
                                    Asunto del E-mail:
                                </td>
                                <td style="text-align: left; width: 90%;">
                                    <div id="asunto" class="asuntoBackground">
                                        <asp:Label ID="lblAsunto" runat="server"></asp:Label>
                                    </div>
                                </td>
                            </tr>
                            <td colspan="2">
                                <div id="body" class="bodyBackground">
                                    <asp:Literal ID="txtBody" runat="server"></asp:Literal>
                                </div>
                            </td>
                            <tr>
                            </tr>
                        </table>
                    </div>
                    <div id="tabs-5">
                        <md:ucAprobadores id="grillaAprobadores" runat="server">
                        </md:ucAprobadores>
                    </div>
                    <div id="tabs-6" style="display:none" class="tabcontent">
                        <md:ucEquipos ID="grillaEquipos" runat="server"></md:ucEquipos>
                    </div>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
    
    <asp:updateprogress id="UpdateProgress1" runat="server"  >
                        <progresstemplate>
                            <div id="progressBackgroundFilterTabs"></div>
                            <div id="processMessage" style="text-align:center"> Cargando…<br /><br /><img alt="Loading" src="Imagenes/EnvioDigital/loading.gif" style="width:30px; height:30px;" /></div>
                        </progresstemplate>
                    </asp:updateprogress>

                    
    <asp:HiddenField ID="tab_index" runat="server" />
    <asp:Panel ID="uploadPanel" runat="server" CssClass="popUpPanel">
        <div class="popUpHeader">
            <asp:Label runat="server" Text="Subir Material" ID="lblPopUpUploadHeader" CssClass="popUpHeaderLabel"></asp:Label>
        </div>
        <table cellpadding="2" cellspacing="2" border="0" style="width: 100%; margin-top: 15px;">
            <tr>
                <td>
                    <asp:Label ID="lblUpload" Text="Seleccione un archivo: " runat="server" CssClass="popUpTextMin"></asp:Label>
                </td>
                <td>
                    <cc1:AsyncFileUpload ID="fileUploadMaterial" runat="server" ThrobberID="ThrobberImg"
                        Width="250px" OnUploadedComplete="fileUpload_Complete" OnClientUploadComplete="uploadCompleteClient"
                        OnClientUploadError="uploadError" OnClientUploadStarted="FileUpload_Started"
                        CompleteBackColor="#009933" />
                </td>
            </tr>
            <tr>
                <td colspan="2" style="text-align: center">
                    <asp:Label ID="lblUploadMessage" runat="server" Style="display: none" CssClass="popUpText"></asp:Label>
                </td>
            </tr>
            <tr>
                <td colspan="2" style="line-height: 15px; text-align: center;">
                    <asp:Image runat="server" ID="ThrobberImg" src="/Imagenes/EnvioDigital/loading.gif"
                        Style="width: 35px; height: 35px" alt="loading" />
                </td>
            </tr>
            <tr>
                <td colspan="2" align="center">
                    <asp:Button ID="btnUpload" runat="server" Text="Cargar Archivo" Enabled="false" OnClick="btnUpload_Click" />&nbsp;&nbsp;
                    <asp:Button ID="btnfuCancel" runat="server" Text="Cancel" OnClick="btnfuCancel_Click" />
                </td>
            </tr>
        </table>
    </asp:Panel>
</asp:Content>
