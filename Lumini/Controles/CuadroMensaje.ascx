<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="CuadroMensaje.ascx.cs"
    Inherits="Lumini.CuadroMensaje" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<cc1:ModalPopupExtender ID="ModalPopupMessageBox" runat="server" TargetControlID="btnfakeBis"
    CancelControlID="btnCerrar" PopupControlID="pnlMessageBox" BackgroundCssClass="modalBackground"
    BehaviorID="programmaticModalPopupBehavior" />
<asp:Button ID="btnfakeBis" runat="server" Style="display: none" />
<asp:Panel ID="pnlMessageBox" CssClass="messageBox" runat="server" Style="display: none;">
    <asp:UpdatePanel runat="server" UpdateMode="Conditional"  ID="upMensaje">
        <ContentTemplate>
            <asp:Literal runat="server" ID="lblMessageError"></asp:Literal>
            <br />
            <br />            
        </ContentTemplate>
    </asp:UpdatePanel>
    <input type="button" id="btnCerrar" value="Cerrar" runat="server" />
</asp:Panel>
