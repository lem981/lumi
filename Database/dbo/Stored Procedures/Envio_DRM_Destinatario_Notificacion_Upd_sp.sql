CREATE PROCEDURE [dbo].[Envio_DRM_Destinatario_Notificacion_Upd_sp]
	@Id INT,
    @Enviado bit,
    @email varchar(200),
    @FechaAlta datetime,
    @FechaEnvio datetime
AS 

UPDATE [Envio_DRM_Destinatario_Notificacion]
   SET [Enviado] = @Enviado
      ,[email] = @email
      ,[FechaAlta] = CASE WHEN @FechaAlta IS NULL THEN FechaAlta ELSE @FechaAlta end
      ,[FechaEnvio] = @FechaEnvio
 WHERE Id = @Id
