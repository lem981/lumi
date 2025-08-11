<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="FiltrosConsulta.ascx.cs"
    Inherits="Lumini.Controles.MaterialDigital.FiltrosConsulta" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<script type="text/javascript">

    function txtKeyPress() {

        if (event.keyCode < 48 || event.keyCode > 57) {
            return false;
        }
        else {
            HideRequiredLabels();
        }

        return true;
         
    }

    function dateChanged() {
        HideRequiredLabels();
    }

    function HideRequiredLabels() {
        var lblFecha = document.getElementById('lblFechaRequired');
        var lblEnvio = document.getElementById('lblIdEnvioRequired');
        lblFecha.style.display = 'none';
        lblEnvio.style.display = 'none';
    }

    function ValidateFilters() {
        var lblEnvio = document.getElementById('lblIdEnvioRequired');
        var lblFecha = document.getElementById('lblFechaRequired');
        var idText = document.getElementById('<%= txtIdEnvio.ClientID %>').value;
        var fechaText = document.getElementById('<%= txtFechaFiltro.ClientID %>').value;
        var ddl = document.getElementById('<%= ddlLinea.ClientID %>');
        var ddlSelectedValue = ddl.options[ddl.selectedIndex].value;

        if (isBlank(idText) && isBlank(fechaText) && ddlSelectedValue === "0") {

            
            lblEnvio.style.display = isBlank(idText) ? '':'none';
            lblFecha.style.display = isBlank(fechaText) ? '' : 'none';

            return false;
        }

        return true;

    }

    function isBlank(str) {
        return (!str || /^\s*$/.test(str));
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
                            Enabled="true" OnClick="btnVisualizar_Click" OnClientClick="return ValidateFilters();" />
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
                            DataTextField="Nombre" DataValueField="Id" AutoPostBack="True" OnSelectedIndexChanged="ddlMateria_SelectedIndexChanged"
                            Width="250px">
                            <asp:ListItem Text="Seleccionar Materia" Value="0" Selected="true"></asp:ListItem>
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td class="tdLabel">
                        <label class="dropLabel">
                            Estado</label>
                    </td>
                    <td class="tdDropDown">
                        <asp:DropDownList ID="ddlEstado" CssClass="ddlEnvio" runat="server" Enabled="false"
                            DataTextField="Nombre" DataValueField="IdEstado" AutoPostBack="True" Width="250px">
                            <asp:ListItem Text="Seleccionar Estado" Value="0" Selected="true"></asp:ListItem>
                        </asp:DropDownList>
                    </td>
                    <td class="tdLabel">
                        <label class="dropLabel">
                            Envío</label>
                    </td>
                    <td class="tdDropDown">
                        <asp:TextBox ID="txtIdEnvio" runat="server" onkeypress="return txtKeyPress();" ></asp:TextBox>
                        <label id="lblIdEnvioRequired" style="display:none;color:Red;">*</label>
                    </td>
                    <td class="tdLabel">
                        <label class="dropLabel">
                            Creado Desde:</label>
                    </td>
                    <td class="tdDropDown">
                        <asp:TextBox ID="txtFechaFiltro" runat="server" Width="75px" CssClass="readOnlyDateTextBox"></asp:TextBox>
                        <asp:ImageButton runat="server" ID="btnFecha" ImageUrl="~/Imagenes/EnvioDigital/icono_calendario.gif"
                            CssClass="btnCalendar" />
                       <label id="lblFechaRequired" style="display:none; color:Red;">*</label>
                        <cc1:CalendarExtender ID="dtPickerFiltro" runat="server" TargetControlID="txtFechaFiltro"
                            PopupButtonID="btnFecha" Format="dd/MM/yyyy" OnClientDateSelectionChanged="dateChanged">
                        </cc1:CalendarExtender>
                        
                    </td>
                </tr>
            </table>
        </div>
    </ContentTemplate>
</asp:UpdatePanel>
