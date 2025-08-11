CREATE  PROC [dbo].[Envio_Upd_Rechazo_sp] 
    @IdEnvio int,
	@MotivoUltimoRechazo varchar(8000)
AS 
-- IdEstado 3: "rechazado"
	UPDATE [dbo].[Envio]
	SET     [IdEstado] = 3, [MotivoUltimoRechazo] = @MotivoUltimoRechazo
	WHERE  [IdEnvio] = @IdEnvio
