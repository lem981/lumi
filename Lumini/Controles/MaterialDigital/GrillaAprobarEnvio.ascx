<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="GrillaAprobarEnvio.ascx.cs"
    Inherits="Lumini.Controles.MaterialDigital.GrillaAprobarEnvio" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<script type="text/javascript">
    function HideTextBox(ddl, txt) {
        if ($('#' + ddl).val() != '1')
            $('#' + txt).prop('disabled', true);
        else
            $('#' + txt).prop('disabled', false);
    }
    </script>
<asp:HiddenField ID="hdnSecretaria" runat="server" />
<asp:UpdatePanel UpdateMode="Always" runat="server" ID="updatePanelFiltros">
    <ContentTemplate>
        <div id="controlGrilla" style="padding-left: 10px; padding-right: 10px; padding-top: 10px;
            padding-bottom: 20px; width: 98%;">
            <asp:GridView ID="gridAprobarEnvio" runat="server" ShowHeaderWhenEmpty="true" AutoGenerateColumns="False"
                CellPadding="2" EnableModelValidation="True" Width="100%" OnRowCommand="gridAprobarEnvio_rowCommand"
                OnDataBound="gridAprobar_databound">
                <Columns>
                    <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Wrap="false" HeaderStyle-HorizontalAlign="Center"
                        HeaderStyle-Wrap="false">
                        <HeaderTemplate>
                            ID Envío
                        </HeaderTemplate>
                        <ItemTemplate>
                            <%# DataBinder.Eval(Container.DataItem,"IdEnvio") %>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Wrap="false" HeaderStyle-HorizontalAlign="Center"
                        HeaderStyle-Wrap="true">
                        <HeaderTemplate>
                            Fecha Creación
                        </HeaderTemplate>
                        <ItemTemplate>
                            <%# DataBinder.Eval(Container.DataItem,"FechaCreacion") %>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Wrap="false" HeaderStyle-HorizontalAlign="Center"
                        HeaderStyle-Wrap="false">
                        <HeaderTemplate>
                            Usuario Creación
                        </HeaderTemplate>
                        <ItemTemplate>
                            <%# DataBinder.Eval(Container.DataItem,"UsuarioCreacion") %>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Wrap="true" HeaderStyle-HorizontalAlign="Center"
                        HeaderStyle-Wrap="false">
                        <HeaderTemplate>
                            Programa
                        </HeaderTemplate>
                        <ItemTemplate>
                            <%# DataBinder.Eval(Container.DataItem,"Programa") %>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Wrap="true" HeaderStyle-HorizontalAlign="Center"
                        HeaderStyle-Wrap="false">
                        <HeaderTemplate>
                            Edición
                        </HeaderTemplate>
                        <ItemTemplate>
                            <%# DataBinder.Eval(Container.DataItem,"Edicion") %>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Wrap="true" HeaderStyle-HorizontalAlign="Center"
                        HeaderStyle-Wrap="false">
                        <HeaderTemplate>
                            Módulo
                        </HeaderTemplate>
                        <ItemTemplate>
                            <%# DataBinder.Eval(Container.DataItem,"Modulo") %>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Wrap="true" HeaderStyle-HorizontalAlign="Center"
                        HeaderStyle-Wrap="false">
                        <HeaderTemplate>
                            Materia
                        </HeaderTemplate>
                        <ItemTemplate>
                            <%# DataBinder.Eval(Container.DataItem,"Materia") %>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Wrap="true" HeaderStyle-HorizontalAlign="Center"
                        HeaderStyle-Wrap="false">
                        <HeaderTemplate>
                            Link
                        </HeaderTemplate>
                        <ItemTemplate>
                            <a id="linkFrontEnd" href='<%# DataBinder.Eval(Container.DataItem,"LinkFrontEnd") %>' target="_blank" class="attachLink" title='<%#DataBinder.Eval(Container.DataItem,"LinkFrontEnd") %>' ><%# TruncarLabel(DataBinder.Eval(Container.DataItem,"LinkFrontEnd"),20) %></a>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Wrap="false" HeaderStyle-HorizontalAlign="Center"
                        HeaderStyle-Wrap="false">
                        <HeaderTemplate>
                            Gestión De Cambio
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:Image ID="imgGC" runat="server" ImageUrl="~/Imagenes/EnvioDigital/advertencia.png"
                                Visible='<%# Boolean.Parse(Eval("GestionDeCambioPendiente").ToString()) %>' Width="20px"
                                Height="20px" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Wrap="false" HeaderStyle-HorizontalAlign="Center"
                        HeaderStyle-Wrap="false">
                        <HeaderTemplate>
                            Estado
                        </HeaderTemplate>
                        <ItemTemplate>
                            <%# DataBinder.Eval(Container.DataItem,"estado.Nombre") %>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Wrap="false" HeaderStyle-HorizontalAlign="Center"
                        HeaderStyle-Wrap="false">
                        <HeaderTemplate>
                            Pre-Aprobar
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:Button ID="btnPreAprobacion" runat="server" Text="Solicitar Pre-Aprobación"
                                CommandName="Revision" Enabled='<%# DataBinder.Eval(Container.DataItem,"Estado.Nombre").ToString()!="Pre Aprobacion Confirmada" %>'
                                CommandArgument='<%# DataBinder.Eval(Container.DataItem,"IdEnvio") %>' Width="155px" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Wrap="false" HeaderStyle-HorizontalAlign="Center"
                        HeaderStyle-Wrap="false">
                        <HeaderTemplate>
                            Aprobar
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:Button ID="btnAprobar" runat="server" Text="Aprobar" CommandName="Aprobar" Enabled='<%# !Boolean.Parse(Eval("GestionDeCambioPendiente").ToString()) %>' CommandArgument='<%# DataBinder.Eval(Container.DataItem,"IdEnvio") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Wrap="false" HeaderStyle-HorizontalAlign="Center"
                        HeaderStyle-Wrap="false">
                        <HeaderTemplate>
                            Rechazar
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:ImageButton ID="btnRechazar" runat="server" Width="20px" Height="20px" ImageUrl="~/Imagenes/EnvioDigital/eliminar.png"
                                CommandName="Rechazar" CommandArgument='<%# DataBinder.Eval(Container.DataItem,"IdEnvio") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
                <EmptyDataTemplate>
                    <asp:Label ID="lblEmpty" runat="server" Text="No se encontraron resultados"></asp:Label>
                </EmptyDataTemplate>
                <HeaderStyle CssClass="gridHeader" />
                <RowStyle CssClass="gridRow" />
                <EmptyDataRowStyle CssClass="gridRowEmpty" />
            </asp:GridView>
        </div>
    </ContentTemplate>
