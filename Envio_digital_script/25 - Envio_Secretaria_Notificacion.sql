CREATE PROC [dbo].[Envio_Secretaria_Notificacion_Get_sp] 
    @Id INT
AS 
	SELECT [Id],[NombreAD], [IdEnvio], [Comentario], [Enviado], [email], [FechaAlta], [FechaEnvio] 
	FROM   [dbo].[Envio_Secretaria_Notificacion] 
	WHERE  ([Id] = @Id OR @Id IS NULL)
	AND Enviado = 0 
GO

CREATE PROC [dbo].[Envio_Secretaria_Notificacion_Ins_sp] 
	@NombreAD VARCHAR(100),
    @IdEnvio int,
	@Comentario varchar(500),
    @Enviado bit,
    @email varchar(200),
    @FechaAlta datetime,
    @FechaEnvio datetime
AS 
	INSERT INTO [dbo].[Envio_Secretaria_Notificacion] ([NombreAD], [IdEnvio],[Comentario], [Enviado], [email], [FechaAlta], [FechaEnvio])
	SELECT @NombreAD, @IdEnvio,@Comentario, @Enviado, @email, @FechaAlta, @FechaEnvio
GO

CREATE PROC [dbo].[Envio_Secretaria_Notificacion_Upd_sp] 
    @Id int,
    @FechaEnvio datetime
AS 

BEGIN
	UPDATE [dbo].[Envio_Secretaria_Notificacion]
	SET    [FechaEnvio] = @FechaEnvio, [Enviado] = 1
	WHERE  [Id] = @Id

END 
GO

CREATE PROC [dbo].[Envio_Secretaria_Notificacion_Del_sp] 
    @Id int
AS 
	DELETE
	FROM   [dbo].[Envio_Secretaria_Notificacion]
	WHERE  [Id] = @Id
GO
