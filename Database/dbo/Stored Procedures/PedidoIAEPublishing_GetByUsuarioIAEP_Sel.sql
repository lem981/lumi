CREATE PROCEDURE dbo.PedidoIAEPublishing_GetByUsuarioIAEP_Sel	
	@idUsuarioIAEP int
AS
SELECT * FROM PedidoIAEPublishing
WHERE Id_UsuarioIAEP = @idUsuarioIAEP
