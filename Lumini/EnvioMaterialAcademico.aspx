<%@ Page Language="C#" MasterPageFile="~/Contenedor.Master" AutoEventWireup="true"
    EnableEventValidation="false" CodeBehind="EnvioMaterialAcademico.aspx.cs" Inherits="Lumini.EnvioMaterialAcademico"
    Title="Envíos de Material Académico" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>
<%@ Register Src="Controles/MensajeProcesando.ascx" TagName="CuadroMensaje" TagPrefix="cc2" %>
<%@ Register Src="Controles/CuadroMensaje.ascx" TagName="CuadroMensaje" TagPrefix="uc2" %>
<%--Head Content--%>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server" EnablePageMethods="true">
    <link href="App_Themes/Principal/default.css" rel="stylesheet" type="text/css" />

    <script src="../Scripts/Funciones.js" type="text/javascript"></script>
    <style type="text/css">
    
        span.ruFileWrap
        {
          position: relative !important;
        }
    
    </style>

    <script language="javascript" type="text/jscript">
        function checkFileExtension(elem, extension) {
            var filePath = elem.value;

            if (filePath.indexOf('.') == -1)
                return false;

            var validExtensions = new Array();
            var ext = filePath.substring(filePath.lastIndexOf('.') + 1).toLowerCase();
            validExtensions[0] = extension.toString();
            for (var i = 0; i < validExtensions.length; i++) {
                if (ext == validExtensions[i])
                    return true;
            }

            alert('Solo se pueden importar archivos ' + extension.toString());

            return false;
        }

        function btnAddMaterialAcademico_click(ctrolid) {
            var ifrBusqueda = document.getElementById(ctrolid);
            var url = "BusquedaMaterialAcademico.aspx?ocultarHeader=1&busquedaasignacion=1&isDRMmanual=1";
            if (ifrBusqueda.src == "")
                ifrBusqueda.src = url;
        }

        function importarMaS() {
            PageMethods.ImportarMA();
            __doPostBack("<%=btnCerrarSerachMaterial.ClientID %>", 0);
        }
       
    </script>

