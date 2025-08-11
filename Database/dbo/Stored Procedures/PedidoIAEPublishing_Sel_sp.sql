CREATE PROCEDURE [dbo].[PedidoIAEPublishing_Sel_sp]
AS
SELECT * FROM PedidoIAEPublishing WHERE Fecha > DATEADD(mm, -3, GETDATE())