</asp:UpdatePanel>

        <asp:Panel ID="pnlRechazo" runat="server" Style="display: none;" CssClass="popUpPanelRechazo">
        <asp:UpdatePanel ID="popUpRechazoUpdatePanel" runat="server" UpdateMode="Conditional">
    <ContentTemplate>
            <div class="popUpHeaderRechazo">
                <asp:Label runat="server" Text="" ID="lblPopUpHeader" CssClass="popUpHeaderLabel"></asp:Label>
            </div>
            <table style="width: 100%; padding-top: 10px; padding-bottom: 10px; padding-left: 5px;
                padding-right: 5px;" cellpadding="5px">
                <asp:Repeater ID="MotivosRepeater" runat="server" OnItemDataBound="motivosRepeater_dataBound">
                    <ItemTemplate>
                        <tr>
                            <td style="text-align: left; width: 25%;">
                                <asp:Label runat="server" ID="lblMotivo" CssClass="popUpText" Text='<%# DataBinder.Eval(Container.DataItem,"Descripcion") %>'></asp:Label>
                            </td>
                            <td style="width: 20%;">
                                <asp:DropDownList ID="ddlEstado" runat="server" Width="155px">
                                    <asp:ListItem Text="Seleccionar Estado" Value="-1"></asp:ListItem>
                                    <asp:ListItem Text="Aprobado" Value="0"></asp:ListItem>
                                    <asp:ListItem Text="Rechazado" Value="1"></asp:ListItem>
                                </asp:DropDownList>
                            </td>
                            <td style="width: 15%">
                                Comentario:
                            </td>
                            <td style="width: 40%">
                                <asp:TextBox TextMode="MultiLine" ID="txtComentario" runat="server" Width="350px"
                                    Height="80px" Enabled="false"></asp:TextBox>
                            </td>
                        </tr>
                    </ItemTemplate>
                </asp:Repeater>
                <tr>
                    <td>
                        Comentario:
                    </td>
                    <td colspan="3">
                        <asp:TextBox ID="txtComentarioGeneral" runat="server" Width="97%" Height="80px" TextMode="MultiLine"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td colspan="2" style="text-align: right; padding: 2px;">
                        <asp:Button ID="btnRechazar" runat="server" Text="Rechazar" Width="80px" OnClick="btnRechazar_onClick" />
                    </td>
                    <td colspan="2" style="text-align: left; padding: 2px;">
                        <asp:Button ID="btnPopUpClose" runat="server" Text="Cancelar" Width="80px" OnClick="btnPopUpClose_click" />
                    </td>
                </tr>
            </table>
                </ContentTemplate>
