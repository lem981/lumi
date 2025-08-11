<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="FiltrosAprobar.ascx.cs" Inherits="Lumini.Controles.DRM.FiltrosAprobar" %>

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
            <table id="tblFiltros" style="margin: auto;width: 70%;">
                <tr>

                    <td class="tdLabel" style="width: 25%;">
                        <label class="dropLabel" >
                            Nombre del Envío DRM</label>
                    </td>
                    <td class="tdDropDown">
                        <asp:TextBox ID="txtEnvio" runat="server"></asp:TextBox>
                        <label id="lblEnvioRequired" style="display:none;color:Red;">*</label>
                    </td>
                  
                    <td class="tdLabel"  style="width: 19%;">
                        <label class="dropLabel">
                            ID DRM</label>
                    </td>
                    <td class="tdDropDown" style="width: 32%;">
                        <asp:TextBox ID="txtIdEnvio" runat="server" onkeypress="return txtKeyDown();" ></asp:TextBox>
                        
                    </td>
                   
                    <td  style="width: 25%;">
                        <asp:Button ID="btnVisualizar" class="envioBtn" Text="Mostrar Envíos" runat="server"
                            Enabled="true" OnClick="btnVisualizar_Click" />
                    </td>
                    
                </tr>
            </table>
        </div>
    </ContentTemplate>
</asp:UpdatePanel>