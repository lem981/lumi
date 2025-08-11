<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="GrillaConsultaEnvio.ascx.cs" Inherits="Lumini.Controles.MaterialDigital.GrillaConsultaEnvio" %>

 
 <%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

 
  
<asp:UpdatePanel UpdateMode="Always" runat="server" ID="updatePanelFiltros">
    <ContentTemplate>
<div id="controlGrilla" style="padding-left:10px;padding-right:10px;padding-top:10px;padding-Bottom:20px;width:98%;">
<asp:GridView ID="gridConsultaEnvio" runat="server" ShowHeaderWhenEmpty="true" AutoGenerateColumns="False" CellPadding="2" EnableModelValidation="True" Width="100%" OnRowCommand="gridConsultaEnvio_rowCommand"  >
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
            <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Wrap="false" HeaderStyle-HorizontalAlign="Center"
                HeaderStyle-Wrap="false">
                <HeaderTemplate>
                    Módulo
                </HeaderTemplate>
                <ItemTemplate>
                    <%# DataBinder.Eval(Container.DataItem,"Modulo") %>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Wrap="false" HeaderStyle-HorizontalAlign="Center"
                HeaderStyle-Wrap="false">
                <HeaderTemplate>
                  Materia
                </HeaderTemplate>
                <ItemTemplate>
                    <%# DataBinder.Eval(Container.DataItem,"Materia") %>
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
             <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Wrap="false" HeaderStyle-HorizontalAlign="Center"
                HeaderStyle-Wrap="false">
                <HeaderTemplate>
                    Se muestra en
                </HeaderTemplate>
                <ItemTemplate>
                    <%# DataBinder.Eval(Container.DataItem,"GetDescripcionCampusVirtual") %>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Wrap="false" HeaderStyle-HorizontalAlign="Center"
                HeaderStyle-Wrap="false">
                <HeaderTemplate>
                    Gestión De Cambio
                </HeaderTemplate>
                <ItemTemplate>
                <asp:Image ID="imgGC" runat="server" ImageUrl="~/Imagenes/EnvioDigital/advertencia.png" Visible='<%# Boolean.Parse(Eval("GestionDeCambioPendiente").ToString()) %>' Width="20px" Height="20px" />
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Wrap="false" HeaderStyle-HorizontalAlign="Center"
                HeaderStyle-Wrap="false">
                <HeaderTemplate>
                    Motivo Rechazo
                </HeaderTemplate>
                <ItemTemplate>
                   <asp:Button ID="btnVerMotivos" runat="server" Visible='<%# DataBinder.Eval(Container.DataItem,"estado.Nombre").ToString()=="Rechazado Por Calidad" %>' CommandName="verRechazo" CommandArgument='<%# DataBinder.Eval(Container.DataItem,"IdEnvio") %>' Text="Ver" />
                   <%--<asp:Label runat="server" ID="lblMotivo" Text='<%# TruncarLabel(DataBinder.Eval(Container.DataItem, "MotivoUltimoRechazo"),25)%>' ToolTip='<%# DataBinder.Eval(Container.DataItem, "MotivoUltimoRechazo")!=null ? Server.HtmlDecode(DataBinder.Eval(Container.DataItem, "MotivoUltimoRechazo").ToString()): string.Empty%>'></asp:Label>
                --%></ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Wrap="false" HeaderStyle-HorizontalAlign="Center"
                HeaderStyle-Wrap="false">
                <HeaderTemplate>
                    FEM
                </HeaderTemplate>
                <ItemTemplate>
                    <%# DataBinder.Eval(Container.DataItem,"FEM") %>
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
                    Editar
                </HeaderTemplate>
                <ItemTemplate>
                    <asp:Button ID="btnEditar" runat="server" Text="Editar" CommandName="Editar" CommandArgument='<%# DataBinder.Eval(Container.DataItem,"IdEnvio") %>'  />
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Wrap="false" HeaderStyle-HorizontalAlign="Center"
                HeaderStyle-Wrap="false">
                <HeaderTemplate>
                    Eliminar
                </HeaderTemplate>
                <ItemTemplate>
                    <asp:ImageButton ID="btnEliminar" runat="server"  Width="20px" Height="20px" ImageUrl="~/Imagenes/EnvioDigital/Delete-icon.png" Enabled='<%# Eval("estado.Nombre").ToString()!="Aprobacion Solicitada" && Eval("estado.Nombre").ToString()!="Pre Aprobacion Solicitada" && Eval("estado.Nombre").ToString()!="Revisado Por Calidad"&& Eval("estado.Nombre").ToString()!="Aprobado Por Calidad"&& Eval("estado.Nombre").ToString()!="Enviado"   %>'  CommandName="Eliminar" CommandArgument='<%# DataBinder.Eval(Container.DataItem,"IdEnvio") %>' />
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

