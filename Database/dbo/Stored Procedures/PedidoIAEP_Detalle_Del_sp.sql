
CREATE PROCEDURE [dbo].[PedidoIAEP_Detalle_Del_sp]  
  @iId int 
AS
DECLARE @iId_PedidoIAEPublishing INT
SET @iId_PedidoIAEPublishing = (SELECT id_PedidoIAEPublishing FROM PedidoIAEP_Detalle WHERE ID = @iId)

DELETE PedidoIAEP_Detalle
WHERE Id = @iId

IF EXISTS ( SELECT * FROM PedidoIAEP_Detalle where id_PedidoIAEPublishing = @iId_PedidoIAEPublishing)
BEGIN
UPDATE PedidoIAEPublishing set MontoTotalUSD = MT.pDolar, MontoTotalPesos = MT.pPesos
FROM
(
	SELECT id_PedidoIAEPublishing idp, SUM(PrecioUnitarioUSD * CantidadImpresiones) pDolar, SUM(PrecioUnitarioPesos * CantidadImpresiones ) pPesos 
	FROM PedidoIAEP_detalle 
	WHERE id_PedidoIAEPublishing = @iId_PedidoIAEPublishing
	GROUP BY id_PedidoIAEPublishing
) as MT
WHERE id = MT.idp
END
ELSE
BEGIN
	UPDATE PedidoIAEPublishing set MontoTotalUSD = 0, MontoTotalPesos = 0 WHERE ID = @iId_PedidoIAEPublishing	
END