</asp:Content>
<%--Body Content--%>
<asp:Content ID="Content2" ContentPlaceHolderID="body" runat="server">
    <div class="contenido">
        <!-- Panel Titulo -->
        <cc1:RoundedCornersExtender ID="RoundedCornersExtender1" TargetControlID="divTitulo"
            Radius="8" Corners="All" runat="server">
        </cc1:RoundedCornersExtender>
        <div id="divTitulo" class="roundedBox beige" runat="server">
            <span id="spaTitulo" class="titAreas">Envíos de Material Académico</span> <a name="titulo">
            </a>
        </div>
        <br />
        <!-- Panel Atributos -->
        <cc1:RoundedCornersExtender ID="RoundedCornersExtender2" TargetControlID="divAtributos"
            Radius="8" Corners="All" runat="server">
        </cc1:RoundedCornersExtender>
        <div id="divAtributos" class="roundedBox beige" align="left" runat="server">
            <%-- DIV RESTRICCIONES --%>
            <cc1:RoundedCornersExtender ID="RoundedCornersExtender5" TargetControlID="divResticciones"
                Radius="8" Corners="All" runat="server">
            </cc1:RoundedCornersExtender>
            <div id="divResticciones" runat="server" class="roundedBox white" style="width: 900px;">
                <table width="890px" align="center">
                    <tr>
                        <td style="border-bottom: solid 1px Gray; text-align: left;">
                            <p class="titAreas">
                                Resticciones</p>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <table cellspacing="10" align="center">
                                <tr>
                                    <td>
                                        <asp:Label ID="lblFechaExpiracion" Text="Fecha de expiración" CssClass="labelForm"
                                            runat="server"></asp:Label>
                                    </td>
                                    <td>
                                        <telerik:RadDatePicker Width="100px" ID="dteFechaExpiracion" runat="server">
                                        </telerik:RadDatePicker>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="dteFechaExpiracion"
                                            SetFocusOnError="true" ErrorMessage="*" Display="Static" ToolTip="Debe ingresar la fecha de expiración"></asp:RequiredFieldValidator>
                                    </td>
                                    <td>
                                        <asp:Label ID="Label1" Text="Cantidad de copias" CssClass="labelForm" runat="server"></asp:Label>
                                    </td>
                                    <td align="left">
                                        <asp:TextBox ID="cneCantidadCopias" runat="server" CssClass="textForm centerAlign"
                                            Width="30px"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfv1" runat="server" ControlToValidate="cneCantidadCopias"
                                            SetFocusOnError="true" ErrorMessage="*" Display="Static" ToolTip="Debe ingresar la cantidad de copias"></asp:RequiredFieldValidator>
                                        <asp:RegularExpressionValidator ID="REV1" runat="server" ControlToValidate="cneCantidadCopias"
                                            ErrorMessage="*" Display="Static" ToolTip="El valor ingresado no es correcto"
                                            ValidationExpression="[0-9]*"></asp:RegularExpressionValidator>
                                    </td>
                                    <td>
                                        <asp:Label ID="Label2" Text="Cantidad de aperturas" CssClass="labelForm" runat="server"></asp:Label>
                                    </td>
                                    <td align="left">
                                        <asp:TextBox ID="cneCantidadAperturas" runat="server" CssClass="textForm centerAlign"
                                            Width="30px"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="cneCantidadAperturas"
                                            SetFocusOnError="true" ErrorMessage="*" Display="Static" ToolTip="Debe ingresar la cantidad de aperturas"></asp:RequiredFieldValidator>
                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="cneCantidadAperturas"
                                            ErrorMessage="*" Display="Static" ToolTip="El valor ingresado no es correcto"
                                            ValidationExpression="[0-9]*"></asp:RegularExpressionValidator>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </div>
            <br />
            <!-- Materiales academicos -->
            <cc1:RoundedCornersExtender ID="RoundedCornersExtender7" TargetControlID="divMateriales"
                Radius="8" Corners="All" runat="server">
            </cc1:RoundedCornersExtender>
            <div id="divMateriales" runat="server" class="roundedBox white" style="width: 900px;">
                <table width="890px" align="center">
                    <tr>
                        <td style="border-bottom: solid 1px Gray; text-align: left;">
                            <p class="titAreas">
                                Materiales Académicos</p>
                        </td>
                    </tr>
                    <tr>
                        <td align="right">
                            <asp:ImageButton ID="btnAddMaterialAcademico" runat="server" ImageUrl="~/Imagenes/bot_agregar.gif" />
                        </td>
                    </tr>
                    <tr>
                        <td align="center">
                            <cc2:CuadroMensaje ID="Upload1" runat="server" UpdatePanelAsociado="upMateriales" />
                            <asp:UpdatePanel ID="upMateriales" runat="server">
                                <ContentTemplate>
                                    <asp:GridView ID="grdMaterialesAcademicos" Width="890px" AutoGenerateColumns="false"
                                        EnableViewState="false" CssClass="tablaMarco" runat="server" EmptyDataText="No se han seleccionado materiales."
                                        EmptyDataRowStyle-CssClass="GridHeaderStyle" AllowPaging="true" PageSize="4"
                                        OnRowUpdating="grdMaterialesAcademicos_RowUpdating">
                                        <HeaderStyle CssClass="GridHeaderStyleSolapa" />
                                        <RowStyle CssClass="GridRowStyleSolapa" Height="10px" />
                                        <Columns>
                                            <asp:TemplateField HeaderStyle-Width="80px" ItemStyle-HorizontalAlign="Center">
                                                <HeaderTemplate>
                                                    Fecha Creación
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <asp:HiddenField ID="maid" runat="server" Value='<%# Eval("Id") %>' />
                                                    <%# DateTime.Parse(Eval("FechaCreacion").ToString()).ToString("dd/MM/yyyy") %>
                                                </ItemTemplate>
                                                <EditItemTemplate>
                                                    <asp:HiddenField ID="maeid" runat="server" Value='<%# Eval("Id") %>' />
                                                    <%# Eval("FechaCreacion") %>
                                                </EditItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderStyle-Width="80px" ItemStyle-HorizontalAlign="Center">
                                                <HeaderTemplate>
                                                    Código
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <%# Eval("Codigo") %>
                                                </ItemTemplate>
                                                <EditItemTemplate>
                                                    <%# Eval("Codigo") %>
                                                </EditItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderStyle-Width="200px" ItemStyle-HorizontalAlign="Center">
                                                <HeaderTemplate>
                                                    Titulo
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <%# Eval("Titulo") %>
                                                </ItemTemplate>
                                                <EditItemTemplate>
                                                    <%# Eval("Titulo") %>
                                                </EditItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderStyle-Width="80px" ItemStyle-HorizontalAlign="Left">
                                                <HeaderTemplate>
                                                    Tipo
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <%# Eval("TipoMaterial") %>
                                                </ItemTemplate>
                                                <EditItemTemplate>
                                                    <%# Eval("TipoMaterial") %>
                                                </EditItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                                <HeaderTemplate>
                                                    Copias
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <%# Eval("Cantidad")%>
                                                </ItemTemplate>
                                                <EditItemTemplate>
                                                    <asp:HiddenField ID="hdCantidad" runat="server" />
                                                    <table cellpadding="0" cellspacing="0">
                                                        <tr>
                                                            <td style="border: solid 0px White;">
                                                                <asp:TextBox ID="txtEditCantidad" runat="server" Width="30px" BorderStyle="Solid"
                                                                    BorderWidth="1px"></asp:TextBox>
                                                            </td>
                                                            <td style="border: solid 0px White;" valign="middle">
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </EditItemTemplate>
                                            </asp:TemplateField>
                                            <asp:CommandField ButtonType="Link" EditText="Editar" HeaderText="Editar" ShowEditButton="true"
                                                HeaderStyle-Width="80px" ItemStyle-HorizontalAlign="Center" />
                                            <asp:CommandField ButtonType="Link" SelectText="Eliminar" HeaderText="Historial Envios"
                                                ShowSelectButton="true" HeaderStyle-Width="80px" ItemStyle-HorizontalAlign="Center" />
                                        </Columns>
                                    </asp:GridView>
                                </ContentTemplate>
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="btnCerrarSerachMaterial" />
                                    <asp:AsyncPostBackTrigger ControlID="grdMaterialesAcademicos" />
                                </Triggers>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                </table>
            </div>
            <br />
            <!-- DIV ARCHIVOS ADJUNTOS-->
            <cc1:RoundedCornersExtender ID="RoundedCornersExtender6" TargetControlID="divAdjunto"
                Radius="8" Corners="All" runat="server">
            </cc1:RoundedCornersExtender>
            <div id="divAdjunto" runat="server" class="roundedBox white" style="width: 900px;
                text-align: center;">
                <asp:UpdatePanel ID="upAdjunto" runat="server">
                    <ContentTemplate>
                    
                        <table width="890px" align="center">
                            <tr>
                                <td colspan="4" style="border-bottom: solid 1px Gray; text-align: left;">
                                    <p class="titAreas">
                                        Archivos adjuntos</p>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <table cellspacing="5" align="left">
                                        <tr>
                                            <td>
                                                <telerik:RadProgressManager runat="server" ID="RadProgressManager1" />
                                                <telerik:RadAsyncUpload runat="server" ID="AsyncUpload1" Localization-Remove="Eliminar" InputSize="60" OverwriteExistingFiles="true" HttpHandlerUrl="~/CustomHandler.ashx" AutoAddFileInputs="true" TemporaryFolder="c:\temp" AllowedFileExtensions="pdf" MultipleFileSelection="Automatic" OnFileUploaded="AsyncUpload1_FileUploaded" OnClientValidationFailed="validationFailed" InitialFileInputsCount="1" Localization-Select="Examinar" Width="500px" />
                                                <telerik:RadProgressArea runat="server" ID="RadProgressArea1" />                                                    
                                            </td>
                                            <td>
                                                <asp:ImageButton ID="btnAddAdjunto" runat="server" ImageUrl="~/Imagenes/bot_agregar.gif" />
                                            </td>                                            
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:GridView ID="grdAdjuntos" Width="100%" AutoGenerateColumns="false" CssClass="tablaMarco"
                                        runat="server" EmptyDataText="No hay archivos adjuntos." EmptyDataRowStyle-CssClass="GridHeaderStyle"
                                        AllowPaging="true" PageSize="4">
                                        <HeaderStyle CssClass="GridHeaderStyleSolapa" />
                                        <RowStyle CssClass="GridRowStyleSolapa" Height="10px" />
                                        <Columns>
                                            <asp:BoundField DataField="Descripcion" HeaderText="Descripción" />
                                            <asp:BoundField DataField="FechaCreacion" HeaderText="Fecha" ItemStyle-HorizontalAlign="Center"
                                                HeaderStyle-Width="70px" DataFormatString="{0:dd/MM/yyyy}" />
                                            <asp:CommandField ButtonType="Link" EditText="Eliminar" HeaderText="Eliminar PDF"
                                                ShowEditButton="true" HeaderStyle-Width="80px" ItemStyle-HorizontalAlign="Center" />
                                        </Columns>
                                    </asp:GridView>
                                </td>
                            </tr>
                        </table>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
            <br />
            <%--DIV USUARIOS--%>
            <cc1:RoundedCornersExtender ID="RoundedCornersExtender4" TargetControlID="divUsuarios"
                Radius="8" Corners="All" runat="server">
            </cc1:RoundedCornersExtender>
            <div id="divUsuarios" runat="server" class="roundedBox white" style="width: 900px;
                text-align: center;">
                <cc2:CuadroMensaje ID="loadingUsuarios" runat="server" UpdatePanelAsociado="upUsuarios" />
                <asp:UpdatePanel ID="upUsuarios" runat="server">
                    <ContentTemplate>
                        <table border="0" cellpadding="0" cellspacing="0" width="890px">
                            <tr>
                                <td colspan="4" style="border-bottom: solid 1px Gray; text-align: left;">
                                    <p class="titAreas">
                                        Usuarios</p>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <table cellspacing="5">
                                        <tr>
                                            <td>
                                                <asp:FileUpload ID="fuUsuarios" runat="server" Width="500px" />
                                            </td>
                                            <td>
                                                <asp:ImageButton ID="btnImportarUser" runat="server" ImageUrl="~/imagenes/bot_agregar.gif" />
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:GridView ID="grdUsuarios" Width="100%" AutoGenerateColumns="false" CssClass="tablaMarco"
                                        runat="server" EmptyDataText="No hay usuarios seleccionados." EmptyDataRowStyle-CssClass="GridHeaderStyle"
                                        AllowPaging="true" PageSize="4">
                                        <HeaderStyle CssClass="GridHeaderStyleSolapa" />
                                        <RowStyle CssClass="GridRowStyleSolapa" Height="10px" />
                                        <Columns>
                                            <asp:BoundField DataField="Nombre" HeaderText="Nombre" />
                                            <asp:BoundField DataField="Apellido" HeaderText="Apellido" />
                                            <asp:BoundField DataField="Login" HeaderText="login" />
                                            <asp:BoundField DataField="Programa" HeaderText="Programa" />
                                            <asp:BoundField DataField="anio" HeaderText="Año" HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center" />
                                            <asp:BoundField DataField="email" HeaderText="Email" />
                                        </Columns>
                                    </asp:GridView>
                                </td>
                            </tr>
                        </table>
                    </ContentTemplate>
                    <Triggers>
                        <asp:PostBackTrigger ControlID="btnImportarUser" />
                    </Triggers>
                </asp:UpdatePanel>
            </div>
        </div>
        <br />
        <cc1:RoundedCornersExtender ID="RoundedCornersExtender3" TargetControlID="divButton"
            Radius="8" Corners="All" runat="server">
        </cc1:RoundedCornersExtender>
        <div id="divButton" runat="server" class="roundedBox">
            <table align="center">
                <tr>
                    <td>
                        <asp:Button ID="btnEnviar" runat="server" Text="Enviar Documentos" />
                    </td>
                </tr>
            </table>
        </div>
    </div>
    <cc1:ModalPopupExtender ID="ModalPopupExtender1" BackgroundCssClass="modalBackground"
        TargetControlID="btnAddMaterialAcademico" PopupControlID="pnlAddMaterial" OkControlID="btnCerrarSerachMaterial"
        runat="server" />
    <asp:Panel ID="pnlAddMaterial" CssClass="messageBox" Width="990px" Height="510px"
        runat="server" Style="display: none;">
        <iframe id="IframeSerchMaterial" width="100%" height="480px" runat="server"></iframe>
        <br />
        <br />
        <asp:Button ID="btnCerrarSerachMaterial" ToolTip="Cerrar" Text="Cerrar" runat="server"
            OnClientClick="importarMaS()" />
    </asp:Panel>
     <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server"> 
          <script type="text/javascript"> 
          //<![CDATA[ 
               function validationFailed(sender, eventArgs) { 
                    alert("El archivo (" + eventArgs.get_fileName() + ") que está intentando subir, no está soportado por el DRM");
               } 
          //]]>
          </script> 
     </telerik:RadScriptBlock>  
       
</asp:Content>
