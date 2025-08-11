<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="SimulaPedido.aspx.cs" Inherits="lumini.Decidir.SimulaPedido" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title></title>
</head>
<body>
  
    <form id="form1" action="https://sps.decidir.com/sps-ar/Validar" method= "post" >
		Código Cliente:
		<input type="text" name="NROCOMERCIO" value="00240403" size=8 maxlength=8 
            style="width: 84px"> <br />
		NroOperacion:
		<input type="text" name="NROOPERACION" value="123456" size=10 maxlength=10><br />
		Medio de Pago: 		<input type="text" name="MEDIODEPAGO" value="1" size=12><br />
		Monto:
		<input type="text" name="MONTO" value="10" size=12 maxlength=12><br />
		Cuotas:
		<input type="text" name="CUOTAS" value="01" size=12><br />
        Instituto/Empresa:
        <input type="text" name="txtInstituto" value="prueba inst" maxlength=100><br />
        Para Uso:
        <input type="text" name="cboParaUso" value="1" ><br />
		Retorno:
		<input type="text" name="URLDINAMICA" 
        value=http://testpublishingDecidir.iae.edu.ar/decidir/IAE_Decidir.aspx size=17 
            style="width: 335px"><br />
        <br />
        <br />
        <br />
        <br />
&nbsp;
		
		<input type="SUBMIT" value="Aceptar" name="ok" class="botones">
		</form>
</body>
</html>
