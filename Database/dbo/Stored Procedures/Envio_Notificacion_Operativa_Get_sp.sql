CREATE PROCEDURE [dbo].[Envio_Notificacion_Operativa_Get_sp]
@Id INT,
@IdDestinatario INT
AS
BEGIN

SELECT [Id]
      ,[IdEnvio]
      ,[IdDestinatario]
      ,[FechaAlta]
      ,[FechaUltimaNotificacion]
	  ,[BodyMail]
	  ,[ExisteAD]
	  ,[PasswordValida]
	  ,[MailValido]
	  ,[DestinatariosValidos]
	  ,[Activa]
  FROM [Envio_Notificacion_Operativa] 
	WHERE		([Id] = @Id OR @Id IS NULL) 
			AND ([IdDestinatario] = @IdDestinatario OR @IdDestinatario IS NULL) 

END
