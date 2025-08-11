CREATE TABLE [dbo].[Envio_Destinatario_Notificacion] (
    [Id]            INT           IDENTITY (1, 1) NOT NULL,
    [TipoDocumento] VARCHAR (10)  NOT NULL,
    [Documento]     VARCHAR (20)  NOT NULL,
    [IdEnvio]       INT           NOT NULL,
    [Enviado]       BIT           NULL,
    [email]         VARCHAR (200) NOT NULL,
    [FechaAlta]     DATETIME      NOT NULL,
    [FechaEnvio]    DATETIME      NULL,
    CONSTRAINT [Envio_Destinatario_Notificacion_PK] PRIMARY KEY CLUSTERED ([Id] ASC)
);


GO
CREATE TRIGGER [dbo].[TRG_Insert_Envio_Destinatario_Notificacion]
ON [dbo].[Envio_Destinatario_Notificacion]
AFTER INSERT AS
BEGIN

--DROP TRIGGER TRG_Insert_Envio_Destinatario_Notificacion

DECLARE @idEnvio INT
DECLARE @fechaNotificacion DATE

--SET @idEnvio = 1255
--SET @fechaNotificacion = '2016-12-01'

IF EXISTS(SELECT * FROM dbo.Envio_Destinatario_Notificacion WHERE IdEnvio IN (1182,1221,1248) AND Enviado = 0 AND FechaEnvio IS NULL)
BEGIN
	DELETE FROM dbo.Envio_Destinatario_Notificacion WHERE IdEnvio IN (1182,1221,1248) AND Enviado = 0 AND FechaEnvio IS NULL
END

END
