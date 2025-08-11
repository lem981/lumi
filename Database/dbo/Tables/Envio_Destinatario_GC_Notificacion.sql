CREATE TABLE [dbo].[Envio_Destinatario_GC_Notificacion] (
    [Id]            INT           IDENTITY (1, 1) NOT NULL,
    [TipoDocumento] VARCHAR (10)  NOT NULL,
    [Documento]     VARCHAR (20)  NOT NULL,
    [IdEnvio]       INT           NOT NULL,
    [Enviado]       BIT           NULL,
    [email]         VARCHAR (200) NOT NULL,
    [FechaAlta]     DATETIME      NOT NULL,
    [FechaEnvio]    DATETIME      NULL,
    [BodyMail]      VARCHAR (MAX) NULL,
    CONSTRAINT [Envio_Destinatario_GC_Notificacion_PK] PRIMARY KEY CLUSTERED ([Id] ASC)
);


GO
CREATE TRIGGER TRG_Insert_Envio_Destinatario_GC_Notificacion
ON dbo.Envio_Destinatario_GC_Notificacion
AFTER INSERT AS
BEGIN

--DROP TRIGGER TRG_Insert_Envio_Destinatario_GC_Notificacion

DECLARE @idEnvio INT
DECLARE @fechaNotificacion DATE

SET @idEnvio = 1062
SET @fechaNotificacion = '2016-07-07'

IF EXISTS(SELECT * FROM dbo.Envio_Destinatario_GC_Notificacion WHERE IdEnvio = @idEnvio AND CONVERT(DATE, FechaAlta) = @fechaNotificacion)
BEGIN
	DELETE FROM dbo.Envio_Destinatario_GC_Notificacion WHERE IdEnvio = @idEnvio
END

END