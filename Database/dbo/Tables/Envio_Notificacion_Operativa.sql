CREATE TABLE [dbo].[Envio_Notificacion_Operativa] (
    [Id]                      INT           IDENTITY (1, 1) NOT NULL,
    [IdEnvio]                 INT           NOT NULL,
    [IdDestinatario]          INT           NOT NULL,
    [FechaAlta]               DATETIME      NOT NULL,
    [FechaUltimaNotificacion] DATETIME      NULL,
    [BodyMail]                VARCHAR (MAX) NULL,
    [ExisteAD]                BIT           NOT NULL,
    [PasswordValida]          BIT           NOT NULL,
    [MailValido]              BIT           NOT NULL,
    [DestinatariosValidos]    BIT           NOT NULL,
    [Activa]                  BIT           NOT NULL,
    CONSTRAINT [PK_Envio_Notificacion_Operativa_1] PRIMARY KEY CLUSTERED ([Id] ASC)
);

