CREATE PROCEDURE dbo.TipoCambio_Get_ByFecha_sp
	@Fecha datetime
AS
SELECT DBO.GetTipoCambio(@Fecha)
