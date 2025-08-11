<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="FiltrosConsulta.ascx.cs"
    Inherits="Lumini.Controles.DRM.FiltrosConsulta" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<script type="text/javascript">

    function txtKeyPress() {

        if (event.keyCode < 48 || event.keyCode > 57) {
            return false;
        }
       /* else {
            HideRequiredLabels();
        }
        */
        return true;
         
    }

    function dateChanged() {
        //HideRequiredLabels();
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
     

        if (isBlank(idText) && isBlank(fechaText) ) {

            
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
                    <td class="tdLabel" >
                        <label class="dropLabel">
                            Estado</label>
                    </td>
                    <td class="tdDropDown">
                        <asp:DropDownList ID="ddlEstado" CssClass="ddlEnvio" runat="server" Enabled="false"
                            DataTextField="Nombre" DataValueField="IdEstado" AutoPostBack="True" Width="150px">
                            <asp:ListItem Text="Seleccionar Estado" Value="0" Selected="true"></asp:ListItem>
                        </asp:DropDownList>
                    </td>
                    <td class="tdLabel">
                        <label class="dropLabel">
                            ID DRM</label>
                    </td>
                    <td class="tdDropDown">
                        <asp:TextBox ID="txtIdEnvio" runat="server" onkeypress="return txtKeyPress();" ></asp:TextBox>
                       
                    </td>
                    <td class="tdLabel">
                        <label class="dropLabel">
                            Nombre del Envío DRM</label>
                    </td>
                    <td class="tdDropDown">
                        <asp:TextBox ID="txtEnvio" runat="server"  ></asp:TextBox>
                      
                    </td>
                    
                    <td>
                        <asp:Button ID="btnVisualizar" class="envioBtn" Text="Mostrar Envíos" runat="server"
                            Enabled="true" OnClick="btnVisualizar_Click" />
                    </td>
                </tr>

                <tr>
                   <td class="tdLabel">
                        <label class="dropLabel">
                            Creado Desde:</label>
                    </td>
                    <td class="tdDropDown">
                        <asp:TextBox ID="txtFechaFiltro" runat="server" Width="75px" CssClass="readOnlyDateTextBox"></asp:TextBox>
                        <asp:ImageButton runat="server" ID="btnFecha" ImageUrl="~/Imagenes/EnvioDigital/icono_calendario.gif"
                            CssClass="btnCalendar" />
                         <cc1:CalendarExtender ID="dtPickerFiltro" runat="server" TargetControlID="txtFechaFiltro"
                            PopupButtonID="btnFecha" Format="dd/MM/yyyy" OnClientDateSelectionChanged="dateChanged">
                        </cc1:CalendarExtender>
                    </td> 
                 
                </tr>
            </table>
        </div>
    </ContentTemplate>
</asp:UpdatePanel>
