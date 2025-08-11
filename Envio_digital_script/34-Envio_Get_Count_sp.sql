EXEC BorrarProcedure 'Envio_Get_Count_sp'
GO
CREATE PROC [dbo].[Envio_Get_Count_sp] 
    @IdPrograma int,
	@IdModulo int,
	@IdMateria int
    
AS 
	SELECT Count([IdEnvio]) AS 'EnvioCantidad'
	FROM   [dbo].[Envio] 
	WHERE  ([IdPrograma] = @IdPrograma OR @IdPrograma IS NULL) AND
		   ([IdModulo] = @IdModulo OR @IdModulo IS NULL) AND
		   ([IdMateria] = @IdMateria OR @IdMateria IS NULL)

GO


