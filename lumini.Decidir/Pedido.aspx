<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Pedido.aspx.cs" Inherits="lumini.Decidir.Pedido" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Formulario de Pedido</title>
</head>
<body>
    <form id="form1"  ACTION="https://sps.decidir.com/sps-ar/Validar" METHOD="POST" ">
 
		<input type="text" name="NROCOMERCIO" value="00240403" size=8 maxlength=8 
            style="width: 87px">
		<input type="text" name="NROOPERACION" value="1234" size=10 maxlength=10>
		<input type="text" name="MEDIODEPAGO" value="1" size=12>
		<input type="text" name="MONTO" value="10" size=12 maxlength=12>
		<input type="text" name="CUOTAS" value="01" size=12>
		<input type="text" name="URLDINAMICA" value=“http://localhost/decidir/IAE_Decidir.aspx" size=17 style="width: 255px"><br />
        <br />
        <br />
        <br />
        <br />
&nbsp;
		
		<input type="SUBMIT" value="Aceptar" name="ok" class="botones"></form>
</body>
</html>