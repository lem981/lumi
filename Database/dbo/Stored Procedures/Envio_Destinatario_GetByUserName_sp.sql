


CREATE PROC [dbo].[Envio_Destinatario_GetByUserName_sp] 
    @adNickName VARCHAR(200)
AS 
	SELECT TOP 1 [TipoDocumento]
      ,[Documento]
      ,[IdEnvio]
      ,[E-mail]
      ,[Apellido]
      ,[Nombre]
      ,[SegundoNombre]
      ,[Activo]
      ,[EsOrigenCRM]
      ,[Enviado]
      ,[ADNickName]
      ,[IdSiebel]
      ,[IdDestinatario]
	  ,[Password]
	  ,[Excluido]
	  ,[Equipo]
	FROM   [dbo].[Envio_Destinatario] 
	WHERE	[ADNickName] = @adNickName 
			ORDER BY IdEnvio DESC
