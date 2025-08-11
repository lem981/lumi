CREATE PROCEDURE [dbo].[PedidoIAEP_Detalle_Sel_sp]
AS
SELECT pd.* FROM PedidoIAEP_Detalle pd
		INNER JOIN PedidoIAEPublishing p ON p.Id = pd.Id_PedidoIAEPublishing
	WHERE p.Fecha > DATEADD(mm, -3, GETDATE())