<%@ Page Language="C#" MasterPageFile="~/Contenedor.Master" AutoEventWireup="true" CodeBehind="BusquedaMaterialAcademico.aspx.cs" Inherits="Lumini.BusquedaMaterialAcademico" Title="Búsqueda Material Académico" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>
<%@ Register Src="Controles/MensajeProcesando.ascx" TagName="CuadroMensaje" TagPrefix="cc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <title="Búsqueda Material Académico" />
    <link href="App_Themes/Principal/default.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript">

    function txtBuscar_onKeyPress(myfield, e)
    {
        var keycode;
        if (window.event) keycode = window.event.keyCode;
        else if (e) keycode = e.which;
        if (keycode == 13)
            __doPostBack('<%= UniqueIDWithDollars(btnFiltrar)%>','');
    }

    </script>    
    
   
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="body" runat="server" >
        <cc2:CuadroMensaje ID="ccProcesando" UpdatePanelAsociado="UPRefeninado" runat="server" />
        <asp:UpdatePanel id="UPRefeninado" runat="server">
            <ContentTemplate>  
                 <div class="contenido">
                    <!-- Panel Titulo -->
                    <cc1:RoundedCornersExtender ID="RoundedCornersExtender1" runat="server" TargetControlID="divTitulo"
                        Radius="8" Corners="All">
                    </cc1:RoundedCornersExtender>
                    <div class="roundedBox beige" id="divTitulo" runat="server">
                        <span class="titAreas">Búsqueda Material Académico</span>
                    </div>
                    <br />
                    <!-- Panel filtro -->
                    <cc1:RoundedCornersExtender ID="RoundedCornersExtender3" runat="server" TargetControlID="divDataFilter"
                        Radius="8" Corners="All">
                    </cc1:RoundedCornersExtender>
                    <div class="roundedBox" id="divDataFilter" runat="server" style="text-align:center;">            
                        <table width="900px" cellpadding="0" cellspacing="10">
                            <tr valign="middle">
                                <td>
                                    <table width="900px">
                                        <tr>
                                            <td class="labelForm">Buscar</td>
                                            <td><asp:TextBox ID="txtBuscar" runat="server" Width="300px" CssClass="textForm"></asp:TextBox></td>
                                            <td style="text-align:left;"><asp:CheckBox ID="CHKsoloTitulo" CssClass="labelForm" runat="server" Text="sólo título" /></td>
                                            <td class="labelForm" >Estado</td>
                                            <td><asp:DropDownList ID="ddlEstado" runat="server" CssClass="textForm" Width="100px"></asp:DropDownList></td>
                                            <td class="labelForm">Activo</td>
                                            <td><asp:DropDownList ID="ddlActividad" CssClass="textForm"  runat="server" Width="100px"></asp:DropDownList></td>
                                            <td style="text-align:right;"><asp:ImageButton ID="btnFiltrar" runat="server" ImageUrl="~/Imagenes/buscar.png" /> </td>
                                        </tr>
                                    </table>
                                </td>                    
                            </tr>
                            <tr>
                                <td style="text-align:left;">
                                    <table width="100%">
                                        <tr>
                                            <td>
                                                 <asp:Panel ID="pnlPropiedadItelectual" runat="server">
                                                    <table width="800px">
                                                        <tr>
                                                            <td class="labelForm" >Contrato de Cesión</td>
                                                            <td><asp:DropDownList ID="ddlContratoCesion" CssClass="textForm" runat="server" Width="100px"></asp:DropDownList></td>
                                                            <td class="labelForm">Resguardo del Título</td>
                                                            <td><asp:DropDownList ID="ddlResguardoTitulo" CssClass="textForm" runat="server" Width="100px"></asp:DropDownList></td>
                                                            <td class="labelForm">Resguardo de la Obra</td>
                                                            <td><asp:DropDownList ID="ddlResguardoObra" CssClass="textForm" runat="server" Width="100px"></asp:DropDownList></td>
                                                        </tr>   
                                                    </table>
                                                </asp:Panel>
                                            </td>
                                            <td style="text-align:right;"><asp:ImageButton ID="btnLimpiar" runat="server" ImageUrl="~/Imagenes/bot_limpiar.jpg" /></td>
                                        </tr>
                                    </table>                            
                                </td>
                            </tr>
                        </table>
                    </div> 
                    <br />
                    <!-- Panel Busqueda Refinada -->
                    <cc1:RoundedCornersExtender ID="RoundedCornersExtender2" runat="server" TargetControlID="divRefinado"
                        Radius="8" Corners="All">
                    </cc1:RoundedCornersExtender>
                    <div class="roundedBox white" id="divRefinado" runat="server" style="text-align:center;">   
                        <div name="scroll" style="overflow-y: scroll; height:150px">
                        <table id="tbFiltroRefinado" runat="server" cellpadding="0" cellspacing="0" align="center">                
                            <tr valign="top" style="text-align:left;">
                                <td style="border:none">
                                    <asp:GridView ID="grdAutores" runat="server" AutoGenerateColumns="false" Width="150px"
                                    AllowPaging="false" PageSize="4" PagerSettings-Visible ="true">                            
                                        <HeaderStyle Font-Names="Arial" Font-Size="8px" CssClass="GridHeaderStyleFijo" />
                                        <RowStyle Font-Size="10px" ForeColor="Blue" CssClass="GridRowStyle" /> 
                                        <PagerSettings Mode="NextPrevious" NextPageText=" ▼ " PreviousPageText=" ▲ "/>                       
                                        <PagerStyle Font-Size="12px" ForeColor="Blue" HorizontalAlign="Center" BackColor="#f2f3f5" /> 
                                        <Columns>
                                             <asp:TemplateField>
                                                <HeaderTemplate>
                                                    Autores
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <table>
                                                        <tr valign="middle">
                                                            <td>
                                                                <asp:HiddenField ID="auid" runat="server" Value='<%# Eval("id") %>' />
                                                                <asp:LinkButton CommandName="select" id="lnk" runat="server" Text='<%# Eval("Descripcion") %>'></asp:LinkButton>
                                                            </td>
                                                            <td>                                                
                                                                <asp:ImageButton id="btnClear" runat="server" ImageUrl="~/Imagenes/eliminar_filtro.png" CommandName="delete" Visible='<%# visualizarDelete(Eval("img")) %>'  />
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </td>
                                <td style="border:none">
                                    <asp:GridView ID="grdAreaAcademica" runat="server" AutoGenerateColumns="false" Width="180px"
                                    AllowPaging="false" PageSize="4" PagerSettings-Visible ="true">                            
                                        <HeaderStyle Font-Names="Arial" Font-Size="8px" CssClass="GridHeaderStyleFijo" />
                                        <RowStyle Font-Size="10px" ForeColor="Blue" CssClass="GridRowStyle" /> 
                                        <PagerSettings Mode="NextPrevious" NextPageText=" ▼ " PreviousPageText=" ▲ "/>                       
                                        <PagerStyle Font-Size="12px" ForeColor="Blue" HorizontalAlign="Center" BackColor="#f2f3f5" /> 
                                        <Columns>                                        
                                            <asp:TemplateField>
                                                <HeaderTemplate>
                                                    Áreas Académicas
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <table>
                                                        <tr valign="middle">
                                                            <td>
                                                                <asp:HiddenField ID="aaid" runat="server" Value='<%# Eval("id") %>' />
                                                                <asp:LinkButton CommandName="select" id="lnk" runat="server" Text='<%# AreaAcademicaTextButon(Eval("Descripcion")) %>'></asp:LinkButton>                                        
                                                            </td>
                                                            <td>
                                                                <asp:ImageButton id="btnClear" runat="server" ImageUrl="~/Imagenes/eliminar_filtro.png" CommandName="delete" Visible='<%# visualizarDelete(Eval("img")) %>'  />
                                                            </td>
                                                        </tr>
                                                    </table>
                                                    
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </td>
                                <td style="border:none">
                                    <asp:GridView ID="grdTipoMaterial" runat="server" AutoGenerateColumns="false" Width="120px"                        
                                    AllowPaging="false" PageSize="4" PagerSettings-Visible ="true">                            
                                        <HeaderStyle Font-Names="Arial" Font-Size="8px" CssClass="GridHeaderStyleFijo" />
                                        <RowStyle Font-Size="10px" ForeColor="Blue" CssClass="GridRowStyle" /> 
                                        <PagerSettings Mode="NextPrevious" NextPageText=" ▼ " PreviousPageText=" ▲ "/>                       
                                        <PagerStyle Font-Size="12px" ForeColor="Blue" HorizontalAlign="Center" BackColor="#f2f3f5" />
                                        <Columns>
                                            <asp:TemplateField>
                                                <HeaderTemplate>
                                                    Tipo Material
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <table>
                                                        <tr valign="middle">
                                                            <td>
                                                                <asp:HiddenField ID="tmid" runat="server" Value='<%# Eval("id") %>' />
                                                                <asp:LinkButton CommandName="select" id="lnk" runat="server" Text='<%# Eval("Descripcion") %>'></asp:LinkButton>
                                                            </td>
                                                            <td>
                                                                <asp:ImageButton id="btnClear" runat="server" ImageUrl="~/Imagenes/eliminar_filtro.png" CommandName="delete" Visible='<%# visualizarDelete(Eval("img")) %>'  />
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </td>
                                <td style="border:none">
                                    <asp:GridView ID="grdOrigen" runat="server" AutoGenerateColumns="false" Width="150px"                        
                                    AllowPaging="false" PageSize="4" PagerSettings-Visible ="true">                            
                                        <HeaderStyle Font-Names="Arial" Font-Size="8px" CssClass="GridHeaderStyleFijo" />
                                        <RowStyle Font-Size="10px" ForeColor="Blue" CssClass="GridRowStyle" /> 
                                        <PagerSettings Mode="NextPrevious" NextPageText=" ▼ " PreviousPageText=" ▲ "/>                       
                                        <PagerStyle Font-Size="12px" ForeColor="Blue" HorizontalAlign="Center" BackColor="#f2f3f5" /> 
                                        <Columns>
                                             <asp:TemplateField>
                                                <HeaderTemplate>
                                                    Origen
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <table>
                                                        <tr valign="middle">
                                                            <td>
                                                                <asp:HiddenField ID="orid" runat="server" Value='<%# Eval("id") %>' />
                                                                <asp:LinkButton CommandName="select" id="lnk" runat="server" Text='<%# Eval("Descripcion") %>'></asp:LinkButton>
                                                            </td>
                                                            <td>
                                                                <asp:ImageButton id="btnClear" runat="server" ImageUrl="~/Imagenes/eliminar_filtro.png" CommandName="delete" Visible='<%# visualizarDelete(Eval("img")) %>'  />
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </td>
                                <td style="border:none">
                                    <asp:GridView ID="grdIdioma" runat="server" AutoGenerateColumns="false" Width="150px"
                                    AllowPaging="false" PageSize="4" PagerSettings-Visible ="true">                            
                                        <HeaderStyle Font-Names="Arial" Font-Size="8px" CssClass="GridHeaderStyleFijo" />
                                        <RowStyle Font-Size="10px" ForeColor="Blue" CssClass="GridRowStyle" /> 
                                        <PagerSettings Mode="NextPrevious" NextPageText=" ▼ " PreviousPageText=" ▲ "/>                       
                                        <PagerStyle Font-Size="12px" ForeColor="Blue" HorizontalAlign="Center" BackColor="#f2f3f5" /> 
                                        <Columns>
                                             <asp:TemplateField>
                                                <HeaderTemplate>
                                                    Idioma
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <table>
                                                        <tr valign="middle">
                                                            <td>
                                                                <asp:HiddenField ID="idid" runat="server" Value='<%# Eval("id") %>' />
                                                                <asp:LinkButton CommandName="select" id="lnk" runat="server" Text='<%# Eval("Descripcion") %>'></asp:LinkButton>
                                                            </td>
                                                            <td>
                                                                <asp:ImageButton id="btnClear" runat="server" ImageUrl="~/Imagenes/eliminar_filtro.png" CommandName="delete" Visible='<%# visualizarDelete(Eval("img")) %>'  />
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </td>
                                <td style="border:none">
                                    <asp:GridView ID="grdIndustria" runat="server" AutoGenerateColumns="false" Width="150px"
                                    AllowPaging="false" PageSize="4" PagerSettings-Visible ="true">                            
                                        <HeaderStyle Font-Names="Arial" Font-Size="8px" CssClass="GridHeaderStyleFijo" />
                                        <RowStyle Font-Size="10px" ForeColor="Blue" CssClass="GridRowStyle" /> 
                                        <PagerSettings Mode="NextPrevious" NextPageText=" ▼ " PreviousPageText=" ▲ "/>                       
                                        <PagerStyle Font-Size="12px" ForeColor="Blue" HorizontalAlign="Center" BackColor="#f2f3f5" /> 
                                        <Columns>
                                             <asp:TemplateField>
                                                <HeaderTemplate>
                                                    Industria
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <table>
                                                        <tr valign="middle">
                                                            <td>
                                                                <asp:HiddenField ID="inid" runat="server" Value='<%# Eval("id") %>' />
                                                                <asp:LinkButton CommandName="select" id="lnk" runat="server" Text='<%# Eval("Descripcion") %>'></asp:LinkButton>
                                                            </td>
                                                            <td>
                                                                <asp:ImageButton id="btnClear" runat="server" ImageUrl="~/Imagenes/eliminar_filtro.png" CommandName="delete" Visible='<%# visualizarDelete(Eval("img")) %>'  />
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </td>
                            </tr>                
                        </table>                    
                        </div>
                    </div>  
                    <br />
                    <!-- Panel MaterialAcademico -->
                    <cc1:RoundedCornersExtender ID="RoundedCornersExtender4" runat="server" TargetControlID="divMA"
                        Radius="8" Corners="All">
                    </cc1:RoundedCornersExtender>
                    <div class="roundedBox" id="divMA" runat="server" style="text-align:center;">  
                        <table width="900px" id="Table1" runat="server" align="center">
                            <tr>
                                <td style="text-align:left;">
                                    <asp:Label ID="lblResultCount" runat="server" ></asp:Label>
                                </td>
                                <td align="right">
                                    <asp:ImageButton ID="btnAgregar" runat="server" ImageUrl="~/Imagenes/bot_agregar.gif" />
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2">
                                    <asp:GridView ID="grdMateialAcademico" runat="server" AutoGenerateColumns="false" 
                                        Width="920px" AllowPaging="true" PageSize="10">
                                        <HeaderStyle CssClass="GridHeaderStyle" />
                                        <RowStyle CssClass="GridRowStyle" />
                                        <AlternatingRowStyle CssClass="GridAlternatingRowStyle" />
                                        <PagerStyle CssClass="GridPaginado"  />
                                        <PagerSettings Mode="NumericFirstLast" LastPageText="Última" FirstPageText="Primera" PageButtonCount="10"
                                            Position="Bottom"  />      
                                        <Columns>
                                            <asp:BoundField DataField="TipoMaterial" HeaderStyle-Width="130px" HeaderText="Tipo Material" ItemStyle-HorizontalAlign="Center" />
                                            <asp:TemplateField HeaderText="Código" ControlStyle-ForeColor="Blue" HeaderStyle-Width="140px" HeaderStyle-HorizontalAlign="Left">
                                                <HeaderTemplate>
                                                    Código
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <asp:HiddenField ID="maid" runat="server" Value='<%# Eval("id") %>' />
                                                    <asp:HiddenField ID="hTitulo" runat="server" Value='<%# Eval("Titulo") %>' />
                                                    <asp:LinkButton  id="lnk" CommandName="Select"  runat="server" ToolTip='<%# Eval("id") %>' Text='<%# Eval("Codigo") %>'></asp:LinkButton>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="Version" HeaderText="Ver." ItemStyle-HorizontalAlign="Center" />
                                            <asp:BoundField DataField="Titulo" HeaderText="Título" />                                
                                            <asp:BoundField DataField="ISBN" HeaderText="ISBN" HeaderStyle-Width="100px" />
                                            <asp:TemplateField ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="90px">
                                                <HeaderTemplate>
                                                    Fecha Ver.
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <%# DateTime.Parse(Eval("FechaVersion").ToString()).ToShortDateString() %>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField ItemStyle-HorizontalAlign="Center">
                                                <HeaderTemplate>
                                                    Activo
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <%# Eval("Activo") %>
                                                </ItemTemplate>
                                            </asp:TemplateField>                                
                                            <asp:TemplateField HeaderStyle-Width="100px">
                                                <HeaderTemplate>
                                                    Estado
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <table>
                                                        <tr>
                                                            <td>
                                                                <%# Eval("Estado") %>&nbsp;
                                                            </td>
                                                            <td>
                                                                <asp:ImageButton ID="btnReintentar" runat="server" ImageUrl="~/Imagenes/reintentar.png" Visible='<%# visualizarReintentar(Eval("Estado")) %>' ToolTip="Reintentar BPM" CommandName="delete" />
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </ItemTemplate>
                                            </asp:TemplateField>                                
                                            <asp:TemplateField HeaderText="Asignar" ItemStyle-HorizontalAlign="Center">                                    
                                                <HeaderTemplate>
                                                    Asignar
                                                </HeaderTemplate>
                                                <ItemTemplate>                                        
                                                    <asp:ImageButton ID="btnAsignarId" CommandName="Update" runat="server" ImageUrl="~/Imagenes/asignar.png" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </td>
                            </tr>
                        </table>
                    </div>               
                </div>        
            </ContentTemplate>
            <Triggers>
                <asp:AsyncPostBackTrigger ControlID="btnFiltrar" />
                <asp:AsyncPostBackTrigger ControlID="txtBuscar" />
                <asp:AsyncPostBackTrigger ControlID="grdMateialAcademico" />
                <asp:AsyncPostBackTrigger ControlID="grdAreaAcademica" />
                <asp:AsyncPostBackTrigger ControlID="grdTipoMaterial" />
                <asp:AsyncPostBackTrigger ControlID="grdOrigen" />
                <asp:AsyncPostBackTrigger ControlID="grdIdioma" />
                <asp:AsyncPostBackTrigger ControlID="grdIndustria" />
                <asp:AsyncPostBackTrigger ControlID="grdAutores" />                
            </Triggers>
    </asp:UpdatePanel>        
</asp:Content>
