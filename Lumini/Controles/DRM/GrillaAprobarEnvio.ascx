<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="GrillaAprobarEnvio.ascx.cs"
    Inherits="Lumini.Controles.DRM.GrillaAprobarEnvio" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<script type="text/javascript">
    function HideTextBox(ddl, txt) {
        if ($('#' + ddl).val() != '1')
            $('#' + txt).prop('disabled', true);
        else
            $('#' + txt).prop('disabled', false);
    }
    </script>

<asp:UpdatePanel UpdateMode="Always" runat="server" ID="updatePanelFiltros">
    <ContentTemplate>
        <div id="controlGrilla" style="padding-left: 10px; padding-right: 10px; padding-top: 10px;
            padding-bottom: 20px; width: 98%;">
            <asp:GridView ID="gridAprobarEnvio" runat="server" ShowHeaderWhenEmpty="true" AutoGenerateColumns="False"
                CellPadding="2" EnableModelValidation="True" Width="100%" OnRowCommand="gridAprobarEnvio_rowCommand"
               >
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
                            Descripción
                        </HeaderTemplate>
                        <ItemTemplate>
                            <%# DataBinder.Eval(Container.DataItem,"Descripcion") %>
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
                            Estado
                        </HeaderTemplate>
                        <ItemTemplate>
                            <%# DataBinder.Eval(Container.DataItem,"estado.Nombre") %>
                        </ItemTemplate>
                    </asp:TemplateField>
                 
                    <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Wrap="false" HeaderStyle-HorizontalAlign="Center"
                        HeaderStyle-Wrap="false">
                        <HeaderTemplate>
                            Aprobar
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:Button ID="btnAprobar" runat="server" Text="Aprobar" CommandName="Aprobar" Enabled="true" CommandArgument='<%# DataBinder.Eval(Container.DataItem,"IdEnvio") %>' />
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

        <asp:Panel ID="pnlRechazo" runat="server" Style="display: none; height:180px; overflow:auto;" CssClass="popUpPanelRechazo" >
        <asp:UpdatePanel ID="popUpRechazoUpdatePanel" runat="server" UpdateMode="Conditional">
    <ContentTemplate>
            <div class="popUpHeaderRechazo" Style=" width:100%;">
                <asp:Label runat="server" Text="" ID="lblPopUpHeader" CssClass="popUpHeaderLabel"></asp:Label>
            </div>
            <table style="width: 100%; padding-top: 10px; padding-bottom: 10px; padding-left: 5px;
                padding-right: 5px;" cellpadding="5px">
               
                <tr>
                    <td style="width: 10%">
                        Comentario:
                    </td>
                    <td>
                        <asp:TextBox ID="txtComentarioGeneral" runat="server" Width="97%" Height="80px" TextMode="MultiLine"></asp:TextBox>
                    </td>
                </tr>

             </table>

             <table style="width: 50%; margin:auto; margin-top: 10px;" >
                    <tr>
                        <td colspan="4" style="text-align: center; ">
                            <asp:Button ID="btnRechazar" runat="server" Text="Rechazar" Width="80px" OnClick="btnRechazar_onClick" />
                    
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