<asp:UpdatePanel ID="popUpUpdatePanel" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
                <asp:Panel ID="pnlMensaje" runat="server" Style="display: none;" CssClass="popUpPanel">
                    <div class="popUpHeader">
                        <asp:Label runat="server" Text="" ID="lblPopUpHeader" CssClass="popUpHeaderLabel"></asp:Label>
                    </div>
                    <table style="width:100%;">
                        <tr>
                            <td style="padding: 10px 2px 10px 2px; text-align:center;" colspan="2">
                                <asp:Label runat="server" ID="lblPopUpText" CssClass="popUpText" ></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td style="text-align: right; padding: 2px;">
                                <asp:Button ID="btnAceptar" runat="server" UseSubmitBehavior="false" Text="Aceptar"
                                    Width="80px" OnClick="btnAceptar_onClick" />
                            </td>
                            <td style="text-align: left; padding: 2px;">
                                <asp:Button ID="btnPopUpClose" runat="server" UseSubmitBehavior="false" Text="Cancelar"
                                    Width="80px" />
                            </td>
                            
                        </tr>
                    </table>
                </asp:Panel>
                <cc1:ModalPopupExtender ID="popUpExtender" runat="server" TargetControlID="popUpButton"
                    PopupControlID="pnlMensaje" BackgroundCssClass="popUpBackground" Drag="false"
                    CancelControlID="btnPopUpClose" />
                <asp:Button ID="popUpButton" runat="server" Style="display: none" />
            </ContentTemplate>
        </asp:UpdatePanel> 


        <asp:Panel ID="pnlMotivosRechazo" runat="server" Style="display: none;" CssClass="popUpPanelMotivosRechazo">
            <asp:UpdatePanel ID="motivosRechazoUpdatePanel" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
                    <div class="popUpHeaderRechazo">
                        <asp:Label runat="server" Text="Motivos de Rechazo" ID="Label1" CssClass="popUpHeaderLabel"></asp:Label>
                    </div>
                    <table style="width:98%;">
                        <tr>
                            <td style="padding: 10px 2px 10px 2px; " >
                                <asp:Literal ID="ltrlMotivos" runat="server" ></asp:Literal>
                            </td>
                            
                        </tr>
                        <tr>
                            <td style="text-align: right; padding: 2px;" colspan="2">
                                <asp:Button ID="btnCerrar" runat="server" UseSubmitBehavior="false" Text="Cerrar"
                                    Width="80px" OnClick="btnCerrar_onClick" />
                            </td>
                            
                            
                        </tr>
                    </table>
                    </ContentTemplate>
        </asp:UpdatePanel> 
                </asp:Panel>

                <cc1:ModalPopupExtender ID="MotivosPopupExtender" runat="server" TargetControlID="Button3"
                    PopupControlID="pnlMotivosRechazo" BackgroundCssClass="popUpBackground" Drag="false"
                    CancelControlID="btnCerrar" />
                <asp:Button ID="Button3" runat="server" Style="display: none" />