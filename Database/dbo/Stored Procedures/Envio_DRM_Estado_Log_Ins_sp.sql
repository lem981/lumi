-- Create proc estados logs
CREATE PROC [dbo].[Envio_DRM_Estado_Log_Ins_sp] 
    @IdEnvio int,
	@IdEstadoNuevo int,
    @IdEstadoViejo int,
    @Usuario varchar(200),
    @Fecha datetime
AS 
	INSERT INTO [dbo].[Envio_DRM_Estado_Log] ([IdEnvio], [IdEstadoNuevo], [IdEstadoViejo], [Usuario], [Fecha])
	SELECT @IdEnvio, @IdEstadoNuevo, @IdEstadoViejo, @Usuario, @Fecha
