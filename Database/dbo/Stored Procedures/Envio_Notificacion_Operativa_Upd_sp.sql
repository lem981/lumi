CREATE PROCEDURE [dbo].[Envio_Notificacion_Operativa_Upd_sp]
@Id INT,
@IdEnvio INT,
@IdDestinatario INT,
@FechaAlta DATETIME,
@FechaUltimaNotificacion DATETIME,
@BodyMail varchar(max),
@ExisteAD BIT,
@PasswordValida BIT,
@MailValido BIT,
@DestinatariosValidos BIT,
@Activa BIT
AS
BEGIN

UPDATE [Envio_Notificacion_Operativa]
   SET [IdEnvio] = @IdEnvio
      ,[IdDestinatario] = @IdDestinatario
      ,[FechaAlta] = @FechaAlta
      ,[FechaUltimaNotificacion] = @FechaUltimaNotificacion
	  ,[BodyMail] = @BodyMail
	  ,[ExisteAD] = @ExisteAD
	  ,[PasswordValida] = @PasswordValida
	  ,[MailValido] = @MailValido
	  ,[DestinatariosValidos] = @DestinatariosValidos
	  ,[Activa] = @Activa
 WHERE [Id] = @Id

END


