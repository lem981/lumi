<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="GrillaUsuarios.ascx.cs"
    Inherits="Lumini.Controles.MaterialDigital.GrillaUsuarios" %>
<asp:GridView ID="grid" runat="server" AutoGenerateColumns="False" CellPadding="2"
    EnableModelValidation="True" Width="95%">
    <Columns>
        <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Wrap="false" HeaderStyle-HorizontalAlign="Center"
            HeaderStyle-Wrap="false">
            <HeaderTemplate>
                Usuario
            </HeaderTemplate>
            <ItemTemplate>
                <label id="label0">
                    <%# DataBinder.Eval(Container.DataItem, "ADNickName")%></label>
            </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Wrap="false" HeaderStyle-HorizontalAlign="Center"
            HeaderStyle-Wrap="false">
            <HeaderTemplate>
                Contraseña
            </HeaderTemplate>
            <ItemTemplate>
                <label id="label1">
                    <%# DataBinder.Eval(Container.DataItem, "Password")%></label>
            </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Wrap="false" HeaderStyle-HorizontalAlign="Center"
            HeaderStyle-Wrap="false">
            <HeaderTemplate>
                Existe en AD
            </HeaderTemplate>
            <ItemTemplate>
                <label id="label2">
                    <%# Convert.ToBoolean(DataBinder.Eval(Container.DataItem, "ExisteAD"))==true?"Si":"No"%></label>
            </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Wrap="false" HeaderStyle-HorizontalAlign="Center"
            HeaderStyle-Wrap="false">
            <HeaderTemplate>
                Password Válida
            </HeaderTemplate>
            <ItemTemplate>
                <label id="label3">
                    <%# String.IsNullOrEmpty((string)Eval("Password")) ? "No Verificable": Convert.ToBoolean(DataBinder.Eval(Container.DataItem, "LogAD")) == true ? "Si" : "No"%></label>
            </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Wrap="false" HeaderStyle-HorizontalAlign="Center"
            HeaderStyle-Wrap="true">
            <HeaderTemplate>
                Usuario válido en CRM
            </HeaderTemplate>
            <ItemTemplate>
                <label id="label4">
                    <%# Convert.ToBoolean(DataBinder.Eval(Container.DataItem, "ExisteAD"))==true?Convert.ToBoolean(Eval("ExisteCRM").ToString())?"Si":"No":"No Existe en AD"%></label>
            </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Wrap="false" HeaderStyle-HorizontalAlign="Center"
            HeaderStyle-Wrap="false">
            <HeaderTemplate>
                Usuario Válido
            </HeaderTemplate>
            <ItemTemplate>
                <asp:Image ID="image" runat="server" Height="20" Width="20" ImageUrl='<%# Convert.ToBoolean(DataBinder.Eval(Container.DataItem, "EsValido")) == true ? "~/Imagenes/EnvioDigital/tick.png" : "~/Imagenes/EnvioDigital/redcross.png"%>' />
            </ItemTemplate>
        </asp:TemplateField>
    </Columns>
    <EmptyDataTemplate>
        <asp:Label ID="lblEmpty" runat="server" Text="No se agregaron Destinatarios"></asp:Label>
    </EmptyDataTemplate>
    <EmptyDataRowStyle CssClass="gridRowEmpty" />
    <HeaderStyle CssClass="gridHeader" />
    <RowStyle CssClass="gridDestinatarios" />
</asp:GridView>
