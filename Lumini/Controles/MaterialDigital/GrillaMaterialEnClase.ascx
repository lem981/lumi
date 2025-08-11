<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="GrillaMaterialEnClase.ascx.cs" Inherits="Lumini.Controles.MaterialDigital.GrillaMaterialEnClase" %>

<asp:Literal ID="ltrl" runat="server" ></asp:Literal>
<asp:Repeater ID="mainRepeater" runat="server">
    <ItemTemplate>
        <asp:Label ID="lblBloqueDate" runat="server" Text=' <%# string.Format("{0:dddd, dd \\de MMMM \\de yyyy}",Eval("Header")) %>'
            CssClass="bloqueFecha"></asp:Label>
        <asp:Repeater ID="bloquesRepeater" runat="server" DataSource='<%# Eval("Bloques") %>'>
            <ItemTemplate>
                <table style="margin-left: 10px; margin-top: 5px; margin-bottom: 10px;width:70%">
                    <thead>
                        <th style="text-align: left;">
                            <asp:Label ID="lblTurnoMateria" runat="server" Text='<%# String.Format("{0} , {1}", GetTurno(Convert.ToInt32(Eval("Turno"))), Eval("Materia")) %>'
                                CssClass="lblTurno"></asp:Label>
                        </th>
                    </thead>
                    <tr>
                    <td style="text-align:left;font-size:10pt;padding:3px;">
                        <asp:Label ID="lblSinMaterialEnClase" runat="server" Text='Bloque Sin Material' Visible='<%# CheckSinMaterial(Eval("Actividades")) %>' ></asp:Label>
                    </td>
                    </tr>
                    <asp:Repeater ID="actividadesRepeater" 
                        runat="server" DataSource='<%# Eval("Actividades") %>'>
                        <ItemTemplate>
                            <tbody>
                                <tr>
                                    <td>
                                        <asp:Label ID="lblProfesores" runat="server" Text='<%#BuildTextProfesores(Eval("Profesores"),Eval("MaterialesEnClase"))%>' CssClass="lblProfesores" ></asp:Label>
                                        <asp:GridView ID="grid" runat="server" AutoGenerateColumns="False" CellPadding="2"
                                            EnableModelValidation="True" Width="100%" DataSource='<%# Eval("MaterialesEnClase") %>'  >
                                            <Columns>
                                                <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Wrap="false" HeaderStyle-HorizontalAlign="Center"
                                                    HeaderStyle-Wrap="false" ItemStyle-Width="10%">
                                                    <HeaderTemplate>
                                                        Tipo
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:label ID="lblTipo" runat="server" Text='<%#TruncarLabel(DataBinder.Eval(Container.DataItem,"Tipo"),10)%>' ToolTip='<%#DataBinder.Eval(Container.DataItem,"Tipo")%>'></asp:label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Wrap="false" HeaderStyle-HorizontalAlign="Center"
                                                    HeaderStyle-Wrap="false" ItemStyle-Width="20%">
                                                    <HeaderTemplate>
                                                        Código
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:label ID="lblCodigo" runat="server" Text='<%#TruncarLabel(DataBinder.Eval(Container.DataItem,"Codigo"),15)%>' ToolTip='<%#DataBinder.Eval(Container.DataItem,"Codigo")%>'></asp:label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Wrap="true" HeaderStyle-HorizontalAlign="Center"
                                                    HeaderStyle-Wrap="false" ItemStyle-Width="30%">
                                                    <HeaderTemplate>
                                                        Título
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                       <asp:Label ID="lblTitulo" runat="server" Text=' <%#TruncarLabel(DataBinder.Eval(Container.DataItem,"Titulo"),25)%>' ToolTip='<%#DataBinder.Eval(Container.DataItem,"Titulo")%>' ></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Wrap="false" HeaderStyle-HorizontalAlign="Center"
                                                    HeaderStyle-Wrap="false" ItemStyle-Width="10%">
                                                    <HeaderTemplate>
                                                        Origen
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:label ID="lblOrigen" runat="server" Text='<%# TruncarLabel(DataBinder.Eval(Container.DataItem, "Origen"), 20)%>' ToolTip='<%#DataBinder.Eval(Container.DataItem,"Origen")%>'></asp:label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Wrap="true" HeaderStyle-HorizontalAlign="Center"
                                                    HeaderStyle-Wrap="false" ItemStyle-Width="20%">
                                                    <HeaderTemplate>
                                                        Comentario
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                       <asp:Label ID="lblComentario" runat="server" Text='<%# TruncarLabel(DataBinder.Eval(Container.DataItem,"Comentario"),30) %>' ToolTip='<%#DataBinder.Eval(Container.DataItem,"Comentario")%>' ></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Wrap="false" HeaderStyle-HorizontalAlign="Center"
                                                    HeaderStyle-Wrap="true" ItemStyle-Width="10%">
                                                    <HeaderTemplate>
                                                        Archivo
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <a href='<%# BuildUrl(Eval("IdSiplac")) %>' target="_blank" class="linkImage">
                                                            <img id="linkImg" src="/Imagenes/EnvioDigital/pdf.png" alt="Abrir Archivo" style="width:20px;height:20px;" />
                                                        </a>
                                                        
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                            <HeaderStyle CssClass="gridHeader" />
                                            <RowStyle CssClass="gridRow" />
                                        </asp:GridView>
                                    </td>
                                </tr>
                            </tbody>
                        </ItemTemplate>
                    </asp:Repeater>
                </table>
            </ItemTemplate>
        </asp:Repeater>
    </ItemTemplate>
</asp:Repeater>