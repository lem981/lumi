<%@ Page Language="C#" MasterPageFile="~/Contenedor.Master" AutoEventWireup="true"
    CodeBehind="SinAcceso.aspx.cs" Inherits="Lumini.SinAcceso" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="App_Themes/Principal/default.css" rel="stylesheet" type="text/css" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="body" runat="server">
    <div class="aireLogin">
        &nbsp;</div>
    <div class="login" id="divData" runat="server" style="width: 100%">
        <table border="0" cellpadding="0" cellspacing="0"  align="center">
            <tr>
                <td align="center">
                    <table width="350">
                        <tr>
                            <td align="left" colspan="3">
                                <div class="aire1">
                                    &nbsp;</div>
                                <div class="aire1">
                                    &nbsp;</div>
                                <div class="aire1">
                                    &nbsp;</div>
                                <div class="aire1">
                                    &nbsp;</div>
                                <div class="aire1">
                                    &nbsp;</div>
                                <div class="aire1">
                                    &nbsp;</div>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2" align="left" style="width: 180px" class="modalPopup">
                                <asp:Label ID="lblSinPermiso" runat="server" Text="No posee permisos suficientes para acceder al formulario"></asp:Label>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
    </div>
    <br />
</asp:Content>
