CREATE PROCEDURE dbo.PedidoIAEPublishing_Upd_sp  
  @iId int,  
  @iId_UsuarioIAEP int,  
  @dtFecha datetime,  
  @iId_EstadoPedido int,  
  @iId_TipoPago int,  
  @mMontoTotalUSD money,  
  @mMontoTotalPesos money,  
  @vsCodigoTranzaccion varchar (500),  
  @vsMensajeErrorPago varchar (max),  
  @bFacturado bit,  
  @vsNroFactura varchar (200)
AS
UPDATE PedidoIAEPublishing
SET
	Id_UsuarioIAEP = @iId_UsuarioIAEP,
	Fecha = @dtFecha,
	Id_EstadoPedido = @iId_EstadoPedido,
	Id_TipoPago = @iId_TipoPago,
	MontoTotalUSD = @mMontoTotalUSD,
	MontoTotalPesos = @mMontoTotalPesos,
	CodigoTranzaccion = @vsCodigoTranzaccion,
	MensajeErrorPago = @vsMensajeErrorPago,
	Facturado = @bFacturado,
	NroFactura = @vsNroFactura
WHERE Id = @iId
