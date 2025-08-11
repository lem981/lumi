<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="GrillaEnvio.ascx.cs" 
    Inherits="Lumini.Controles.DRM.GrillaEnvio" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>
<%@ Register Src="../MensajeProcesando.ascx" TagName="CuadroMensaje" TagPrefix="cc2" %>
<%@ Register Src="../CuadroMensaje.ascx" TagName="CuadroMensaje" TagPrefix="uc3" %>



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

        function FileUpload_Error(sender, e) {
            
        }
        
        function FileUpload_Started(sender, args) {

            var filename = args.get_fileName(); 
            var ext = filename.substring(filename.lastIndexOf(".") + 1).toLowerCase();
            if (ext != 'pdf') {

                alert('Archivo con extensión no válida. Se admiten solo .pdf');
                throw new Exception();

            }
            return true;
        }

   

       
</script>



<asp:HiddenField runat="server" ID="hdnAdjuntosReady" Value="true" ViewStateMode="Enabled" />
 <div id="divMateriales" runat="server" class="roundedBox white" style="width: 100%;">
    <table width="100%" align="center">
        <tr>
            <td style="border-bottom: solid 1px Gray; text-align: left;">
                <p class="titAreas">
                    Materiales Académicos</p>
            </td>
        </tr>
        <tr>
            <td align="right">
                <asp:ImageButton ID="btnAddMaterialAcademico" runat="server" ImageUrl="~/Imagenes/bot_agregar.gif"  />
            </td>
        </tr>
        <tr>
            <td align="center">
                <cc2:CuadroMensaje ID="Upload1" runat="server" UpdatePanelAsociado="upMateriales" />
                <asp:UpdatePanel ID="upMateriales" runat="server">
                    <ContentTemplate>
                                <asp:GridView ID="grid" CssClass="tablaMarco" runat="server" AutoGenerateColumns="False" CellPadding="2" EmptyDataText="No se han seleccionado materiales." EmptyDataRowStyle-CssClass="GridHeaderStyle" 
                                            EnableModelValidation="True" OnRowCommand="grid_RowCommand" OnRowEditing="grid_RowEditing" OnRowCreated="grid_RowCreated"
                                            OnDataBound="grid_dataBound" Width="100%">
                                            <Columns>
                                                <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Wrap="true" HeaderStyle-HorizontalAlign="Center"
                                                    HeaderStyle-Wrap="false" ItemStyle-Width="9%" HeaderStyle-Width="9%">
                                                    <HeaderTemplate>
                                                        Tipo
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblTipo" runat="server" Text='<%# TruncarLabel(DataBinder.Eval(Container.DataItem,"Tipo"),5) %>'
                                                            ToolTip='<%# DataBinder.Eval(Container.DataItem,"Tipo") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Wrap="false" HeaderStyle-HorizontalAlign="Center"
                                                    HeaderStyle-Wrap="false" ItemStyle-Width="10%" HeaderStyle-Width="10%">
                                                    <HeaderTemplate>
                                                        Código
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodigo" runat="server" Text='<%# TruncarLabel(DataBinder.Eval(Container.DataItem,"Codigo"),10) %>'
                                                            ToolTip='<%# DataBinder.Eval(Container.DataItem,"Codigo") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Wrap="false" HeaderStyle-HorizontalAlign="Center"
                                                    HeaderStyle-Wrap="false" ItemStyle-Width="25%" HeaderStyle-Width="25%">
                                                    <HeaderTemplate>
                                                        Título
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <table style="border: none;">
                                                            <tr>
                                                                <td style="border: none;">
                                                                    <asp:Label ID="LabelTitulo" runat="server" Text='<%# TruncarLabel(DataBinder.Eval(Container.DataItem,"Titulo"),20) %>'
                                                                        ToolTip='<%# DataBinder.Eval(Container.DataItem,"Titulo") %>'></asp:Label>
                                                                </td>
                                                                <td style="border: none;">
                                                                    <asp:Image ID="imgGC" runat="server" Visible='<%# CheckGCImageVisible(Eval("EnAgregacion"),Eval("EnEliminacion")) %>'
                                                                        ImageUrl='<%# CheckGestionDeCambio(Eval("EnAgregacion"),Eval("EnEliminacion")) %>' ToolTip='<%# CheckGestionDeCambioTooltip(Eval("EnAgregacion"),Eval("EnEliminacion")) %>'
                                                                        Width="20px" Height="20px" />
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField   ItemStyle-HorizontalAlign="Center" runat="server" ItemStyle-Wrap="false" HeaderStyle-HorizontalAlign="Center" 
                                                    HeaderStyle-Wrap="false" ItemStyle-Width="10%" HeaderStyle-Width="10%">
                                                    <HeaderTemplate >
                                                        Copias
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <table style="border: none;">
                                                            <tr>
                                                                <td style="border: none;">
                                                                    <asp:Label ID="LabelCopias" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"Copias") %>'
                                                                        ToolTip='<%# DataBinder.Eval(Container.DataItem,"Copias") %>'></asp:Label>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Wrap="false" HeaderStyle-HorizontalAlign="Center"
                                                    HeaderStyle-Wrap="false" ItemStyle-Width="10%" HeaderStyle-Width="10%">
                                                    <HeaderTemplate>
                                                        Origen
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:Label ID="Label1" runat="server" Text='<%# TruncarLabel(DataBinder.Eval(Container.DataItem,"Origen"),20) %>'
                                                            ToolTip='<%# DataBinder.Eval(Container.DataItem,"Origen") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Wrap="false" HeaderStyle-HorizontalAlign="Center"
                                                    HeaderStyle-Wrap="false" ItemStyle-Width="3%" HeaderStyle-Width="3%">
                                                    <HeaderTemplate>
                                                        Adjuntar
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:ImageButton ID="btnAttach" runat="server" CssClass="attachGridLink" ImageUrl='<%#  !(CheckAdjuntoReady(Eval("NombreAdjunto"),Eval("AdjuntoOriginal"))) && (CheckAdjuntoActivo(Eval("Origen").ToString(), Eval("Tipo").ToString())) && (CheckLinkNull(Eval("LinkSingleClick")) ) ?  "~/Imagenes/EnvioDigital/icono_negro.png" :"~/Imagenes/EnvioDigital/icono_gris.png"  %>'
                                                            Enabled='<%#  !(CheckAdjuntoReady(Eval("NombreAdjunto"),Eval("AdjuntoOriginal"))) && CheckAdjuntoActivo(Eval("Origen").ToString(), Eval("Tipo").ToString())&& CheckLinkNull(Eval("LinkSingleClick")) && EdicionHabilitada()  %>'
                                                            CommandName="Adjuntar" CommandArgument='<%# Container.DataItemIndex %> '></asp:ImageButton>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Wrap="false" HeaderStyle-HorizontalAlign="Center"
                                                    HeaderStyle-Wrap="true" ItemStyle-Width="3%" HeaderStyle-Width="3%">
                                                    <HeaderTemplate>
                                                        Adjunto
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:Image ID="imgAdjunto" runat="server" ImageUrl='<%#  !CheckAdjuntoReady(Eval("NombreAdjunto"),Eval("AdjuntoOriginal"))&& CheckLinkNull(Eval("LinkSingleClick") ) || !CheckArchivoIESE(Eval("Origen"),Eval("IdSiplac"), Eval("Tipo")) ? "~/Imagenes/EnvioDigital/redcross.png"  : "~/Imagenes/EnvioDigital/tick.png" %> '
                                                            CssClass="imgAttachReady" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Wrap="false" HeaderStyle-HorizontalAlign="Center"
                                                    HeaderStyle-Wrap="true" ItemStyle-Width="24%" HeaderStyle-Width="24%">
                                                    <HeaderTemplate>
                                                        Archivo Adjunto
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <table style="border: none">
                                                            <tr>
                                                                <td style="border: none">
                                                                    <asp:HyperLink ID="btnAdjunto" runat="server" Text='<%# GetAttachName( Eval("NombreAdjunto"),Eval("AdjuntoOriginal"),Eval("Origen"),DataBinder.Eval(Container.DataItem,"Codigo")) %>'
                                                                        NavigateUrl='<%# BuildUrl(Eval("IdMaterial"), Container.DataItemIndex ,Eval("IdSiplac"), Eval("Origen"), Eval("Tipo").ToString()) %>'
                                                                        ToolTip='<%# GetTooltip(Eval("NombreAdjunto"),Eval("AdjuntoOriginal"),Eval("Origen"),Eval("Codigo")) %>' CssClass="attachLink"
                                                                        Target="_blank"></asp:HyperLink>
                                                                </td>
                                                                <td style="border: none">
                                                                    <asp:ImageButton ID="btnEliminarAdjunto" runat="server" Enabled='<%# EdicionHabilitada() %>' Visible='<%# (CheckAdjuntoReady(Eval("NombreAdjunto"),Eval("AdjuntoOriginal"))) && CheckAdjuntoActivo(Eval("Origen").ToString(), Eval("Tipo").ToString()) %>'
                                                                        ImageUrl="~/Imagenes/EnvioDigital/eliminar.png" CssClass="imgAttachReady" CommandName="EliminarAdjunto"
                                                                        CommandArgument='<%# Container.DataItemIndex %> ' />
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Wrap="false" HeaderStyle-HorizontalAlign="Center"
                                                    HeaderStyle-Wrap="true" ItemStyle-Width="10%" HeaderStyle-Width="20%">
                                                    <HeaderTemplate>
                                                        Link
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:HyperLink ID="btnLink" runat="server" Visible='<%#  CheckAdjuntoActivo(Eval("Origen").ToString(), Eval("Tipo").ToString()) && !(CheckLinkNull(Eval("LinkSingleClick")))  ? true : false  %>'
                                                            Text='<%# Eval("LinkSingleClick")!= null ? "LINK" : string.Empty  %>' Target="_blank"
                                                            ToolTip='<%# DataBinder.Eval(Container.DataItem,"LinkSingleClick") %>' NavigateUrl='<%# DataBinder.Eval(Container.DataItem,"LinkSingleClick") %>'
                                                            CssClass="attachLink"></asp:HyperLink>
                                                    </ItemTemplate>
                                                    <EditItemTemplate>
                                                        <asp:TextBox ID="txtLink" runat="server" Enabled='<%#  CheckAdjuntoActivo(Eval("Origen").ToString(), Eval("Tipo").ToString())&& !CheckAdjuntoReady(Eval("NombreAdjunto"),Eval("AdjuntoOriginal")) ? true : false  %>'
                                                            Text='<%# DataBinder.Eval(Container.DataItem,"LinkSingleClick") %>'></asp:TextBox>
                                                    </EditItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Wrap="false" HeaderStyle-HorizontalAlign="Center"
                                                    HeaderStyle-Wrap="true" ItemStyle-Width="6%" HeaderStyle-Width="6%">
                                                    <HeaderTemplate>
                                                        Editar
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:ImageButton ID="btnEditRow" CommandName="Edit" Enabled='<%# EdicionHabilitada() %>' Visible = '<%# CheckAdjuntoActivo(Eval("Origen").ToString(), Eval("Tipo").ToString()) %>' runat="server" CssClass="GridBtn"
                                                            ImageUrl="~/Imagenes/EnvioDigital/edit-29.png"></asp:ImageButton>
                                                    </ItemTemplate>
                                                    <EditItemTemplate>
                                                        <asp:ImageButton ID="btnSaveRow" OnClick="SaveButton_Click" runat="server" ImageUrl="~/Imagenes/EnvioDigital/Save.png"
                                                            CssClass="GridBtn" />
                                                        <asp:ImageButton ID="btnCancelRow" OnClick="CancelButton_Click" runat="server" ImageUrl="~/Imagenes/EnvioDigital/cancel.png"
                                                            CssClass="GridBtn" />
                                                    </EditItemTemplate>
                                                </asp:TemplateField>
                                           
                                                <asp:TemplateField HeaderStyle-Width="200px" ItemStyle-HorizontalAlign="Center">
                                                    <HeaderTemplate>
                                                        Eliminar
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:ImageButton ID="btnEliminar" runat="server"  ImageUrl="~/Imagenes/EnvioDigital/eliminar.png" Enabled='<%# EdicionHabilitada() %>'
                                                         CssClass="imgAttachReady" CommandName="Eliminar" CommandArgument='<%# Container.DataItemIndex %> ' />
                                                    </ItemTemplate>
                                               </asp:TemplateField>
                                            </Columns>
                                           
                                            <HeaderStyle CssClass="GridHeaderStyleSolapa" />
                                            <RowStyle CssClass="GridRowStyleSolapa" Height="10px" />
                                        </asp:GridView>
       

                    </ContentTemplate>
                    <Triggers>
                        <asp:AsyncPostBackTrigger ControlID="btnCerrarSerachMaterial" />
                        <asp:AsyncPostBackTrigger ControlID="grid" />
                    </Triggers>
                </asp:UpdatePanel>
            </td>
        </tr>
    </table>
