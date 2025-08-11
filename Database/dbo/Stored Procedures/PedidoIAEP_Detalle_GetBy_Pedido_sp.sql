CREATE PROCEDURE dbo.PedidoIAEP_Detalle_GetBy_Pedido_sp
	@idPedidoIAEP INT
AS
SELECT * FROM PEDIDOIAEP_DETALLE
WHERE Id_PedidoIAEPublishing = @idPedidoIAEP
