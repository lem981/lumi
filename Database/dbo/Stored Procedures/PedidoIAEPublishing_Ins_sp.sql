CREATE PROCEDURE dbo.PedidoIAEPublishing_Ins_sp  
  @iId_UsuarioIAEP int,  
  @dtFecha datetime,  
  @iId_EstadoPedido int,  
  @iId_TipoPago int,  
  @mMontoTotalUSD money,  
  @mMontoTotalPesos money, 
  @vsCodigoTranzaccion varchar (500),  
  @vsMensajeErrorPago varchar (max),  
  @bFacturado bit , 
  @vsNroFactura varchar (200)
AS
INSERT INTO PedidoIAEPublishing
(
	Id_UsuarioIAEP,
	Fecha,
	Id_EstadoPedido,
	Id_TipoPago,
	MontoTotalUSD,
	MontoTotalPesos,
	CodigoTranzaccion,
	MensajeErrorPago,
	Facturado,
	NroFactura
)
VALUES
(
	@iId_UsuarioIAEP,
	@dtFecha,
	@iId_EstadoPedido,
	@iId_TipoPago,
	@mMontoTotalUSD,
	@mMontoTotalPesos,
	@vsCodigoTranzaccion,
	@vsMensajeErrorPago,
	@bFacturado,
	@vsNroFactura
)
SELECT @@IDENTITY
