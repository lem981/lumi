
CREATE PROCEDURE dbo.PedidoIAEPublishingHistoricoEstado_Get_sp
	@IdPedidoIAEPublishing int
AS
SELECT * FROM PedidoIAEPublishingHistoricoEstado
WHERE Id_PedidoIAEPublishing = @IdPedidoIAEPublishing

