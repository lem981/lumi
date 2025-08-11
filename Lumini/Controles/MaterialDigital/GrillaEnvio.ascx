<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="GrillaEnvio.ascx.cs"
    Inherits="Lumini.Controles.MaterialDigital.GrillaEnvio" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>

<asp:HiddenField runat="server" ID="hdnAdjuntosReady" Value="true" ViewStateMode="Enabled" />

<div id="materialAdjunto" runat ="server" style="width: 75%; margin-bottom: 10px; margin-top: 10px;">

    <table cellspacing="5" cellpadding="4" id="tableZoom" runat="server">
        <tr>
            <td class="titleHeader">
                LINK OneDrive:
            </td>
            <td>
                <asp:TextBox ID="txtLinkOneDrive" runat="server" style="width:530px; padding: 2px; font-size: 12px;" />
            </td>
        </tr>
        <tr>
            <td class="titleHeader" style="padding-top:20px;">
                Acceso a Zoom:
            </td>
            <td style="padding-top:20px;">
                <asp:TextBox ID="txtUrlAulaVirtual" runat="server" TextMode="MultiLine" style="width:530px; height:45px; padding: 2px; font-size: 12px; background-color: #eef1f6;"  Enabled="False"/>
            </td>
        </tr>
        <tr>
            <td class="titleHeader" style="padding-top:20px;">
                Código:
            </td>
            <td style="padding-top:20px;">
                <asp:TextBox ID="txtPasswordAulaVirtual" runat="server" TextMode="SingleLine" style="font-size: 12px; background-color: #eef1f6;" Enabled="False"/>
            </td>
        </tr>
    </table>
    <table cellspacing="5" cellpadding="4" style="margin-top:20px;" id="tableAdjunto" runat="server">
        <tr>
            <td class="titleHeader">
                Material Extracurricular:
            </td>
            <td>
                <cc1:AsyncFileUpload ID="fileUploadMaterialAdjunto" runat="server" ThrobberID="Throbber" ErrorBackColor="#ff0000" 
                    Width="350px" OnUploadedComplete="fileUpload_Complete" OnClientUploadStarted="FileUploadExtracurricular_Started" OnClientUploadError = "FileUploadExtracurricular_Error"
                    CompleteBackColor="#009933" />

                <asp:HyperLink ID="btnAdjuntoExtra" runat="server" Visible="false" CssClass="attachLink" Font-Size="Small" Target="_blank"></asp:HyperLink>
                  
            </td>
            <td>
                <asp:Image runat="server" ID="Throbber" src="/Imagenes/EnvioDigital/loading.gif"
                    Style="width: 15px; height: 15px" alt="loading" />
            </td>
            <td>
                <asp:Button runat="server" ID="btnCargarMaterialAdjunto" Text="Cargar archivo" OnClick="btnCargarMaterialAdjunto_Click"
                    Width="120px" CssClass="btnCargarMaterialAdjunto" />
                <asp:ImageButton runat="server" ID="btnEliminarMaterialAdjunto" ImageUrl="~/Imagenes/EnvioDigital/eliminar.png"
                    ToolTip="Eliminar Adjunto" OnClick="btnEliminarMaterialAdjunto_Click" Visible="false"  Style="width: 14px; height: 13px"
                    CssClass="btnEliminarAdjunto" />
            </td>
        </tr>
        <tr>
            <td colspan="4">
                <asp:Label ID="lblMesajeCargarArchivo" runat="server" Text="Presione el botón cargar archivo  luego de elegirlo, para hacer efectiva la carga."
                    CssClass="lblAdvertenciaArchivo"></asp:Label>
            </td>
        </tr>
    </table>