</div>

<!-- DIV ARCHIVOS ADJUNTOS-->
<cc1:RoundedCornersExtender ID="RoundedCornersExtender6" TargetControlID="divAdjunto"
    Radius="8" Corners="All" runat="server">
</cc1:RoundedCornersExtender>
<div id="divAdjunto" runat="server" class="roundedBox white" style="width: 100%; text-align: center;">
    <asp:UpdatePanel ID="upAdjunto" runat="server">
        <ContentTemplate>

                    
            <table width="100%" align="center">
                <tr>
                    <td style="border-bottom: solid 1px Gray; text-align: left;">
                        <p class="titAreas">
                            Materiales Adjuntos</p>
                    </td>
                </tr>
                <tr>
                    <td>
                        <table cellspacing="5" align="left">
                            <tr>
                                <td>
                                    <cc1:AsyncFileUpload ID="fileUploadMaterial" runat="server" ThrobberID="ThrobberImg" 
                                            Width="400px" 
                                            OnUploadedComplete="fileUpload_Complete" 
                                            OnClientUploadStarted="FileUpload_Started" 
                                            OnClientUploadError = "FileUpload_Error"
                                            CompleteBackColor="#009933" 
                                            ErrorBackColor="#cd0a0a" /> 
                                     <asp:Image runat="server" ID="ThrobberImg" src="/Imagenes/EnvioDigital/loading.gif"
                                        Style="width: 35px; height: 35px" alt="loading" />
                                    <asp:Button ID="btnUpload" runat="server" Text="Agregar" OnClick="btnUpload_Click"  />&nbsp;&nbsp;
                                               
                                </td>                                 
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:GridView ID="grdAdjuntos" Style="margin-top: 10px;" Width="100%" AutoGenerateColumns="false" CssClass="tablaMarco"   OnDataBound="grdMaterialesAdjuntos_dataBound" OnRowCommand="grdMaterialesAdjuntos_RowCommand"
                            runat="server" EmptyDataText="No se han seleccioando materiales adjuntos." EmptyDataRowStyle-CssClass="GridHeaderStyle" 
                            AllowPaging="true" PageSize="4">
                            <HeaderStyle CssClass="GridHeaderStyleSolapa" />
                            <RowStyle CssClass="GridRowStyleSolapa" Height="10px" />
                            <Columns>

                                <asp:TemplateField HeaderStyle-Width="200px" ItemStyle-HorizontalAlign="Center">
                                    <HeaderTemplate>
                                        Titulo
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:HyperLink ID="btnAdjunto2" runat="server" Text='<%# Eval("Titulo")%>'
                                                                        NavigateUrl='<%# BuildUrlAdjunto(Eval("IdMaterial"), Container.DataItemIndex) %>'
                                                                        CssClass="attachLink"
                                                                        Target="_blank"></asp:HyperLink>

                                        
                                          
                                        <asp:Image ID="imgGC" runat="server" Visible='false'
                                                ImageUrl='~/Imagenes/EnvioDigital/falta-icono-6797-64.png' ToolTip='Material Adjunto Eliminado'
                                                Width="20px" Height="20px" />
                                       
                                    </ItemTemplate>
                                </asp:TemplateField>
                              
                                <asp:TemplateField HeaderStyle-Width="200px" ItemStyle-HorizontalAlign="Center">
                                    <HeaderTemplate>
                                        Archivo
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                         <asp:Image ID="Pdf" Width="20px" Height="20px"  runat="server" ImageUrl="~/Imagenes/EnvioDigital/pdf.png" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                 <asp:TemplateField HeaderStyle-Width="200px" ItemStyle-HorizontalAlign="Center">
                                    <HeaderTemplate>
                                        Eliminar
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:ImageButton ID="btnEliminar" runat="server"   ImageUrl="~/Imagenes/EnvioDigital/eliminar.png" Enabled='<%# EdicionHabilitada() %>'
                                         CssClass="imgAttachReady" CommandName="Eliminar" CommandArgument='<%# Container.DataItemIndex %> ' />
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
</div>

