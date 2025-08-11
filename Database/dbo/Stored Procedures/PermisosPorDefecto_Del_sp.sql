
CREATE PROC [dbo].[PermisosPorDefecto_Del_sp] 
    @IdEnvio int,
    @ID int
AS 
	DELETE
	FROM   [dbo].[PermisosPorDefecto]
	WHERE  [IdEnvio] = @IdEnvio
	       AND [ID] = @ID