</div>
<asp:Repeater ID="mainRepeater" runat="server">
    <ItemTemplate>
        <asp:Label ID="lblBloqueDate" runat="server" Text=' <%# string.Format("{0:dddd, dd \\de MMMM \\de yyyy}",Eval("Header")) %>'
            CssClass="bloqueFecha"></asp:Label>
        <asp:Repeater ID="bloquesRepeater" runat="server" DataSource='<%# Eval("Bloques") %>'>
            <ItemTemplate>
                <table style="margin-left: 10px; margin-top: 5px; margin-bottom: 10px; width: 100%">
                    <thead>
                        <th style="text-align: left;">
                            <asp:Label ID="lblTurnoMateria" runat="server" Text='<%# String.Format("{0} , {1}", GetTurno(Convert.ToInt32(Eval("Turno"))), Eval("Materia")) %>'
                                CssClass="lblTurno"></asp:Label>
                        </th>
                    </thead>
                    <tr>
                    <td style="text-align:left;font-size:10pt;padding:3px;">
                        <asp:Label ID="lblSinMaterial" runat="server" Text='Bloque Sin Material' Visible='<%# CheckSinMaterial(Eval("Actividades")) %>' ></asp:Label>
                    </td>
                    </tr>
                    <asp:Repeater ID="actividadesRepeater" OnItemDataBound="actividadesRepeater_ItemDataBound"
                        runat="server" DataSource='<%# Eval("Actividades") %>'>
                        <ItemTemplate>
                            <tbody>
                                <tr>
                                    <td>
                                        
                                        <asp:GridView ID="grid" runat="server" AutoGenerateColumns="False" CellPadding="2"
                                            EnableModelValidation="True" OnRowEditing="GridView_RowEditing" OnRowCommand="gdvEnvio_RowCommand"
                                            OnDataBound="gridMateriales_dataBound" Width="100%">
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
                                                                    <asp:Label ID="Label1" runat="server" Text='<%# TruncarLabel(DataBinder.Eval(Container.DataItem,"Titulo"),20) %>'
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
                                                <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Wrap="false" HeaderStyle-HorizontalAlign="Center"
                                                    HeaderStyle-Wrap="false" ItemStyle-Width="10%" HeaderStyle-Width="10%">
                                                    <HeaderTemplate>
                                                        Origen
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" Text='<%# TruncarLabel(DataBinder.Eval(Container.DataItem,"Origen"),20) %>'
                                                            ToolTip='<%# DataBinder.Eval(Container.DataItem,"Origen") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Wrap="false" HeaderStyle-HorizontalAlign="Center"
                                                    HeaderStyle-Wrap="false" ItemStyle-Width="3%" HeaderStyle-Width="3%">
                                                    <HeaderTemplate>
                                                        Adjuntar
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:ImageButton ID="btnAttach" runat="server" CssClass="attachGridLink" ImageUrl='<%#  !(CheckAdjuntoReady(Eval("NombreAdjunto"),Eval("AdjuntoOriginal"))) && (CheckAdjuntoActivo(Eval("Origen").ToString(), Eval("Tipo").ToString())) && (CheckLinkNull(Eval("LinkSingleClick"))) ?  "~/Imagenes/EnvioDigital/icono_negro.png" :"~/Imagenes/EnvioDigital/icono_gris.png"  %>'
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
                                                        <asp:Image ID="imgAdjunto" runat="server" ImageUrl='<%#  !CheckAdjuntoReady(Eval("NombreAdjunto"),Eval("AdjuntoOriginal")) && CheckLinkNull(Eval("LinkSingleClick") ) ? "~/Imagenes/EnvioDigital/redcross.png"  : "~/Imagenes/EnvioDigital/tick.png" %> '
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
                                                                        NavigateUrl='<%# BuildUrl(Eval("ReferenciaAlDocumento"),Eval("IdSiplac"),Eval("Origen"), Eval("Tipo").ToString()) %>'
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
                                                        <asp:ImageButton ID="btnEditRow" CommandName="Edit" Enabled='<%# EdicionHabilitada() %>' runat="server" CssClass="GridBtn"
                                                            ImageUrl="~/Imagenes/EnvioDigital/edit-29.png"></asp:ImageButton>
                                                    </ItemTemplate>
                                                    <EditItemTemplate>
                                                        <asp:ImageButton ID="btnSaveRow" OnClick="SaveButton_Click" runat="server" ImageUrl="~/Imagenes/EnvioDigital/Save.png"
                                                            CssClass="GridBtn" />
                                                        <asp:ImageButton ID="btnCancelRow" OnClick="CancelButton_Click" runat="server" ImageUrl="~/Imagenes/EnvioDigital/cancel.png"
                                                            CssClass="GridBtn" />
                                                    </EditItemTemplate>
                                                </asp:TemplateField>
                                                <%--<asp:TemplateField ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                                    ItemStyle-Width="3%" HeaderStyle-Width="3%">
                                                    <HeaderTemplate>
                                                        Enviado
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:Image ID="imgEnviado" runat="server" ImageUrl='<%# Boolean.Parse(DataBinder.Eval(Container.DataItem,"enviado").ToString())? "~/Imagenes/EnvioDigital/tick.png": "~/Imagenes/EnvioDigital/redcross.png" %>'
                                                            Width="20px" Height="20px" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField   ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="3%" HeaderStyle-Width="3%" >
                                                <HeaderTemplate>
                                                    GC
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <asp:Image ID="imgGC" runat="server" Visible='<%# CheckGCImageVisible(Eval("EnAgregacion"),Eval("EnEliminacion")) %>' ImageUrl='<%# CheckGestionDeCambio(Eval("EnAgregacion"),Eval("EnEliminacion")) %>'   Width="20px" Height="20px" />
                                                </ItemTemplate>
                                                </asp:TemplateField>--%>
                                            </Columns>
                                            <HeaderStyle CssClass="gridHeader" />
                                            <RowStyle CssClass="gridRow" />
                                        </asp:GridView>
                                    </td>
                                </tr>
                            </tbody>
                        </ItemTemplate>
                    </asp:Repeater>
                </table>
            </ItemTemplate>
        </asp:Repeater>
    </ItemTemplate>
</asp:Repeater>
<asp:Button ID="btnShowUpload" runat="server" Style="display: none;" />
<cc1:ModalPopupExtender ID="mdpextUpload" BackgroundCssClass="popUpBackground" runat="server"
    TargetControlID="btnShowUpload" PopupControlID="uploadPanel">
</cc1:ModalPopupExtender>
