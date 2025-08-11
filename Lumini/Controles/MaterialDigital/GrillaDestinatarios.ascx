<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="GrillaDestinatarios.ascx.cs"
    Inherits="Lumini.Controles.MaterialDigital.GrillaDestinatarios" %>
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
<table style="width: 100%">
    <tr>
        <td style="width: 100%; text-align: left">
            <asp:Label ID="lblAlumnos" runat="server" Text="Alumnos del  Programa/Materia" CssClass="titleHeader"></asp:Label>
        </td>
    </tr>
</table>
<asp:GridView ID="grid" runat="server" AutoGenerateColumns="False" CellPadding="2"
    EnableModelValidation="True" Width="100%" OnRowCommand="gdvDestinatarios_RowCommand" OnDataBound="gridDestinatarios_dataBound" OnRowEditing="gdvDestinatarios_RowEditing">
    <Columns>
        <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Wrap="false" HeaderStyle-HorizontalAlign="Center"
            HeaderStyle-Wrap="false">
            <HeaderTemplate>
                Apellidos
            </HeaderTemplate>
            <ItemTemplate>
                <asp:Label runat="server" ID="lblApellidoCRM" Text='<%# DataBinder.Eval(Container.DataItem,"Apellido") %>' ToolTip='<%# ValidarAdNickName(Eval("ADNickName")) %>' ForeColor='<%# ValidarAdNickName(Eval("ADNickName")) == ""  ? System.Drawing.Color.Black : System.Drawing.Color.Red  %>'></asp:Label>
            </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Wrap="false" HeaderStyle-HorizontalAlign="Center"
            HeaderStyle-Wrap="false">
            <HeaderTemplate>
                Nombre
            </HeaderTemplate>
            <ItemTemplate>
                <asp:Label runat="server" ID="lblNombreCRM" Text='<%# DataBinder.Eval(Container.DataItem,"Nombre") %>' ToolTip='<%# ValidarAdNickName(Eval("ADNickName")) %>' ForeColor='<%# ValidarAdNickName(Eval("ADNickName")) == ""  ? System.Drawing.Color.Black : System.Drawing.Color.Red  %>'></asp:Label>
            </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Wrap="true" HeaderStyle-HorizontalAlign="Center"
            HeaderStyle-Wrap="false">
            <HeaderTemplate>
                Seg. Nombre
            </HeaderTemplate>
            <ItemTemplate>
                <asp:Label runat="server" ID="lblSegundoNombreCRM" Text='<%# DataBinder.Eval(Container.DataItem,"SegundoNombre") %>' ToolTip='<%# ValidarAdNickName(Eval("ADNickName")) %>' ForeColor='<%# ValidarAdNickName(Eval("ADNickName")) == ""  ? System.Drawing.Color.Black : System.Drawing.Color.Red  %>'></asp:Label>
            </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Wrap="false" HeaderStyle-HorizontalAlign="Center"
            HeaderStyle-Wrap="false">
            <HeaderTemplate>
                Tipo Doc
            </HeaderTemplate>
            <ItemTemplate>
                <asp:Label runat="server" ID="lblTipoDocumentoCRM" Text='<%# DataBinder.Eval(Container.DataItem,"TipoDocumento") %>' ToolTip='<%# ValidarAdNickName(Eval("ADNickName")) %>' ForeColor='<%# ValidarAdNickName(Eval("ADNickName")) == ""  ? System.Drawing.Color.Black : System.Drawing.Color.Red  %>'></asp:Label>
            </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Wrap="false" HeaderStyle-HorizontalAlign="Center"
            HeaderStyle-Wrap="false">
            <HeaderTemplate>
                Documento
            </HeaderTemplate>
            <ItemTemplate>
                <asp:Label runat="server" ID="lblDocumentoCRM" Text='<%# DataBinder.Eval(Container.DataItem,"Documento") %>' ToolTip='<%# ValidarAdNickName(Eval("ADNickName")) %>' ForeColor='<%# ValidarAdNickName(Eval("ADNickName")) == ""  ? System.Drawing.Color.Black : System.Drawing.Color.Red  %>'></asp:Label>
            </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField ItemStyle-HorizontalAlign="Center" Visible="false" ItemStyle-Wrap="false" HeaderStyle-HorizontalAlign="Center"
            HeaderStyle-Wrap="false">
            <HeaderTemplate>
                Equipo
            </HeaderTemplate>
            <ItemTemplate>
                <asp:Label runat="server" ID="lblEquipoCRM" Text='<%# DataBinder.Eval(Container.DataItem,"Equipo") %>' ToolTip='<%# ValidarAdNickName(Eval("Equipo")) %>' ForeColor='<%# ValidarAdNickName(Eval("ADNickName")) == ""  ? System.Drawing.Color.Black : System.Drawing.Color.Red  %>'></asp:Label>
            </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Wrap="false" HeaderStyle-HorizontalAlign="Center"
            HeaderStyle-Wrap="true">
            <HeaderTemplate>
                E-Mail
            </HeaderTemplate>
            <ItemTemplate>
                <asp:Label runat="server" ID="lblEmailCRM" Text='<%# DataBinder.Eval(Container.DataItem,"EMail") %>' ToolTip='<%# ValidarAdNickName(Eval("ADNickName")) %>' ForeColor='<%# ValidarAdNickName(Eval("ADNickName")) == ""  ? System.Drawing.Color.Black : System.Drawing.Color.Red  %>'></asp:Label>
            </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Wrap="false" HeaderStyle-HorizontalAlign="Center"
            HeaderStyle-Wrap="false">
            <HeaderTemplate>
                UserName
            </HeaderTemplate>
            <ItemTemplate>
                <%# DataBinder.Eval(Container.DataItem,"ADNickName") %>
            </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Wrap="false" HeaderStyle-HorizontalAlign="Center"
            HeaderStyle-Wrap="false">
            <HeaderTemplate>
                Password
            </HeaderTemplate>
            <ItemTemplate>
                <asp:Label runat="server" ID="lblPassword" Text='<%# GetPassword(Eval("Password")) %>' ToolTip='<%# ValidarPasswordCRM(Eval("InformacionCredenciales"),Eval("ADNickName"), Eval("Password"), Eval("Documento")) %>' ForeColor='<%# ValidarPasswordCRM(Eval("InformacionCredenciales"),Eval("ADNickName"), Eval("Password"), Eval("Documento")) == ""  ? System.Drawing.Color.Black : System.Drawing.Color.Red  %>'></asp:Label>
            </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Wrap="false" HeaderStyle-HorizontalAlign="Center"
            HeaderStyle-Wrap="false">
            <HeaderTemplate>
                Bloqueado
            </HeaderTemplate>
            <ItemTemplate>
                <asp:ImageButton ID="btnBloquearCRM" runat="server" BackColor="Transparent" ImageUrl='<%# Boolean.Parse(Eval("Activo").ToString()) ? "~/Imagenes/EnvioDigital/candado_abierto.png" : "~/Imagenes/EnvioDigital/candado_cerrado.png" %>' CommandName="bloquear" CommandArgument='<%# DataBinder.Eval(Container.DataItem,"Documento") %>' CssClass="btnBloquear" />
            </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Wrap="false" HeaderStyle-HorizontalAlign="Center"
            HeaderStyle-Wrap="false">
            <HeaderTemplate>
                Verificado
            </HeaderTemplate>
            <ItemTemplate>
                <asp:Image ID="imgInformacionCredenciales" runat="server" Width="20px" Height="20px" ImageUrl='<%# CheckVerificado(Eval("InformacionCredenciales"),Eval("ADNickName"), Eval("EmailVerificado")) ? "~/Imagenes/EnvioDigital/tick.png": "~/Imagenes/EnvioDigital/redcross.png"  %>' />
            </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Wrap="false" HeaderStyle-HorizontalAlign="Center"
            HeaderStyle-Wrap="false">
            <HeaderTemplate>
                Enviado
            </HeaderTemplate>
            <ItemTemplate>
                <asp:Image ID="imgVerificado" runat="server" Width="20px" Height="20px" ImageUrl='<%# Boolean.Parse(Eval("Enviado").ToString()) ? "~/Imagenes/EnvioDigital/tick.png": "~/Imagenes/EnvioDigital/redcross.png"  %>' />
            </ItemTemplate>
            <EditItemTemplate>
                <asp:CheckBox runat="server" ID="gdvDestinatarios_chkEnviado" Enabled='<%# Boolean.Parse(Eval("Enviado").ToString()) ? true: false  %>' Checked='<%# Boolean.Parse(Eval("Enviado").ToString()) ? true: false  %>' />
            </EditItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Wrap="false" HeaderStyle-HorizontalAlign="Center"
            HeaderStyle-Wrap="false">
            <HeaderTemplate>
                Editar
            </HeaderTemplate>
            <ItemTemplate>
                <asp:ImageButton ID="btnEditCRMRow" CommandName="Edit" runat="server" CssClass="GridBtn"
                    ImageUrl="~/Imagenes/EnvioDigital/edit-29.png"></asp:ImageButton>
            </ItemTemplate>
            <EditItemTemplate>
                <asp:ImageButton ID="btnSaveRowCRM" OnClick="SaveCRMButton_Click" runat="server" ImageUrl="~/Imagenes/EnvioDigital/Save.png"
                    CssClass="GridBtn" />
                <asp:ImageButton ID="btnCancelRowCRM" OnClick="CancelCRMButton_Click" runat="server" ImageUrl="~/Imagenes/EnvioDigital/cancel.png"
                    CssClass="GridBtn" />
            </EditItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Wrap="false" HeaderStyle-HorizontalAlign="Center"
            HeaderStyle-Wrap="false">
            <HeaderTemplate>
                Eliminar
            </HeaderTemplate>
            <ItemTemplate>
                <asp:ImageButton ID="btnEliminarAgregadoCRM" runat="server" ImageUrl="~/Imagenes/EnvioDigital/eliminar.png" CommandName="eliminar" CommandArgument='<%# Container.DataItemIndex %>' Visible='<%# !Convert.ToBoolean(DataBinder.Eval(Container.DataItem,"EnEliminacion").ToString()) %>' CssClass="btnEliminarAgregado" />
                <asp:ImageButton ID="btnAgregarEliminadoCRM" runat="server" ImageUrl="~/Imagenes/EnvioDigital/redo.png" CommandName="restaurar" CommandArgument='<%# Container.DataItemIndex %>' Visible='<%# Convert.ToBoolean(DataBinder.Eval(Container.DataItem,"EnEliminacion").ToString()) %>' CssClass="btnEliminarAgregado" />
            </ItemTemplate>
        </asp:TemplateField>
    </Columns>
    <HeaderStyle CssClass="gridHeader" />
    <RowStyle CssClass="gridDestinatarios" />
