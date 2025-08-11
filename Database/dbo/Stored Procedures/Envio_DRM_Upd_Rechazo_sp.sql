
CREATE  PROC [dbo].[Envio_DRM_Upd_Rechazo_sp] 
    @IdEnvio int,
	@MotivoUltimoRechazo varchar(8000)
AS 
-- IdEstado 3: "rechazado"
	UPDATE [dbo].[Envio_DRM]
	SET     [IdEstado] = 3, [MotivoUltimoRechazo] = @MotivoUltimoRechazo
	WHERE  [IdEnvio] = @IdEnvio
	
