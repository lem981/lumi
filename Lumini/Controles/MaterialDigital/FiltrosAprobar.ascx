<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="FiltrosAprobar.ascx.cs" Inherits="Lumini.Controles.MaterialDigital.FiltrosAprobar" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>


<script type="text/javascript">
    function txtKeyDown() {
        if (event.keyCode < 48 || event.keyCode > 57) {
            event.returnValue = false;
        }
    }
</script>
<asp:UpdatePanel UpdateMode="Always" runat="server" ID="updatePanelFiltros">
    <ContentTemplate>
        <div id="panelFiltros">
            <table id="tblFiltros">
                <tr>
                    <td class="tdLabel">
                        <label class="dropLabel">
                            Linea del Programa</label>
                    </td>
                    <td class="tdDropDown">
                        <asp:DropDownList ID="ddlLinea" CssClass="ddlEnvio" runat="server" DataTextField="Nombre"
                            Width="250px" DataValueField="Id" OnSelectedIndexChanged="ddlLinea_SelectedIndexChanged"
                            AutoPostBack="True">
                            <asp:ListItem Text="Seleccionar Linea de Programa" Value="0" Selected="true"></asp:ListItem>
                        </asp:DropDownList>
                    </td>
                    <td class="tdLabel">
                        <label class="dropLabel">
                            Tipo de Programa</label>
                    </td>
                    <td class="tdDropDown">
                        <asp:DropDownList ID="ddlTipoPrograma" CssClass="ddlEnvio" runat="server" Enabled="false"
                            DataTextField="Nombre" DataValueField="Id" AutoPostBack="True" OnSelectedIndexChanged="ddlTipoPrograma_SelectedIndexChanged"
                            Width="250px">
                            <asp:ListItem Text="Seleccionar Tipo de Programa" Value="0" Selected="true"></asp:ListItem>
                        </asp:DropDownList>
                    </td>
                    <td class="tdLabel">
                        <label class="dropLabel">
                            Edición</label>
                    </td>
                    <td class="tdDropDown">
                        <asp:DropDownList ID="ddlEdicion" CssClass="ddlEnvio" runat="server" Enabled="false"
                            DataTextField="Id" DataValueField="Id" AutoPostBack="True" OnSelectedIndexChanged="ddlEdicion_SelectedIndexChanged"
                            Width="250px">
                            <asp:ListItem Text="Seleccionar Edición" Value="0" Selected="true"></asp:ListItem>
                        </asp:DropDownList>
                    </td>
                    <td>
                        <asp:Button ID="btnVisualizar" class="envioBtn" Text="Mostrar Envíos" runat="server"
                            Enabled="true" OnClick="btnVisualizar_Click" />
                    </td>
                </tr>
                <tr>
                    <td class="tdLabel">
                        <label class="dropLabel">
                            Programa</label>
                    </td>
                    <td class="tdDropDown">
                        <asp:DropDownList ID="ddlPrograma" CssClass="ddlEnvio" runat="server" Enabled="false"
                            DataTextField="Nombre" DataValueField="DataValue" AutoPostBack="True" OnSelectedIndexChanged="ddlPrograma_SelectedIndexChanged"
                            Width="250px">
                            <asp:ListItem Text="Seleccionar Programa" Value="0" Selected="true"></asp:ListItem>
                        </asp:DropDownList>
                    </td>
                    <td class="tdLabel">
                        <label class="dropLabel">
                            Módulo</label>
                    </td>
                    <td class="tdDropDown">
                        <asp:DropDownList ID="ddlModulo" CssClass="ddlEnvio" runat="server" Width="250px"
                            Enabled="false" DataTextField="Nombre" DataValueField="DataValue" AutoPostBack="True"
                            OnSelectedIndexChanged="ddlModulo_SelectedIndexChanged">
                            <asp:ListItem Text="Seleccionar Módulo" Value="0" Selected="true"></asp:ListItem>
                        </asp:DropDownList>
                    </td>
                    <td class="tdLabel">
                        <label class="dropLabel">
                            Materia</label>
                    </td>
                    <td class="tdDropDown">
                        <asp:DropDownList ID="ddlMateria" CssClass="ddlEnvio" runat="server" Enabled="false"
                            DataTextField="Nombre" DataValueField="Id" AutoPostBack="True" Width="250px">
                            <asp:ListItem Text="Seleccionar Materia" Value="0" Selected="true"></asp:ListItem>
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                  
                    <td class="tdLabel">
                        <label class="dropLabel">
                            Envío</label>
                    </td>
                    <td class="tdDropDown">
                        <asp:TextBox ID="txtIdEnvio" runat="server" onkeypress="txtKeyDown();" ></asp:TextBox>
                    </td>
                    
                </tr>
            </table>
        </div>
    </ContentTemplate>
</asp:UpdatePanel>