<%@ Page Title="" Language="C#" AutoEventWireup="true"
    CodeBehind="RegeneraPDF.aspx.cs" Inherits="Lumini.RegeneraPDF" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>IAE</title>
    <script type="text/javascript" src="Scripts/jquery-1.9.1.js"></script>
    <link href="App_Themes/Principal/MaterialDigital.css" rel="stylesheet" type="text/css" />
    <link rel="stylesheet" href="App_Themes/Principal/jquery-ui.css" />
    <script type="text/javascript" src="Scripts/jquery-ui.js"></script>
</head>
<body>
    <form id="form1" runat="server">
        <asp:TextBox ID="desde" runat="server"></asp:TextBox>
        <asp:TextBox ID="hasta" runat="server"></asp:TextBox>
        <asp:TextBox TextMode="MultiLine" runat="server" ID="txtProcesados"></asp:TextBox>
        <asp:TextBox TextMode="MultiLine" runat="server" ID="txtError"></asp:TextBox>

        <asp:Button runat="server" ID="btnRegenerar" Text="RegenerarPDFs" />
    </form>
</body>
</html>




