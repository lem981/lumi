
CREATE PROCEDURE [dbo].[Envio_Destinatario_Notificacion_Get_sp]
@Id INT,
@TipoDocumento VARCHAR(10),
@Documento VARCHAR(20),
@IdEnvio INT
AS

SELECT TOP 1 [Id]
      ,[TipoDocumento]
      ,[Documento]
      ,[IdEnvio]
      ,[Enviado]
      ,[email] AS Email
      ,[FechaAlta]
      ,[FechaEnvio]
  FROM [Envio_Destinatario_Notificacion]
		WHERE		([Id] = @Id OR @Id IS NULL)
				AND	([TipoDocumento] = @TipoDocumento OR @TipoDocumento IS NULL)
				AND	([Documento] = @Documento OR @Documento IS NULL)
				AND	([IdEnvio] = @IdEnvio OR @IdEnvio IS NULL)
				AND Enviado = 0
		ORDER BY Id ASC
			
				