<cc1:ModalPopupExtender ID="ModalPopupMessageBox2" runat="server" TargetControlID="btnfakeBis1"
    CancelControlID="btnCerrar1" PopupControlID="pnlMessageBox2" BackgroundCssClass="modalBackground"
     />
<asp:Button ID="btnfakeBis1" runat="server" Style="display: none" />
<asp:Panel ID="pnlMessageBox2" CssClass="messageBox" runat="server" Style="display: none;">
    <asp:UpdatePanel runat="server" UpdateMode="Conditional"  ID="upMensaje2">
        <ContentTemplate>
            <asp:Literal runat="server" ID="lblMessageError2"></asp:Literal>
            <br />
            <br />            
        </ContentTemplate>
    </asp:UpdatePanel>
    <input type="button" id="btnCerrar1" value="Cerrar" runat="server" />
</asp:Panel>

<cc1:ModalPopupExtender ID="ModalPopupExtender1" BackgroundCssClass="modalBackground"
        TargetControlID="btnAddMaterialAcademico" PopupControlID="pnlAddMaterial" runat="server" />
<asp:Panel ID="pnlAddMaterial" CssClass="messageBox" Width="990px" Height="510px"
    runat="server" Style="display: none;">
    <iframe id="IframeSerchMaterial" src="../../BusquedaMaterialAcademico.aspx?ocultarHeader=1&busquedaasignacion=1&isDRMmanual=1" width="100%" height="480px" runat="server"></iframe>
    <br />
    <br />
    <asp:Button ID="btnCerrarSerachMaterial" OnClick="btnCerrarSerachMaterial_Click" ToolTip="Cerrar" Text="Cerrar" runat="server" />
</asp:Panel>

<asp:Button ID="btnShowUpload" runat="server"   Style="display: none;"/>
<cc1:ModalPopupExtender ID="mdpextUpload" BackgroundCssClass="popUpBackground" runat="server"
    TargetControlID="btnShowUpload" PopupControlID="uploadPanel">
</cc1:ModalPopupExtender>


 <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server"> 
    <script type="text/javascript"> 
    //<![CDATA[
        function validationFailed(sender, eventArgs) {
            alert("El archivo (" + eventArgs.get_fileName() + ") que está intentando subir, no está soportado por el DRM");
        }

    //]]>
    </script> 
</telerik:RadScriptBlock>  
 



 



