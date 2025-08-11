CREATE PROCEDURE dbo.GetPedidoSharePointNew_Get_sp
	@idUsuarioIAEP int,
	@idEstadoPendiente int
AS
IF EXISTS( SELECT * FROM pedidoIAEPublishing WHERE id_UsuarioIAEP = @idUsuarioIAEP AND id_EstadoPedido = @idEstadoPendiente )
BEGIN
	SELECT * FROM pedidoIAEPublishing WHERE id_UsuarioIAEP = @idUsuarioIAEP AND id_EstadoPedido = @idEstadoPendiente
END
ELSE
BEGIN
	INSERT INTO PedidoIAEPublishing
	(id_UsuarioIAEP, Fecha, id_EstadoPedido, id_TipoPago,MontoTotalUSD, MontoTotalPesos, Facturado )
	VALUES
	(@idUsuarioIAEP, getDate(), @idEstadoPendiente, 1, 0,0,0)
	
	SELECT * FROM PedidoIAEPublishing WHERE ID = @@IDENTITY
END
