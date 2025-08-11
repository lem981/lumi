<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="SimulaRespuestaDecidir.aspx.cs" Inherits="lumini.Decidir.SimulaRespuestaDecidir" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <div style="width:100%;" align="Center">
    <p style="font: oblique bold 30px cursive;color:blue">SIMULAR POST DECIDIR</p>
    <form id="form4" action="http://10.80.200.42:1429/Iae_decidir.aspx" method="POST" >
    <table border="0" cellspacing="0" width="300px">
	<tr>
		<td colspan="2" >Parametros</td>
	</tr>
	<tr><td colspan="2" ><hr/></td></tr>
	<tr>
		<td>Moneda</td>
		<td><input type="text" name="Moneda" value="PESOS" size="8" maxlength="8"></td>
	</tr>
	<tr><td colspan="2" ><hr/></td></tr>
	<tr>
		<td>Validacion Domicilio</td>
		<td><input type="text" name="ValidacionDomicilio" value="VTE01111" size="10" maxlength="10" ></td>
	</tr>
	<tr><td colspan="2" ><hr/></td></tr>
	<tr>
		<td>Fecha Hora</td>
		<td><input type="text" name="fechahora" value="6/23/2011 4:39:31 PM" size="12"></td>
	</tr>
	<tr><td colspan="2" ><hr/></td></tr>
	<tr>
		<td>Cod. Autorización</td>
		<td><input type="text" name="CodAutorizacion" value="111111" size="12" maxlength="12"></td>
	</tr>
	<tr><td colspan="2" ><hr/></td></tr>
	<tr>
		<td>Cuotas</td>
		<td><input type="text" name="Cuotas" value="1" size="12"></td>
	</tr>
	<tr><td colspan="2" ><hr/></td></tr>
	<tr>
		<td>Validar Fecha Nac</td>
		<td><input type="text" name="ValidaFechaNac" value="NO" size="12" maxlength="12"></td>
	</tr>
	<tr><td colspan="2" ><hr/></td></tr>
	<tr>
		<td>Validar Nro Doc</td>
		<td><input type="text" name="ValidaNroDoc" value="NO" size="12" maxlength="12"></td>
	</tr>
	<tr><td colspan="2" ><hr/></td></tr>
	<tr>
		<td>Titular</td>
		<td><input type="text" name="Titular" value="Particular" size="12" maxlength="12"></td>
	</tr>
	<tr><td colspan="2" ><hr/></td></tr>
	<tr>
		<td>Monto</td>
		<td><input type="text" name="Monto" value="277" size="12" maxlength="12"></td>
	</tr>
	<tr><td colspan="2" ><hr/></td></tr>
	<tr>
		<td>Email Comprador</td>
		<td><input type="text" name="EmailComprador" value="particular@hotmail.com" size="12" maxlength="12"></td>
	</tr>
	<tr><td colspan="2" ><hr/></td></tr>
	<tr>
		<td>Validar Nro Puerta</td>
		<td><input type="text" name="ValidaNroPuerta" value="NO" size="12" maxlength="12"></td>
	</tr>
	<tr><td colspan="2" ><hr/></td></tr>
	<tr>
		<td>Validar Tipo Doc</td>
		<td><input type="text" name="ValidaTipoDoc" value="SI" size="12" maxlength="12"></td>
	</tr>
	<tr><td colspan="2" ><hr/></td></tr>
	<tr>
		<td>Nro Operación (id del pedido)</td>
		<td><input type="text" name="noperacion" value="24" size="12" maxlength="12"></td>
	</tr>
   
    <tr>
		<td>Instituto/Empresa</td>
		<td><input type="text" name="Instituto" value="prueba inst" maxlength=100></td>
	</tr>       
    <tr><td colspan="2" ><hr/></td></tr>

     <tr>
		<td> Para Uso</td>
		<td><input type="text" name="ParaUso" value="1" ></td>
	</tr>       
    <tr><td colspan="2" ><hr/></td></tr>

	<tr><td colspan="2" ><hr/></td></tr>
	<tr>
		<td>Resultado</td>
		<td><input type="text" name="Resultado" value="APROBADA" size="12" maxlength="12"></td>
	</tr>
	<tr><td colspan="2" ><hr/></td></tr>
	<tr>
		<td>Tarjeta</td>
		<td><input type="text" name="Tarjeta" value="VISA" size="12" maxlength="12"></td>
	</tr>
	<tr><td colspan="2" ><hr/></td></tr>
    </table>
    <br />
    <input type="SUBMIT" value="Enviar" name="ok" class="botones">
	</form>
	</div>
</body>
</html>
