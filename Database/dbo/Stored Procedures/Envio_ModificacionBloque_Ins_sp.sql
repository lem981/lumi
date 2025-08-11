
CREATE PROC [dbo].[Envio_ModificacionBloque_Ins_sp] 
    @TipoCambio int,
    @IdBloque int,
    @IdSiplac int,
    @IdEnvio int
AS 
	INSERT INTO [dbo].[Envio_ModificacionBloque] ([TipoCambio], [IdBloque], [IdSiplac], [IdEnvio],[Fecha] )
	SELECT @TipoCambio, @IdBloque, @IdSiplac, @IdEnvio, GETDATE()
	
	SELECT SCOPE_IDENTITY()  
	
