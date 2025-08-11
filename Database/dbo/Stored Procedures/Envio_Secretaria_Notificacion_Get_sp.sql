CREATE PROC [dbo].[Envio_Secretaria_Notificacion_Get_sp] 
    @Id INT
AS 
	SELECT [Id],[NombreAD], [IdEnvio], [Comentario], [Enviado], [email], [FechaAlta], [FechaEnvio] 
	FROM   [dbo].[Envio_Secretaria_Notificacion] 
	WHERE  ([Id] = @Id OR @Id IS NULL)
	AND Enviado = 0 
