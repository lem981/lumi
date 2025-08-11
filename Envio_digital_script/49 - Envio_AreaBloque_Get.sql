CREATE PROCEDURE [dbo].[Envio_AreaBloque_Get_sp]

	@IdBloque int
AS
BEGIN
	select Area from envio_bloque
	where Envio_Bloque.IdBloque = @IdBloque 
END

GO


