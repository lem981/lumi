CREATE PROCEDURE [dbo].[Envio_Notificacion_Operativa_Ins_sp]
@IdEnvio INT,
@IdDestinatario INT,
@FechaAlta DATETIME,
@FechaUltimaNotificacion DATETIME,
@BodyMail varchar(max),
@ExisteAD BIT,
@PasswordValida BIT,
@MailValido BIT,
@DestinatariosValidos BIT
AS

INSERT INTO [Envio_Notificacion_Operativa]
           ([IdEnvio]
           ,[IdDestinatario]
           ,[FechaAlta]
           ,[FechaUltimaNotificacion]
		   ,[BodyMail]
		   ,[ExisteAD]
		   ,[PasswordValida]
		   ,[MailValido]
		   ,[DestinatariosValidos]
		   ,[Activa])
     SELECT @IdEnvio, @IdDestinatario, @FechaAlta, @FechaUltimaNotificacion, @BodyMail, @ExisteAD, @PasswordValida, @MailValido, @DestinatariosValidos, 1

		SELECT SCOPE_IDENTITY()




