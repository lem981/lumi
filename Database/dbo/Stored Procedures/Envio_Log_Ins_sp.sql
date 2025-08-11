
CREATE PROC [dbo].[Envio_Log_Ins_sp] 
    @NombreUsuario varchar(50),
    @IdEnvio int,
    @FechaAprobacion datetime
AS 
	INSERT INTO [dbo].[Envio_Log] ([NombreUsuario], [IdEnvio], [FechaAprobacion])
	SELECT @NombreUsuario, @IdEnvio, @FechaAprobacion
