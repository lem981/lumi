<%@ Page Language="C#" MasterPageFile="~/Contenedor.Master" AutoEventWireup="true"
    CodeBehind="RolesEditar.aspx.cs" Inherits="Lumini.RolesEditar" Title="Roles" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="body" runat="server">
    <telerik:RadAjaxManager ID="ram1" runat="server">
        <AjaxSettings>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <telerik:RadAjaxLoadingPanel ID="LoadPannel1" runat="server" Skin="Default" />
    <div class="contenido">
        <!-- Panel Titulo -->
        <cc1:RoundedCornersExtender ID="RoundedCornersExtender1" runat="server" TargetControlID="divTitulo"
            Radius="8" Corners="All">
        </cc1:RoundedCornersExtender>
        <div class="roundedBox beige" id="divTitulo" runat="server">
            <span class="titAreas">Roles</span>
        </div>
        <br />
        <cc1:RoundedCornersExtender ID="RoundedCornersExtender2" runat="server" TargetControlID="divContenido"
            Radius="8" Corners="All">
        </cc1:RoundedCornersExtender>
        <div class="roundedBox" id="divContenido" runat="server" align="center">
            <table width="900px">
                <tr>
                    <td>
                        <table>
                            <tr>
                                <td>
                                    Nombre &nbsp;
                                </td>
                                <td>
                                    <asp:TextBox ID="txtNombre" runat="server" Width="400px"></asp:TextBox>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td style="text-align: center;">
                        <asp:GridView ID="grdFuncion" runat="server" AutoGenerateColumns="false" CssClass="tablaMarco">
                            <HeaderStyle CssClass="GridHeaderStyle" />
                            <RowStyle CssClass="GridRowStyle" />
                            <Columns>
                                <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderStyle-Width="500px">
                                    <HeaderTemplate>
                                        Funcion Nombre
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <%#Eval("Funcion_Nombre") %>
                                        <asp:HiddenField ID="hid" runat="server" Value='<%#Eval("FuncionId") %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField ItemStyle-HorizontalAlign="Center">
                                    <HeaderTemplate>
                                        Activo
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chHabilita" runat="server" Checked='<%# (Eval("Asignado").ToString()=="0")?false:true %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </td>
                </tr>
            </table>
        </div>
        <br />
        <cc1:RoundedCornersExtender ID="RoundedCornersExtender3" runat="server" TargetControlID="divButton"
            Radius="8" Corners="All">
        </cc1:RoundedCornersExtender>
        <div class="roundedBox beige divButton" id="divButton" runat="server">
            <table width="100%">
                <tr>
                    <td>
                        <asp:Button ID="btnAceptar" runat="server" Text="Aceptar" />
                        <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" />
                    </td>
                </tr>
            </table>
        </div>
    </div>
</asp:Content>