</asp:GridView>

<div id="agregarDestinatarios" style="margin-top: 15px; width: 100%; margin-bottom: 15px;">
    <div id="destAgregadosTitle" style="margin-bottom: 10px;">
        <asp:Label ID="lblAgregarDestinatarios" runat="server" Text="Destinatarios agregados" CssClass="titleHeader"></asp:Label>
    </div>
    <asp:GridView ID="gridDestinatariosAgregados" runat="server" ShowHeaderWhenEmpty="true" AutoGenerateColumns="False" CellPadding="2" EnableModelValidation="True" Width="100%" OnRowCommand="gdvDestinatariosAgregados_RowCommand" OnDataBound="gridDestinatariosAgregados_dataBound" OnRowEditing="gridDestinatariosAgregados_RowEditing">
        <Columns>
            <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Wrap="false" HeaderStyle-HorizontalAlign="Center"
                HeaderStyle-Wrap="false">
                <HeaderTemplate>
                    Apellidos
                </HeaderTemplate>
                <ItemTemplate>
                    <%# DataBinder.Eval(Container.DataItem,"Apellido") %>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox ID="destAgregados_txtApellido" runat="server" Enabled="true" Text='<%# DataBinder.Eval(Container.DataItem,"Apellido") %>'></asp:TextBox>
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Wrap="false" HeaderStyle-HorizontalAlign="Center"
                HeaderStyle-Wrap="false">
                <HeaderTemplate>
                    Nombre
                </HeaderTemplate>
                <ItemTemplate>
                    <%# DataBinder.Eval(Container.DataItem,"Nombre") %>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox ID="destAgregados_txtNombre" runat="server" Enabled="true" Text='<%# DataBinder.Eval(Container.DataItem,"Nombre") %>'></asp:TextBox>
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Wrap="true" HeaderStyle-HorizontalAlign="Center"
                HeaderStyle-Wrap="false">
                <HeaderTemplate>
                    Seg. Nombre
                </HeaderTemplate>
                <ItemTemplate>
                    <%# DataBinder.Eval(Container.DataItem,"SegundoNombre") %>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox ID="destAgregados_txtSegundoNombre" runat="server" Enabled="true" Text='<%# DataBinder.Eval(Container.DataItem,"SegundoNombre") %>'></asp:TextBox>
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Wrap="false" HeaderStyle-HorizontalAlign="Center"
                HeaderStyle-Wrap="false">
                <HeaderTemplate>
                    Tipo Doc
                </HeaderTemplate>
                <ItemTemplate>
                    <asp:Label runat="server" ID="lblTipoDocumento" Text='<%# DataBinder.Eval(Container.DataItem,"TipoDocumento") %>' ToolTip='<%# ValidarAdNickName(Eval("ADNickName")) %>' ForeColor='<%# ValidarAdNickName(Eval("ADNickName")) == ""  ? System.Drawing.Color.Black : System.Drawing.Color.Red  %>'></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:DropDownList runat="server" ID="destAgregados_ddlTipoDocumento" onchange="javascript:DisableValidator()" Enabled="true" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Wrap="false" HeaderStyle-HorizontalAlign="Center"
                HeaderStyle-Wrap="false">
                <HeaderTemplate>
                    Documento
                </HeaderTemplate>
                <ItemTemplate>
                    <asp:Label runat="server" ID="lblDocumento" Text='<%# DataBinder.Eval(Container.DataItem,"Documento") %>' ToolTip='<%# ValidarAdNickName(Eval("ADNickName")) %>' ForeColor='<%# ValidarAdNickName(Eval("ADNickName")) == ""  ? System.Drawing.Color.Black : System.Drawing.Color.Red  %>'></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox ID="destAgregados_txtDocumento" runat="server" onblur="javascript:DisableValidator()" Enabled="true" Text='<%# DataBinder.Eval(Container.DataItem,"Documento") %>'></asp:TextBox><br />
                    <asp:RegularExpressionValidator ControlToValidate="destAgregados_txtDocumento" ID="rexvDocumento" runat="server" ErrorMessage="El DNI no debe contener puntos (.)" ValidationExpression="^[^.]+$" Display="Dynamic"></asp:RegularExpressionValidator>
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField ItemStyle-HorizontalAlign="Center" Visible="false" ItemStyle-Wrap="false" HeaderStyle-HorizontalAlign="Center"
                HeaderStyle-Wrap="false">
                <HeaderTemplate>
                    Equipo
                </HeaderTemplate>
                <ItemTemplate>
                    <asp:Label runat="server" ID="lblEquipoCRM" Text='<%# DataBinder.Eval(Container.DataItem,"Equipo") %>' ToolTip='<%# ValidarAdNickName(Eval("Equipo")) %>' ForeColor='<%# ValidarAdNickName(Eval("ADNickName")) == ""  ? System.Drawing.Color.Black : System.Drawing.Color.Red  %>'></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox ID="destAgregados_txtEquipo" runat="server" Enabled="true" Text='<%# DataBinder.Eval(Container.DataItem,"Equipo") %>'></asp:TextBox>
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Wrap="false" HeaderStyle-HorizontalAlign="Center"
                HeaderStyle-Wrap="true">
                <HeaderTemplate>
                    E-Mail
                </HeaderTemplate>
                <ItemTemplate>
                    <asp:Label runat="server" ID="lblEmail" Text='<%# DataBinder.Eval(Container.DataItem,"EMail") %>' ToolTip='<%# ValidarEmail(Eval("EmailVerificado")) %>' ForeColor='<%# ValidarEmail(Eval("EmailVerificado")) == ""  ? System.Drawing.Color.Black : System.Drawing.Color.Red  %>'></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox ID="destAgregados_txtEmail" runat="server" Enabled="true" Text='<%# DataBinder.Eval(Container.DataItem,"EMail") %>'></asp:TextBox>
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Wrap="false" HeaderStyle-HorizontalAlign="Center"
                HeaderStyle-Wrap="false">
                <HeaderTemplate>
                    UserName
                </HeaderTemplate>
                <ItemTemplate>
                    <%# DataBinder.Eval(Container.DataItem,"ADNickName") %>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Wrap="false" HeaderStyle-HorizontalAlign="Center" HeaderStyle-Wrap="false">
                <HeaderTemplate>
                    Password
                </HeaderTemplate>
                <ItemTemplate>
                    <asp:Label runat="server" ID="lblPassword" Text='<%# GetPassword(Eval("Password")) %>' ToolTip='<%# ValidarPassword(Eval("InformacionCredenciales"),Eval("ADNickName"), Eval("Password"), Eval("Nombre"), Eval("Documento")) %>' ForeColor='<%# ValidarPassword(Eval("InformacionCredenciales"),Eval("ADNickName"), Eval("Password"), Eval("Nombre"), Eval("Documento")) == ""  ? System.Drawing.Color.Black : System.Drawing.Color.Red  %>'></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Wrap="false" HeaderStyle-HorizontalAlign="Center"
                HeaderStyle-Wrap="false">
                <HeaderTemplate>
                    Bloqueado
                </HeaderTemplate>
                <ItemTemplate>
                    <asp:ImageButton ID="btnBloquear" runat="server" BackColor="Transparent" ImageUrl=' <%# Boolean.Parse(Eval("Activo").ToString())  ? "~/Imagenes/EnvioDigital/candado_abierto.png": "~/Imagenes/EnvioDigital/candado_cerrado.png" %>' CommandName="bloquear" CommandArgument='<%# DataBinder.Eval(Container.DataItem,"Documento") %>' CssClass="btnBloquear" />
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Wrap="false" HeaderStyle-HorizontalAlign="Center"
                HeaderStyle-Wrap="false">
                <HeaderTemplate>
                    Excluído
                </HeaderTemplate>
                <ItemTemplate>
                    <asp:Image ID="imgExcluido" runat="server" Width="20px" Height="20px" ImageUrl='<%# Boolean.Parse(Eval("Excluido").ToString()) ? "~/Imagenes/EnvioDigital/tick.png": "~/Imagenes/EnvioDigital/redcross.png"  %>' />
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:CheckBox runat="server" ID="destAgregados_chkExcluido" Checked='<%# Boolean.Parse(Eval("Excluido").ToString()) ? true: false  %>' />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Wrap="false" HeaderStyle-HorizontalAlign="Center"
                HeaderStyle-Wrap="false">
                <HeaderTemplate>
                    Verificado
                </HeaderTemplate>
                <ItemTemplate>
                    <asp:Image ID="imgVerificado" runat="server" Width="20px" Height="20px" ImageUrl='<%# CheckVerificado(Eval("InformacionCredenciales"),Eval("ADNickName"), Eval("EmailVerificado")) ? "~/Imagenes/EnvioDigital/tick.png": "~/Imagenes/EnvioDigital/redcross.png"  %>' />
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
                    <asp:ImageButton ID="btnEditRow" CommandName="Edit" runat="server" Visible='<%# !EsMaterialAcademico(DataBinder.Eval(Container.DataItem,"ADNickName")) %>' CssClass="GridBtn"
                        ImageUrl="~/Imagenes/EnvioDigital/edit-29.png"></asp:ImageButton>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:ImageButton ID="btnSaveRow" OnClick="SaveButton_Click" runat="server" ImageUrl="~/Imagenes/EnvioDigital/Save.png"
                        CssClass="GridBtn" />
                    <asp:ImageButton ID="btnCancelRow" OnClick="CancelButton_Click" OnClientClick="return true;" runat="server" ImageUrl="~/Imagenes/EnvioDigital/cancel.png"
                        CssClass="GridBtn" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Wrap="false" HeaderStyle-HorizontalAlign="Center"
                HeaderStyle-Wrap="false">
                <HeaderTemplate>
                    Eliminar
                </HeaderTemplate>
                <ItemTemplate>
                    <asp:ImageButton ID="btnEliminarAgregado" runat="server" ImageUrl="~/Imagenes/EnvioDigital/eliminar.png" CommandName="eliminar" CommandArgument='<%# Container.DataItemIndex %>' Visible='<%# !EsMaterialAcademico(DataBinder.Eval(Container.DataItem,"ADNickName")) && !Convert.ToBoolean(DataBinder.Eval(Container.DataItem,"EnEliminacion").ToString()) %>' CssClass="btnEliminarAgregado" />
                    <asp:ImageButton ID="btnAgregarEliminado" runat="server" ImageUrl="~/Imagenes/EnvioDigital/redo.png" CommandName="restaurar" CommandArgument='<%# Container.DataItemIndex %>' Visible='<%# !EsMaterialAcademico(DataBinder.Eval(Container.DataItem,"ADNickName")) && Convert.ToBoolean(DataBinder.Eval(Container.DataItem,"EnEliminacion").ToString()) %>' CssClass="btnEliminarAgregado" />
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
    <div id="uploadDestinatarios" style="margin-top: 10px;">
        <cc1:AsyncFileUpload ID="fileUploadExcel" runat="server" ThrobberID="Throbber" Width="350px"
            OnUploadedComplete="fileUpload_Complete" CompleteBackColor="#009933" OnClientUploadStarted="FileUploadXLS_Started" />
        <asp:Image runat="server" ID="Throbber" src="/Imagenes/EnvioDigital/loading.gif"
            Style="width: 25px; height: 25px" alt="loading" />
        <asp:Button ID="btnAgregar" runat="server" Text="Importar" Width="125px" CssClass="btnDestinatario"
            OnClick="btnAgregar_Click" />
        <asp:Button ID="btnEliminarAgregados" runat="server" Text="Limpiar Grilla"
            Width="125px" CssClass="btnDestinatario" OnClick="btnEliminarAgregados_Click" />
    </div>
</div>
