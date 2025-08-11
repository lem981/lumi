


CREATE PROC [dbo].[Envio_Destinatario_Enviado_Get_sp] 
    @adNickName VARCHAR(200)
AS 
	SELECT [TipoDocumento]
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
			AND Enviado = 1
