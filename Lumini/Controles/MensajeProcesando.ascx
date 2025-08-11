<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="MensajeProcesando.ascx.cs"
    Inherits="PAC.SGP.AP.Crontroles.MensajeProcesando" %>
<asp:UpdateProgress ID="UpdateProgress2" runat="server" AssociatedUpdatePanelID="">
    <ProgressTemplate>
        <div id="progressBackgroundFilter">
        </div>
        <div class="processMessage">
            <asp:Image ID="Image14" runat="server" ImageUrl="~/Imagenes/Send.gif" />
            <br />
            <br />
            Cargando....
        </div>
    </ProgressTemplate>
</asp:UpdateProgress>
