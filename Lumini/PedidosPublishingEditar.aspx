<%@ Page Language="C#" MasterPageFile="~/Contenedor.Master" AutoEventWireup="true"
    CodeBehind="PedidosPublishingEditar.aspx.cs" Inherits="Lumini.PedidosPublishingEditar" Title="Pedido de Publishing" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>

<%--Head Content--%>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="App_Themes/Principal/default.css" rel="stylesheet" type="text/css" />
</asp:Content>

<%--Body Content--%>
<asp:Content ID="Content2" ContentPlaceHolderID="body" runat="server">
    <div class="contenido">
        <!-- Panel Titulo -->
        <cc1:RoundedCornersExtender ID="RoundedCornersExtender1" TargetControlID="divTitulo" Radius="8" Corners="All" runat="server"></cc1:RoundedCornersExtender>
        <div id="divTitulo" class="roundedBox beige" runat="server">
            <span id="spaTitulo" class="titAreas" runat="server">Pedido de Publishing</span>
        </div>
        <br />
        <!-- Panel Atributos -->
        <cc1:RoundedCornersExtender ID="RoundedCornersExtender2" TargetControlID="divAtributos" Radius="8" Corners="All" runat="server"></cc1:RoundedCornersExtender>
        <div id="divAtributos" class="roundedBox" align="left" runat="server">
            <!-- PANEL COMPRADOR -->
            <asp:Panel ID="panComprador" CssClass="panel" GroupingText="Datos Comprador"
                runat="server">
                <table id="tblComprador" align="center" width="900px" border="0" cellpadding="0"
                    cellspacing="0">
                    <!-- FECHA, TIPO DE USUARIO -->
                    <tr>
                        <td class="labelForm">Fecha</td>
                        <td><telerik:RadDatePicker ID="rdpFecha" Enabled="false" Width="100px" MinDate="1/1/1900" runat="server" ></telerik:RadDatePicker></td>
                        <td class="labelForm">Tipo de Usuario</td>
                        <td><asp:TextBox ID="txtTipoUsuario" Enabled="false" CssClass="textForm" runat="server"></asp:TextBox></td>
                    </tr>
                    <!-- NOMBRE, SEGUNDO NOMBRE, APELLIDO -->
                    <tr>
                        <td class="labelForm">Nombre</td>
                        <td><asp:TextBox ID="txtNombre" Enabled="false" CssClass="textForm" runat="server"></asp:TextBox></td>
                        <td class="labelForm">Segundo Nombre</td>
                        <td><asp:TextBox ID="txtSegundoNombre" Enabled="false" CssClass="textForm" runat="server"></asp:TextBox></td>
                        <td class="labelForm">Apellido</td>
                        <td><asp:TextBox ID="txtApellido" CssClass="textForm" Enabled="false" runat="server"></asp:TextBox></td>
                    </tr>
                    <!-- EMAIL, TELEFONO, CELULAR -->
                    <tr>
                        <td class="labelForm">Email</td>
                        <td><asp:TextBox ID="txtEmail" Enabled="false" CssClass="textForm" runat="server"></asp:TextBox></td>
                        <td class="labelForm">Teléfono</td>
                        <td><asp:TextBox ID="txtTelefono" Enabled="false" CssClass="textForm" runat="server"></asp:TextBox></td>
                        <td class="labelForm">Celular</td>
                        <td><asp:TextBox ID="txtCelular" Enabled="false" CssClass="textForm" runat="server"></asp:TextBox></td>
                    </tr>
                </table>
            </asp:Panel>
            <br />
            <!-- PANEL MATERIALES -->
            <%--<asp:Panel ID="panMateriales" GroupingText="Datos de Materiales" runat="server">--%>
                    <asp:GridView ID="grdMateriales" CssClass="tablaMarco" runat="server" 
                        AutoGenerateColumns="false" Width="900px"
                        AllowPaging="false">
                        <HeaderStyle CssClass="GridHeaderStyleSolapa" />
                        <RowStyle CssClass="GridRowStyleSolapa" Height="10px" />
                        <EmptyDataTemplate>
                            <asp:Label ID="lblMaterialesVacio" Text="(no hay registros)" CssClass="labelForm" runat="server"></asp:Label>
                        </EmptyDataTemplate>
                        <Columns>                 
                            <asp:BoundField DataField="Codigo" ItemStyle-HorizontalAlign="Left" HeaderText="Código">
                                <ItemStyle Width="140px" />
                            </asp:BoundField>
                            <asp:BoundField DataField="Tipo" ItemStyle-HorizontalAlign="Left" HeaderText="Tipo">
                            </asp:BoundField>
                            <asp:BoundField DataField="Titulo" ItemStyle-HorizontalAlign="Left" HeaderText="Título">
                            </asp:BoundField>
                            <asp:BoundField DataField="Impresiones" ItemStyle-HorizontalAlign="Right" HeaderText="Impresiones">
                            </asp:BoundField>
                            <asp:BoundField DataField="PrecioUSD" ItemStyle-HorizontalAlign="Right" HeaderText="Precio USD">
                            </asp:BoundField>
                            <asp:BoundField DataField="PrecioPesos" ItemStyle-HorizontalAlign="Right" HeaderText="Precio $">
                            </asp:BoundField>
                            <asp:BoundField DataField="SubtotalUSD" ItemStyle-HorizontalAlign="Right" HeaderText="Subtotal USD">
                            </asp:BoundField>
                            <asp:BoundField DataField="SubtotalPesos" ItemStyle-HorizontalAlign="Right" HeaderText="Subtotal $">
                            </asp:BoundField>
                        </Columns>
                    </asp:GridView>
                <table style="text-align:right" width="900px" border="0" cellpadding="0" cellspacing="0">
                    <tr height="5px"><td></td></tr>
                    <tr>
                        <td align="right">
                            <asp:Label ID="lblTotal" Visible="false" Text="Total" runat="server"></asp:Label>
                            <asp:Label ID="lblSignoUSD" Visible="false" Text="USD" runat="server"></asp:Label>
                            <asp:Label ID="lblTotalUSD" Visible="false" runat="server"></asp:Label>
                            <asp:Label ID="lblSignoPesos" Visible="false" Text="$" runat="server"></asp:Label>
                            <asp:Label ID="lblTotalPesos" Visible="false" runat="server"></asp:Label>
                        </td>
                    </tr>
                </table>
            <%--</asp:Panel>--%>
            <!-- PANEL DECIDIR -->
            <asp:Panel ID="panDecidir" CssClass="panel" GroupingText="Decidir"
                runat="server">
                <table id="tblDecidir" align="center" width="900px" border="0" cellpadding="0"
                    cellspacing="0">
                    <!-- TARJETA, CODIGO DE AUTORIZACION, TITULAR -->
                    <tr>
                        <td class="labelForm">Tarjeta</td>
                        <td><asp:TextBox ID="txtTarjeta" Enabled="false" CssClass="textForm" runat="server"></asp:TextBox></td>
                        <td class="labelForm">Cod Autorización</td>
                        <td><asp:TextBox ID="txtCodigoAutorizacion" Enabled="false" CssClass="textForm" runat="server"></asp:TextBox></td>
                        <td class="labelForm">Titular</td>
                        <td><asp:TextBox ID="txtTitular" Enabled="false" CssClass="textForm" runat="server"></asp:TextBox></td>
                    </tr>
                    <!-- CUOTA, IMPORTE, RESULTADO -->
                    <tr>
                        <td class="labelForm">Cuotas</td>
                        <td><asp:TextBox ID="txtCuotas" Enabled="false" CssClass="textForm" runat="server"></asp:TextBox></td>
                        <td class="labelForm">Importe</td>
                        <td><asp:TextBox ID="txtImporte" Enabled="false" CssClass="textForm" runat="server"></asp:TextBox></td>
                        <td class="labelForm">Resultado</td>
                        <td><asp:TextBox ID="txtResultado" Enabled="false" CssClass="textForm" runat="server"></asp:TextBox></td>
                    </tr>
                </table>
            </asp:Panel>
            <table id="tblPedido" align="center" width="900px" border="0" cellpadding="0" cellspacing="0">
                    <tr>
                        <td class="labelForm">Estado</td>
                        <td><asp:DropDownList ID="ddlEstado" runat="server" CssClass="textForm" Width="150px"></asp:DropDownList></td>
                        <td class="labelForm">Facturado</td>
                        <td><asp:DropDownList ID="ddlFacturado" runat="server" CssClass="textForm" Width="100px"></asp:DropDownList></td>
                        <td class="labelForm">Nro. Factura</td>
                        <td><asp:TextBox ID="txtNumeroFactura" style="text-align:right" CssClass="textForm" runat="server"></asp:TextBox></td>
                    </tr>
            </table>
        </div>
        <br />
        <!-- Panel Botones -->
        <cc1:RoundedCornersExtender ID="RoundedCornersExtender3" TargetControlID="divBotonera" Radius="8" Corners="All" runat="server"></cc1:RoundedCornersExtender>
        <div id="divBotonera" class="roundedBox beige" runat="server">
            <table width="100%" border="0" cellpadding="0" cellspacing="0">
                <tr>
                    <td style="text-align:center;">
                        <asp:ImageButton ID="btnGrabar" ToolTip="Grabar" ImageUrl="~/Imagenes/bot_grabar.gif" onmouseover="this.src='../Imagenes/bot_grabar_f2.gif'" onmouseout="this.src='../Imagenes/bot_grabar.gif'" ValidationGroup="vgEdicion" runat="server" />
                        &nbsp;&nbsp;
                        <asp:ImageButton ID="btnCancelar" ToolTip="Cancelar" ImageUrl="~/Imagenes/bot_cancelar.gif" onmouseover="this.src='../Imagenes/bot_cancelar_f2.gif'" onmouseout="this.src='../Imagenes/bot_cancelar.gif'" runat="server" />
                    </td>
                </tr>
            </table>
        </div>
    </div>
</asp:Content>
