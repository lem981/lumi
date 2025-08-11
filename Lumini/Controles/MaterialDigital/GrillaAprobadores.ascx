<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="GrillaAprobadores.ascx.cs" Inherits="Lumini.Controles.MaterialDigital.GrillaAprobadores" %>

<asp:GridView ID="grid" runat="server" AutoGenerateColumns="False" CellPadding="2"
    EnableModelValidation="True" Width="70%" >
    <Columns>
        <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Wrap="false" HeaderStyle-HorizontalAlign="Center"
            HeaderStyle-Wrap="false">
            <HeaderTemplate>
                Apellido
            </HeaderTemplate>
            <ItemTemplate>
              <%# DataBinder.Eval(Container.DataItem,"Apellido") %>
            </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Wrap="false" HeaderStyle-HorizontalAlign="Center"
            HeaderStyle-Wrap="false">
            <HeaderTemplate>
               Nombre
            </HeaderTemplate>
            <ItemTemplate>
               <%# DataBinder.Eval(Container.DataItem,"Nombre") %>
            </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Wrap="false" HeaderStyle-HorizontalAlign="Center"
            HeaderStyle-Wrap="false">
            <HeaderTemplate>
                E-Mail
            </HeaderTemplate>
            <ItemTemplate>
               <%# DataBinder.Eval(Container.DataItem,"EMail") %>
            </ItemTemplate>
        </asp:TemplateField>
        
    </Columns>
    <HeaderStyle CssClass="gridHeader" />
    <RowStyle CssClass="gridAprobadoresRow" />
</asp:GridView>

<asp:Button ID="btnAprobacion" runat="server" Text="Solicitar Aprobación" CssClass="btnAprobacion"  OnClick="btnAprobacion_click"/>
<asp:Button ID="btnEnviar" runat="server" Visible="false" Text="Disponible para enviar" CssClass="btnAprobacion"  OnClick="btnEnviar_click"/>