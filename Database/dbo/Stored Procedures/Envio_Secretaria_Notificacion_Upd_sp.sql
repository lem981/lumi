
CREATE PROC [dbo].[Envio_Secretaria_Notificacion_Upd_sp] 
    @Id int,
    @FechaEnvio datetime
AS 

BEGIN
	UPDATE [dbo].[Envio_Secretaria_Notificacion]
	SET    [FechaEnvio] = @FechaEnvio, [Enviado] = 1
	WHERE  [Id] = @Id

END 