</asp:UpdatePanel>
        </asp:Panel>
        <cc1:ModalPopupExtender ID="popUpExtenderRechazo" runat="server" TargetControlID="popUpButton"
            PopupControlID="pnlRechazo" BackgroundCssClass="popUpBackground" Drag="false"
            CancelControlID="btnPopUpClose" />
        <asp:Button ID="popUpButton" runat="server" Style="display: none" />


<asp:Panel ID="pnlPreAprobacion" runat="server" Style="display: none;" CssClass="popUpPanel popUpPanelPreAprobacion">
    <asp:UpdatePanel ID="popUpUpdatePanelPreAprobacion" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <div class="popUpHeader">
                <asp:Label runat="server" ID="Label1" CssClass="popUpHeaderLabel" Text="Solicitar Pre-Aprobación"></asp:Label>
            </div>
            <table style="width: 100%; height: 80%; margin-top: 10px;">
                <tr>
                    <td colspan="2">
                        Seleccione una secretaria para solicitar Pre-Aprobación del envío
                    </td>
                </tr>
                <tr>
                    <td>
                        Secretaria:
                    </td>
                    <td>
                        <asp:DropDownList ID="ddlSecretarias" runat="server" Width="200px" DataTextField="NombreCompleto" AutoPostBack="true"
                            DataValueField="DataValue">
                            <asp:ListItem Text="Seleccionar Secretaria" Value="0"></asp:ListItem>
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td style="width: 20%">
                        Comentarios:
                    </td>
                    <td style="width: 80%">
                        <asp:TextBox ID="txtComentarioPreAprobacion" runat="server" TextMode="MultiLine"
                            Height="200px" Width="99%"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td style="text-align: right">
                        <asp:Button ID="btnSolicitarPreAprobacion" runat="server" Width="150px" Text="Solicitar Pre-Aprobación"
                            OnClick="btnSolicitarPreAprobacion_click" />
                    </td>
                    <td style="text-align: left">
                        <asp:Button ID="btnPopUpPreAprobacionClose" runat="server" Width="100px" Text="Cancelar" OnClick="btnPopUpPreAprobacionClose_Click" />
                    </td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Panel>
<cc1:ModalPopupExtender ID="popUpExtenderPreAprobacion" runat="server" TargetControlID="popUpButtonPA"
    PopupControlID="pnlPreAprobacion" BackgroundCssClass="popUpBackground" Drag="false"
    CancelControlID="btnPopUpPreAprobacionClose" />
<asp:Button ID="popUpButtonPA" runat="server" Style="display: none" />
<asp:UpdatePanel ID="popUpUpdatePanelError" runat="server" UpdateMode="Conditional">
    <ContentTemplate>
        <asp:Panel ID="pnlMensajeError" runat="server" Style="display: none;" CssClass="popUpPanel">
            <div class="popUpHeader">
                <asp:Label runat="server" Text="Error" ID="lblErrorHeader" CssClass="popUpHeaderLabel"></asp:Label>
            </div>
            <table style="width: 100%;">
                <tr>
                    <td style="padding: 10px 2px 10px 2px; text-align: center;" colspan="2">
                        <asp:Label runat="server" ID="lblPopUpError" CssClass="popUpText"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td colspan="2" style="text-align: center; padding: 2px;">
                        <asp:Button ID="btnAceptarError" runat="server" UseSubmitBehavior="false" Text="Cerrar"
                            Width="80px" />
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <cc1:ModalPopupExtender ID="popUpExtenderError" runat="server" TargetControlID="btnErrorHdn"
            PopupControlID="pnlMensajeError" BackgroundCssClass="popUpBackground" Drag="false"
            OkControlID="btnAceptarError" />
        <asp:Button ID="btnErrorhdn" runat="server" Style="display: none" />
    </ContentTemplate>
</asp:UpdatePanel>
