
CREATE PROC [dbo].[Envio_PermisosPorDefectoPrograma_Get_sp] 
    @IdPrograma INT
AS 
	SELECT [IdPrograma], [Aperturas], [AperturasSinLimite], [Impresiones], [ImpresionesSinLimite], [FechaCaducidad], [CopiaLocal], [MarcaDeAgua] 
	FROM   [dbo].[Envio_PermisosPorDefecto_Programa] 
	WHERE  ([IdPrograma] = @IdPrograma OR @IdPrograma IS NULL) 

GO


