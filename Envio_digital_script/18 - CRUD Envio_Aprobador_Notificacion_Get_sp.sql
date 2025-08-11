
CREATE PROC [dbo].[Envio_Aprobador_Notificacion_Get_sp] 
    @Id INT
AS 
	SELECT [Id], [IdAprobador], [IdEnvio], [Enviado], [email], [FechaAlta], [FechaEnvio] 
	FROM   [dbo].[Envio_Aprobador_Notificacion] 
	WHERE  ([Id] = @Id OR @Id IS NULL) 
	AND Enviado = 0 
GO

CREATE PROC [dbo].[Envio_Aprobador_Notificacion_Ins_sp] 
    @IdAprobador int,
    @IdEnvio int,
    @Enviado bit,
    @email varchar(200),
    @FechaAlta datetime,
    @FechaEnvio datetime
AS 
	INSERT INTO [dbo].[Envio_Aprobador_Notificacion] ([IdAprobador], [IdEnvio], [Enviado], [email], [FechaAlta], [FechaEnvio])
	SELECT @IdAprobador, @IdEnvio, @Enviado, @email, @FechaAlta, @FechaEnvio
GO


CREATE PROC [dbo].[Envio_Aprobador_Notificacion_Upd_sp] 
    @Id int,
    @FechaEnvio datetime
AS 

BEGIN
	UPDATE [dbo].[Envio_Aprobador_Notificacion]
	SET    [FechaEnvio] = @FechaEnvio, [Enviado] = 1
	WHERE  [Id] = @Id

END 
GO

CREATE PROC [dbo].[Envio_Aprobador_Notificacion_Del_sp] 
    @Id int
AS 
	DELETE
	FROM   [dbo].[Envio_Aprobador_Notificacion]
	WHERE  [Id] = @Id
GO
