
CREATE PROC [dbo].[PermisosPorDefecto_Get_sp] 
    @IdEnvio INT,
    @ID INT
AS 
	SELECT [IdEnvio], [ID], [Apertutas], [AperturasSinLimite], [Impresiones], [ImpresionesSinLimite], [FechaCaducidad], [CopiaLocal], [MarcaDeAgua] 
	FROM   [dbo].[PermisosPorDefecto] 
	WHERE  ([IdEnvio] = @IdEnvio OR @IdEnvio IS NULL) 
	       AND ([ID] = @ID OR @ID IS NULL) 
