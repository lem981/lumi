<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="GrillaEquipos.ascx.cs"
    Inherits="Lumini.Controles.MaterialDigital.GrillaEquipos" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>



<asp:Repeater ID="mainRepeater" runat="server">
    <ItemTemplate>
        <asp:Label ID="lblBloqueDate" runat="server" Text=' <%# string.Format("{0:dddd, dd \\de MMMM \\de yyyy}",Eval("Header")) %>'
            CssClass="bloqueFecha"></asp:Label>
        <asp:Repeater ID="bloquesRepeater" runat="server" DataSource='<%# Eval("Bloques") %>'  OnItemDataBound="actividadesRepeater_ItemDataBound">
            <ItemTemplate>
                <table style="margin-left: 10px; margin-top: 5px; margin-bottom: 10px; width: 100%">
                    <thead>
                        <th style="text-align: left;">
                            <asp:Label ID="Label3" runat="server" Text='<%# String.Format("{0} , {1}", GetTurno(Convert.ToInt32(Eval("Turno"))), Eval("Materia")) %>'
                                CssClass="lblTurno"></asp:Label>
                        </th>
                    </thead>
                </table>
                <table style="margin-left: 10px; margin-top: 5px; margin-bottom: 10px; width: 100%">
                    <thead Class="gridHeader">
                       
                        <th style="text-align: left;">
                             <asp:Label ID="Label4" runat="server" Text='Tipo de Bloque'
                                CssClass="lblTurno"></asp:Label>
                        </th>
                        <th style="text-align: left;">
                             <asp:Label ID="Label5" runat="server" Text='Equipos'
                                CssClass="lblTurno"></asp:Label>
                        </th>
                    </thead>
                    <tbody>
                        <tr Class="gridRow">
                            
                            <td style="text-align:center;">
                                <asp:LinkButton ID ="lbTipoBloque" Visible="false" CssClass="btn btn-labeled btn-primary" runat="server"><span class="btn-label"><i class="glyphicon glyphicon-bookmark"></i></span>Regular</asp:LinkButton> 
                            </td>
                            <td style="width:70%;">
                                <asp:ListView ID="grid" runat="server" OnItemCommand="grid_ItemCommand"  >
                                    <ItemTemplate>
                                       
                                        <asp:LinkButton CssClass="btn btn-labeled btn-default"  CommandName='<%# String.Format("{0}", Eval("NombreEquipo"))%>' runat="server"><span class="btn-label"><i class="glyphicon glyphicon-user"></i></span><%# String.Format("{0}", Eval("NombreEquipo"))%></asp:LinkButton> 
                                       
                                    </ItemTemplate>
                                </asp:ListView>
                            </td>
                        </tr>
                    </tbody>
                </table>
            </ItemTemplate>
        </asp:Repeater>

         
    </ItemTemplate>
</asp:Repeater>




