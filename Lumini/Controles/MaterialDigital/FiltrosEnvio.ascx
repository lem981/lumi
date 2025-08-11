<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="FiltrosEnvio.ascx.cs" Inherits="Lumini.Controles.MaterialDigital.FiltrosEnvio" %>


<asp:UpdatePanel UpdateMode="Always" runat="server" ID="updatePanelFiltros" >

<ContentTemplate>
<div id="panelFiltros">
 <table id="tblFiltros">
        <tr> 
            <td class="tdLabel">
                <label class="dropLabel">Linea del Programa</label> 
            </td>
            <td class="tdDropDown">
                <asp:DropDownList ID="ddlLinea" CssClass="ddlEnvio" runat="server" DataTextField="Nombre" Width="250px" DataValueField="Id" onselectedindexchanged="ddlLinea_SelectedIndexChanged" AutoPostBack="True" >
                    <asp:ListItem Text="Seleccionar Linea de Programa" Value="0" Selected="true" ></asp:ListItem>
                </asp:DropDownList>
            </td>
            <td class="tdLabel">
             <label class="dropLabel">Tipo de Programa</label>
            </td>
            <td class="tdDropDown">
                <asp:DropDownList ID="ddlTipoPrograma" CssClass="ddlEnvio" runat="server" 
                    Enabled="false" DataTextField="Nombre" DataValueField="Id" AutoPostBack="True" 
                    onselectedindexchanged="ddlTipoPrograma_SelectedIndexChanged" Width="250px">
                    <asp:ListItem Text="Seleccionar Tipo de Programa" Value="0" Selected="true"></asp:ListItem>
                </asp:DropDownList>
            </td>
            
            <td class="tdLabel">
                <label class="dropLabel">Edición</label>
            </td>
            <td class="tdDropDown">
                <asp:DropDownList ID="ddlEdicion" CssClass="ddlEnvio" runat="server" Enabled="false" DataTextField="Id" DataValueField="Id" AutoPostBack="True" 
                    onselectedindexchanged="ddlEdicion_SelectedIndexChanged" Width="250px" >
                    <asp:ListItem Text="Seleccionar Edición" Value="0" Selected="true"></asp:ListItem>
                </asp:DropDownList>
            </td>
            <td>
                <asp:Button ID="btnMostrar" class="envioBtn" Text="Mostrar datos" 
                    runat="server" Enabled="false" onclick="btnMostrar_Click" />
            </td>
        </tr>
        <tr>
            <td class="tdLabel">
                <label class="dropLabel">Programa</label>
            </td>
            <td class="tdDropDown">
                <asp:DropDownList ID="ddlPrograma" CssClass="ddlEnvio" runat="server" 
                    Enabled="false" DataTextField="Nombre" DataValueField="DataValue" AutoPostBack="True" 
                    onselectedindexchanged="ddlPrograma_SelectedIndexChanged" Width="250px">
                    <asp:ListItem Text="Seleccionar Programa" Value="0" Selected="true"></asp:ListItem>
                </asp:DropDownList>
            </td>
            
            
            <td class="tdLabel">
                <label class="dropLabel">Módulo</label>
            </td>
            <td class="tdDropDown">
                <asp:DropDownList ID="ddlModulo" CssClass="ddlEnvio" runat="server" Width="250px" Enabled="false" DataTextField="Nombre" DataValueField="DataValue" AutoPostBack="True" onselectedindexchanged="ddlModulo_SelectedIndexChanged" >
                     <asp:ListItem Text="Seleccionar Módulo" Value="0" Selected="true"></asp:ListItem>
                </asp:DropDownList>
            </td>
            <td class="tdLabel">
                <label class="dropLabel">Materia</label>
            </td>
            <td class="tdDropDown">
                <asp:DropDownList ID="ddlMateria" CssClass="ddlEnvio" runat="server" 
                    Enabled="false" DataTextField="Nombre" DataValueField="Id" AutoPostBack="True" 
                    onselectedindexchanged="ddlMateria_SelectedIndexChanged" Width="250px" >
                    <asp:ListItem Text="Seleccionar Materia" Value="0" Selected="true"></asp:ListItem>
                </asp:DropDownList>
            </td>
            
            <td>
                <asp:Button ID="btnGuardar" class="envioBtn" Text="Guardar" runat="server" Enabled="false" OnClick="btnGuardar_Click"/>
            </td>
        </tr>
        
    </table>
    </div>
    
    </ContentTemplate>
   
    </asp:UpdatePanel>
     
