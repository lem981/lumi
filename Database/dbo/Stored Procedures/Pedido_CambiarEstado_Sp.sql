CREATE PROCEDURE dbo.Pedido_CambiarEstado_Sp
	@idPedidoIAEP int,
	@idEstadoPedido int
AS
BEGIN TRANSACTION
	UPDATE PedidoIAEPublishing set id_estadoPedido = @idEstadoPedido 
	WHERE id = @idPedidoIAEP

	INSERT INTO PedidoIAEPublishingHistoricoEstado
	(id_PedidoIAEPublishing, id_EstadoPedido, Usuario, Fecha)
	VALUES
	(@idPedidoIAEP,@idEstadoPedido,'',getdate())

IF(@@ERROR > 0)
	ROLLBACK TRANSACTION	
COMMIT TRANSACTION
