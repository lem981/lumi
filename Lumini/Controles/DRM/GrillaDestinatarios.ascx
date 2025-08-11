<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="GrillaDestinatarios.ascx.cs"
    Inherits="Lumini.Controles.DRM.GrillaDestinatarios" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<script type="text/javascript">
    function DisableValidator() {
        var validatorExp = $("[id*='rexvDocumento']");
        var ddlTipo = $("select[id*='destAgregados_ddlTipoDocumento']");
        
        if (ddlTipo.find(":selected").text() != "DNI")
            ValidatorEnable(validatorExp[0], false);
        else
            ValidatorEnable(validatorExp[0], true);
    }                   
</script>
<table style="width: 100%; display:none;">
    <tr>
        <td style="width: 100%; text-align: left">
            <asp:Label ID="lblAlumnos" runat="server" Text="Destinatarios" CssClass="titleHeader"></asp:Label>
        </td>
    </tr>
</table>

<div id="agregarDestinatarios" style="margin-top: 15px; width: 100%; margin-bottom: 15px;">
    <div id="destAgregadosTitle" style="margin-bottom:10px;">
        <asp:Label ID="lblAgregarDestinatarios" runat="server" Text="Destinatarios" CssClass="titleHeader"></asp:Label>
    </div>

     <asp:UpdatePanel ID="upDestinatarios" runat="server">
        <ContentTemplate>
        <asp:GridView ID="gridDestinatariosAgregados" Visible="false"  ShowHeader="true" runat="server" ShowFooter="true" ShowHeaderWhenEmpty="true" AutoGenerateColumns="False" CellPadding="2" EnableModelValidation="True" Width="100%" OnRowCommand="gdvDestinatariosAgregados_RowCommand" OnDataBound="gridDestinatariosAgregados_dataBound" OnRowEditing="gridDestinatariosAgregados_RowEditing">
            <Columns>
                <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Wrap="false" HeaderStyle-HorizontalAlign="Center"
                    HeaderStyle-Wrap="false">
                    <HeaderTemplate>
                        Apellidos
                    </HeaderTemplate>
                    <ItemTemplate>
                        <%# DataBinder.Eval(Container.DataItem, "Usuario.Apellido")%>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:TextBox ID="destAgregados_txtApellido" runat="server" Enabled="true" Text='<%# DataBinder.Eval(Container.DataItem,"Usuario.Apellido") %>'></asp:TextBox>
                        <div><asp:RequiredFieldValidator id="dtxtApellido" runat="server"  ValidationGroup="DatosDestinatariosEdit"  ControlToValidate="destAgregados_txtApellido"  ErrorMessage="El campo es requerido."
      ForeColor="Red" Display="Dynamic"></asp:RequiredFieldValidator></div>
                    </EditItemTemplate>
                    <FooterTemplate>
                        <asp:TextBox ID="destAgregados_txtApellidoFooter" runat="server" Enabled="true" Text='<%# DataBinder.Eval(Container.DataItem,"Usuario.Apellido") %>'></asp:TextBox>
                        <div><asp:RequiredFieldValidator id="dtxtApellidoFooter" runat="server" ValidationGroup="DatosDestinatarios"   ControlToValidate="destAgregados_txtApellidoFooter"  ErrorMessage="El campo es requerido."
      ForeColor="Red" Display="Dynamic"></asp:RequiredFieldValidator></div>
                    </FooterTemplate>
                </asp:TemplateField>
                <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Wrap="false" HeaderStyle-HorizontalAlign="Center"
                    HeaderStyle-Wrap="false">
                    <HeaderTemplate>
                        Nombre
                    </HeaderTemplate>
                    <ItemTemplate>
                        <%# DataBinder.Eval(Container.DataItem, "Usuario.Nombre")%>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:TextBox ID="destAgregados_txtNombre" runat="server" Enabled="true" Text='<%# DataBinder.Eval(Container.DataItem,"Usuario.Nombre") %>'></asp:TextBox>
                        <div><asp:RequiredFieldValidator id="txtNombre" runat="server"  ValidationGroup="DatosDestinatariosEdit"  ControlToValidate="destAgregados_txtNombre"  ErrorMessage="El campo es requerido."
      ForeColor="Red" Display="Dynamic"></asp:RequiredFieldValidator></div>
                    </EditItemTemplate>
                    <FooterTemplate>
                        <asp:TextBox ID="destAgregados_txtNombreFooter" runat="server" Enabled="true" Text='<%# DataBinder.Eval(Container.DataItem,"Usuario.Nombre") %>'></asp:TextBox>
                        <div><asp:RequiredFieldValidator id="txtNombreFooter"  ValidationGroup="DatosDestinatarios"  runat="server"  ControlToValidate="destAgregados_txtNombreFooter"  ErrorMessage="El campo es requerido."
      ForeColor="Red" Display="Dynamic"></asp:RequiredFieldValidator></div>
                    </FooterTemplate>
                </asp:TemplateField>
                <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Wrap="true" HeaderStyle-HorizontalAlign="Center"
                    HeaderStyle-Wrap="false">
                    <HeaderTemplate>
                        Seg. Nombre
                    </HeaderTemplate>
                    <ItemTemplate>
                        <%# DataBinder.Eval(Container.DataItem, "Usuario.SegundoNombre")%>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:TextBox ID="destAgregados_txtSegundoNombre" runat="server" Enabled="true" Text='<%# DataBinder.Eval(Container.DataItem,"Usuario.SegundoNombre") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <FooterTemplate>
                        <asp:TextBox ID="destAgregados_txtSegundoNombreFooter" runat="server" Enabled="true" Text='<%# DataBinder.Eval(Container.DataItem,"Usuario.SegundoNombre") %>'></asp:TextBox>
                    </FooterTemplate>
                </asp:TemplateField>
                <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Wrap="false" HeaderStyle-HorizontalAlign="Center"
                    HeaderStyle-Wrap="true">
                    <HeaderTemplate>
                        E-Mail
                    </HeaderTemplate>
                    <ItemTemplate>
                        <asp:Label runat="server" ID="lblEmail" Text='<%# DataBinder.Eval(Container.DataItem,"Usuario.Email") %>' ToolTip='<%# ValidarEmail(Eval("EmailVerificado")) %>' ForeColor='<%# ValidarEmail(Eval("EmailVerificado"))   == "" && !ValidarDuplicado(Eval("Usuario.Email"))? System.Drawing.Color.Black : System.Drawing.Color.Red  %>'></asp:Label>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:TextBox ID="destAgregados_txtEmail" runat="server" Enabled="true" Text='<%# DataBinder.Eval(Container.DataItem,"Usuario.Email") %>'></asp:TextBox>
                         <div><asp:RequiredFieldValidator ValidationGroup="DatosDestinatariosEdit" id="txtEmail" runat="server"  ControlToValidate="destAgregados_txtEmail"  ErrorMessage="Debe ingresar un mail válido."
      ForeColor="Red" Display="Dynamic" ValidationExpression="^[_a-z0-9-]+(.[_a-z0-9-]+)*@[a-z0-9-]+(.[a-z0-9-]+)*(.[a-z]{2,4})$"></asp:RequiredFieldValidator></div>
                         <asp:label id="msjEmail" runat="server" visible="false"></asp:label>
                    </EditItemTemplate>
                    <FooterTemplate>
                        <asp:TextBox ID="destAgregados_txtEmailFooter" runat="server" Enabled="true" Text='<%# DataBinder.Eval(Container.DataItem,"Usuario.Email") %>'></asp:TextBox>
                        <div><asp:RequiredFieldValidator ValidationGroup="DatosDestinatarios" id="txtEmailFooter" runat="server"  ControlToValidate="destAgregados_txtEmailFooter"  ErrorMessage="Debe ingresar un mail válido."
      ForeColor="Red" Display="Dynamic" ValidationExpression="^[_a-z0-9-]+(.[_a-z0-9-]+)*@[a-z0-9-]+(.[a-z0-9-]+)*(.[a-z]{2,4})$"></asp:RequiredFieldValidator></div>

                         <asp:label id="msjEmailFooter" runat="server" visible="false"></asp:label>
                    </FooterTemplate>
                </asp:TemplateField>
          
                <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Wrap="false" HeaderStyle-HorizontalAlign="Center"
                    HeaderStyle-Wrap="false">
                    <HeaderTemplate>
                        Enviado
                    </HeaderTemplate>
                    <ItemTemplate>
                        <asp:Image ID="imgEnviado" runat="server" Width="20px" Height="20px" ImageUrl='<%# Boolean.Parse(Eval("Enviado").ToString()) ? "~/Imagenes/EnvioDigital/tick.png": "~/Imagenes/EnvioDigital/redcross.png"  %>' />
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:CheckBox runat="server" ID="destAgregados_chkEnviado" Enabled='<%# Boolean.Parse(Eval("Enviado").ToString()) ? true: false  %>' Checked='<%# Boolean.Parse(Eval("Enviado").ToString()) ? true: false  %>' />
                    </EditItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Wrap="false" HeaderStyle-HorizontalAlign="Center"
                    HeaderStyle-Wrap="false">
                    <HeaderTemplate>
                        Editar
                    </HeaderTemplate>
                    <ItemTemplate>
                        <asp:ImageButton ID="btnEditRow" CommandName="Edit" Enabled='<%# EdicionHabilitada() %>' runat="server" Visible='<%# !EsMaterialAcademico(DataBinder.Eval(Container.DataItem,"Usuario.Email")) %>' CssClass="GridBtn"
                            ImageUrl="~/Imagenes/EnvioDigital/edit-29.png"></asp:ImageButton>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:ImageButton ID="btnSaveRow" OnClick="SaveButton_Click" ValidationGroup="DatosDestinatariosEdit" runat="server" ImageUrl="~/Imagenes/EnvioDigital/Save.png"
                            CssClass="GridBtn" />
                        <asp:ImageButton ID="btnCancelRow" OnClick="CancelButton_Click" OnClientClick="return true;" runat="server" ImageUrl="~/Imagenes/EnvioDigital/cancel.png"
                            CssClass="GridBtn" />
                    </EditItemTemplate>
                    <FooterTemplate>
                        <asp:ImageButton ID="btnSaveRow"  Enabled='<%# EdicionHabilitada() %>' ValidationGroup="DatosDestinatarios" OnClick="AddButton_Click" runat="server" ImageUrl="~/Imagenes/EnvioDigital/Save.png"
                            CssClass="GridBtn" />
                        <asp:ImageButton ID="btnCancelFooterRow" Enabled='<%# EdicionHabilitada() %>'  OnClick="CancelFooterButton_Click" runat="server" ImageUrl="~/Imagenes/EnvioDigital/cancel.png"
                            CssClass="GridBtn" />
                    </FooterTemplate>
               
                </asp:TemplateField>
                <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Wrap="false" HeaderStyle-HorizontalAlign="Center"
                    HeaderStyle-Wrap="false">
                    <HeaderTemplate>
                        Eliminar
                    </HeaderTemplate>
                    <ItemTemplate>
                        <asp:ImageButton ID="btnEliminarAgregado" runat="server" Enabled='<%# EdicionHabilitada() %>' ImageUrl="~/Imagenes/EnvioDigital/eliminar.png" CommandName="eliminar" CommandArgument='<%# Container.DataItemIndex %>' Visible='<%# !EsMaterialAcademico(DataBinder.Eval(Container.DataItem,"Usuario.Email")) && !Convert.ToBoolean(DataBinder.Eval(Container.DataItem,"EnEliminacion").ToString()) %>' CssClass="btnEliminarAgregado"/>
                        <asp:ImageButton ID="btnAgregarEliminado" runat="server" Enabled='<%# EdicionHabilitada() %>' ImageUrl="~/Imagenes/EnvioDigital/redo.png" CommandName="restaurar" CommandArgument='<%# Container.DataItemIndex %>' Visible='<%# !EsMaterialAcademico(DataBinder.Eval(Container.DataItem,"Usuario.Email")) && Convert.ToBoolean(DataBinder.Eval(Container.DataItem,"EnEliminacion").ToString()) %>' CssClass="btnEliminarAgregado"/>
                    </ItemTemplate>
                </asp:TemplateField>
           
            </Columns>
        
            <EmptyDataTemplate>
                <asp:Label ID="lblEmpty" runat="server" Text="No se agregaron Destinatarios"></asp:Label>
            </EmptyDataTemplate>
            <HeaderStyle CssClass="gridHeader" />
            <RowStyle CssClass="gridRow" />
            <FooterStyle CssClass="gridRow"  HorizontalAlign="Center" Wrap="false"  />
            <EmptyDataRowStyle CssClass="gridRowEmpty" />
        </asp:GridView>

        <asp:GridView ID="gridDestinatariosAgregadosPublishing"  Visible="false" ShowHeader="true" runat="server" ShowFooter="true" ShowHeaderWhenEmpty="true" AutoGenerateColumns="False" CellPadding="2" EnableModelValidation="True" Width="100%" OnDataBound="gridDestinatariosAgregadosPublishing_dataBound"  OnRowCommand="gridDestinatariosAgregadosPublishing_RowCommand"  OnRowEditing="gridDestinatariosAgregadosPublishing_RowEditing">
            <Columns>
                <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Wrap="false" HeaderStyle-HorizontalAlign="Center"
                    HeaderStyle-Wrap="false">
                    <HeaderTemplate>
                        Apellidos
                    </HeaderTemplate>
                    <ItemTemplate>
                        <%# DataBinder.Eval(Container.DataItem, "UsuarioPublishing.UsuarioApellido")%>
                    </ItemTemplate>
                
                
                </asp:TemplateField>
                <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Wrap="false" HeaderStyle-HorizontalAlign="Center"
                    HeaderStyle-Wrap="false">
                    <HeaderTemplate>
                        Nombre
                    </HeaderTemplate>
                    <ItemTemplate>
                        <%# DataBinder.Eval(Container.DataItem, "UsuarioPublishing.UsuarioNombre")%>
                    </ItemTemplate>
               
                
                </asp:TemplateField>
                <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Wrap="true" HeaderStyle-HorizontalAlign="Center"
                    HeaderStyle-Wrap="false">
                    <HeaderTemplate>
                        Seg. Nombre
                    </HeaderTemplate>
                    <ItemTemplate>
                        <%# DataBinder.Eval(Container.DataItem, "UsuarioPublishing.UsuarioSegundoNombre")%>
                    </ItemTemplate>
                
                </asp:TemplateField>
                <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Wrap="false" HeaderStyle-HorizontalAlign="Center"
                    HeaderStyle-Wrap="true">
                    <HeaderTemplate>
                        E-Mail
                    </HeaderTemplate>
                    <ItemTemplate>
                        <asp:Label runat="server" ID="lblEmail" Text='<%# DataBinder.Eval(Container.DataItem,"UsuarioPublishing.UsuarioEmail") %>'  ></asp:Label>
                    </ItemTemplate>
               
              
                </asp:TemplateField>
          
                <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Wrap="false" HeaderStyle-HorizontalAlign="Center"
                    HeaderStyle-Wrap="false">
                    <HeaderTemplate>
                        Enviado
                    </HeaderTemplate>
                    <ItemTemplate>
                        <asp:Image ID="imgEnviado" runat="server" Width="20px" Height="20px" ImageUrl='<%# Boolean.Parse(Eval("Enviado").ToString()) ? "~/Imagenes/EnvioDigital/tick.png": "~/Imagenes/EnvioDigital/redcross.png"  %>' />
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:CheckBox runat="server" ID="destAgregados_chkEnviado" Enabled='<%# Boolean.Parse(Eval("Enviado").ToString()) ? true: false  %>' Checked='<%# Boolean.Parse(Eval("Enviado").ToString()) ? true: false  %>' />
                    </EditItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Wrap="false" HeaderStyle-HorizontalAlign="Center"
                    HeaderStyle-Wrap="false">
                    <HeaderTemplate>
                        Editar
                    </HeaderTemplate>
                    <ItemTemplate>
                        <asp:ImageButton ID="btnEditRow" CommandName="Edit" Enabled='<%# EdicionHabilitada() %>' runat="server" Visible='<%# !EsMaterialAcademico(DataBinder.Eval(Container.DataItem,"Usuario.Email")) %>' CssClass="GridBtn"
                            ImageUrl="~/Imagenes/EnvioDigital/edit-29.png"></asp:ImageButton>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:ImageButton ID="btnSaveRow" OnClick="SavePublishingButton_Click" ValidationGroup="DatosDestinatariosEdit" runat="server" ImageUrl="~/Imagenes/EnvioDigital/Save.png"
                            CssClass="GridBtn" />
                        <asp:ImageButton ID="btnCancelRow" OnClick="CancelPublishingButton_Click" OnClientClick="return true;" runat="server" ImageUrl="~/Imagenes/EnvioDigital/cancel.png"
                            CssClass="GridBtn" />
                    </EditItemTemplate>
                
               
                </asp:TemplateField>
                <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Wrap="false" HeaderStyle-HorizontalAlign="Center"
                    HeaderStyle-Wrap="false">
                    <HeaderTemplate>
                        Eliminar
                    </HeaderTemplate>
                    <ItemTemplate>
                        <asp:ImageButton ID="btnEliminarAgregado" runat="server" Enabled='false' ImageUrl="~/Imagenes/EnvioDigital/eliminar.png" CommandName="eliminar" CommandArgument='<%# Container.DataItemIndex %>' Visible='<%# !EsMaterialAcademico(DataBinder.Eval(Container.DataItem,"Usuario.Email")) && !Convert.ToBoolean(DataBinder.Eval(Container.DataItem,"EnEliminacion").ToString()) %>' CssClass="btnEliminarAgregado"/>
                        <asp:ImageButton ID="btnAgregarEliminado" runat="server" Enabled='false' ImageUrl="~/Imagenes/EnvioDigital/redo.png" CommandName="restaurar" CommandArgument='<%# Container.DataItemIndex %>' Visible='<%# !EsMaterialAcademico(DataBinder.Eval(Container.DataItem,"Usuario.Email")) && Convert.ToBoolean(DataBinder.Eval(Container.DataItem,"EnEliminacion").ToString()) %>' CssClass="btnEliminarAgregado"/>
                    </ItemTemplate>
                </asp:TemplateField>
           
            </Columns>
        
            <EmptyDataTemplate>
                <asp:Label ID="lblEmpty" runat="server" Text="No se agregaron Destinatarios"></asp:Label>
            </EmptyDataTemplate>
            <HeaderStyle CssClass="gridHeader" />
            <RowStyle CssClass="gridRow" />
            <EmptyDataRowStyle CssClass="gridRowEmpty" />
        </asp:GridView>
    </ContentTemplate>
     <Triggers>
        <asp:AsyncPostBackTrigger ControlID="gridDestinatariosAgregados" />
    </Triggers>
  </asp:UpdatePanel>  


   <cc1:ModalPopupExtender ID="ModalPopupMessageBox3" runat="server" TargetControlID="btnfakeBis3"
    CancelControlID="btnCerrar2" PopupControlID="pnlMessageBox3" BackgroundCssClass="modalBackground"
     />
        <asp:Button ID="btnfakeBis3" runat="server" Style="display: none" />
        <asp:Panel ID="pnlMessageBox3" CssClass="messageBox" runat="server" Style="display: none;">
            <asp:UpdatePanel runat="server" UpdateMode="Conditional"  ID="upMensaje3">
                <ContentTemplate>
                    <asp:Literal runat="server" ID="lblMessageError3"></asp:Literal>
                    <br />
                    <br />            
                </ContentTemplate>
            </asp:UpdatePanel>
            <input type="button" id="btnCerrar2" value="Cerrar" runat="server" />
        </asp:Panel>



    <asp:UpdatePanel ID="upDestinatarioXLS" runat="server">
        <ContentTemplate>
                    <div id="uploadDestinatarios" style="margin-top:10px;" runat="server">
                        <cc1:AsyncFileUpload ID="fileUploadExcel" runat="server" ThrobberID="Throbber" Width="350px"
                            OnUploadedComplete="fileUpload_Complete" 
                            OnClientUploadError = "FileUploadXLS_Error"
                            CompleteBackColor="#009933" 
                            OnClientUploadStarted="FileUploadXLS_Started" />
                        <asp:Image runat="server" ID="Throbber" src="/Imagenes/EnvioDigital/loading.gif"
                                        Style="width: 25px; height:25px" alt="loading" />
                        <asp:Button ID="btnAgregar" runat="server" Text="Importar" Width="125px" CssClass="btnDestinatario"
                            OnClick="btnAgregar_Click" />
                        <asp:Button ID="btnEliminarAgregados" runat="server" Text="Limpiar Grilla" 
                            Width="125px" CssClass="btnDestinatario" onclick="btnEliminarAgregados_Click" />
                    </div>
        </ContentTemplate>
    </asp:UpdatePanel>


</div>



