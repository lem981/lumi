CREATE PROCEDURE [dbo].[Envio_DRM_Destinatario_Notificacion_Get_sp]
@Id INT,
@IdDestinatario INT
AS

SELECT [Id]
      ,[IdDestinatario]
      ,[Enviado]
      ,[email] AS Email
      ,[FechaAlta]
      ,[FechaEnvio]
  FROM [Envio_DRM_Destinatario_Notificacion]
		WHERE		([Id] = @Id OR @Id IS NULL)
				AND	([IdDestinatario] = @IdDestinatario OR @IdDestinatario IS NULL)
				AND Enviado = 0
		ORDER BY Id ASC
		
		
