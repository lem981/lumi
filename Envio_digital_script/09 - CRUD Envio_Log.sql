CREATE PROC [dbo].[Envio_Log_Get_sp] 
    @NombreUsuario VARCHAR(50),
    @IdEnvio INT
AS 
	SELECT [NombreUsuario], [IdEnvio], [FechaAprobacion] 
	FROM   [dbo].[Envio_Log] 
	WHERE  ([NombreUsuario] = @NombreUsuario OR @NombreUsuario IS NULL) 
	       AND ([IdEnvio] = @IdEnvio OR @IdEnvio IS NULL) 
GO

CREATE PROC [dbo].[Envio_Log_Ins_sp] 
    @NombreUsuario varchar(50),
    @IdEnvio int,
    @FechaAprobacion datetime
AS 
	INSERT INTO [dbo].[Envio_Log] ([NombreUsuario], [IdEnvio], [FechaAprobacion])
	SELECT @NombreUsuario, @IdEnvio, @FechaAprobacion
GO

CREATE PROC [dbo].[Envio_Log_Del_sp] 
    @NombreUsuario varchar(50),
    @IdEnvio int
AS 
	DELETE
	FROM   [dbo].[Envio_Log]
	WHERE  [NombreUsuario] = @NombreUsuario
	       AND [IdEnvio] = @IdEnvio
GO

----------------------------------------------------------------------------------------
----------------------------------------------------------------------------------------

