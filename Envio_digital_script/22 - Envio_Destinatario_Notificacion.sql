EXEC BorrarProcedure  'Envio_Destinatario_Notificacion_Get_sp'
GO
CREATE PROC [dbo].[Envio_Destinatario_Notificacion_Get_sp] 
    @Id INT
AS 
	SELECT dn.Id, dn.TipoDocumento,dn.Documento, dn.IdEnvio,dn.Enviado, dn.email, dn.FechaAlta, dn.FechaEnvio , e.Programa,e.Modulo,d.Nombre, d.ADNickName
	FROM   [dbo].[Envio_Destinatario_Notificacion] dn left join Envio e on dn.IdEnvio = e.IdEnvio
	inner join [dbo].[Envio_Destinatario] d on dn.Documento= d.Documento AND dn.IdEnvio=d.IdEnvio AND dn.TipoDocumento=d.TipoDocumento 
	WHERE ([Id] = @Id OR @Id IS NULL) 
	AND dn.Enviado = 0 
GO

EXEC BorrarProcedure  'Envio_Destinatario_Notificacion_Ins_sp'
GO
CREATE PROC [dbo].[Envio_Destinatario_Notificacion_Ins_sp] 
	@TipoDocumento VARCHAR(10),
    @Documento VARCHAR(20),
    @IdEnvio int,
    @Enviado bit,
    @email varchar(200),
    @FechaAlta datetime,
    @FechaEnvio datetime
AS 
	INSERT INTO [dbo].[Envio_Destinatario_Notificacion] ([TipoDocumento],[Documento], [IdEnvio], [Enviado], [email], [FechaAlta], [FechaEnvio])
	SELECT @TipoDocumento, @Documento, @IdEnvio, @Enviado, @email, @FechaAlta, @FechaEnvio
GO

EXEC BorrarProcedure  'Envio_Destinatario_Notificacion_Upd_sp'
GO
CREATE PROC [dbo].[Envio_Destinatario_Notificacion_Upd_sp] 
    @Id int,
    @FechaEnvio datetime
AS 

BEGIN
	UPDATE [dbo].[Envio_Destinatario_Notificacion]
	SET    [FechaEnvio] = @FechaEnvio, [Enviado] = 1
	WHERE  [Id] = @Id

END 
GO

EXEC BorrarProcedure  'Envio_Destinatario_Notificacion_Del_sp'
GO
CREATE PROC [dbo].[Envio_Destinatario_Notificacion_Del_sp] 
    @Id int
AS 
	DELETE
	FROM   [dbo].[Envio_Destinatario_Notificacion]
	WHERE  [Id] = @Id
GO

EXEC BorrarProcedure 'Envio_Destinatario_Enviado_upd_sp'
GO

CREATE PROC [dbo].[Envio_Destinatario_Enviado_upd_sp] 
    @TipoDocumento varchar(10),
    @Documento varchar(20),
    @IdEnvio int,
    @Enviado bit
    
AS 
	UPDATE [dbo].[Envio_Destinatario]
	SET Enviado=@Enviado
	WHERE TipoDocumento= @TipoDocumento
	AND Documento= @Documento
	AND IdEnvio= @IdEnvio