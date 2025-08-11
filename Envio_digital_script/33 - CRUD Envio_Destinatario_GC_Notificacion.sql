CREATE TABLE [dbo].[Envio_Destinatario_GC_Notificacion](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[TipoDocumento] VARCHAR(10)  NOT NULL, 
	[Documento] VARCHAR(20)  NOT NULL,
	[IdEnvio] int NOT NULL,
	[Enviado] [bit] NULL,
	[email] [varchar](200) NOT NULL,
	[FechaAlta] [datetime] NOT NULL,
	[FechaEnvio] [datetime] NULL
)
GO


ALTER TABLE [dbo].[Envio_Destinatario_GC_Notificacion] ADD CONSTRAINT [Envio_Destinatario_GC_Notificacion_PK] PRIMARY KEY CLUSTERED (
[Id]
)
GO


CREATE  PROC [dbo].[Envio_Destinatario_GC_Notificacion_Get_sp] 
    @Id INT
AS 
	SELECT dn.Id, dn.TipoDocumento,dn.Documento, dn.IdEnvio, Enviado, dn.email, dn.FechaAlta, dn.FechaEnvio , e.Programa 
	FROM   [dbo].[Envio_Destinatario_GC_Notificacion] dn left join Envio e on dn.IdEnvio = e.IdEnvio
	WHERE  ([Id] = @Id OR @Id IS NULL)
	AND Enviado = 0 
GO


CREATE PROC [dbo].[Envio_Destinatario_GC_Notificacion_Ins_sp] 
	@TipoDocumento VARCHAR(10),
    @Documento VARCHAR(20),
    @IdEnvio int,
    @Enviado bit,
    @email varchar(200),
    @FechaAlta datetime,
    @FechaEnvio datetime
AS 
	INSERT INTO [dbo].[Envio_Destinatario_GC_Notificacion] ([TipoDocumento],[Documento], [IdEnvio], [Enviado], [email], [FechaAlta], [FechaEnvio])
	SELECT @TipoDocumento, @Documento, @IdEnvio, @Enviado, @email, @FechaAlta, @FechaEnvio
GO


CREATE PROC [dbo].[Envio_Destinatario_GC_Notificacion_Upd_sp] 
    @Id int,
    @FechaEnvio datetime
AS 

BEGIN
	UPDATE [dbo].[Envio_Destinatario_GC_Notificacion]
	SET    [FechaEnvio] = @FechaEnvio, [Enviado] = 1
	WHERE  [Id] = @Id

END 
GO

CREATE PROC [dbo].[Envio_Destinatario_GC_Notificacion_Del_sp] 
    @Id int
AS 
	DELETE
	FROM   [dbo].[Envio_Destinatario_GC_Notificacion]
	WHERE  [Id] = @Id
GO
