CREATE TABLE [dbo].[Envio_DRM_Destinatario_Notificacion] (
    [Id]             INT           IDENTITY (1, 1) NOT NULL,
    [IdDestinatario] INT           NOT NULL,
    [Enviado]        BIT           NULL,
    [email]          VARCHAR (200) NOT NULL,
    [FechaAlta]      DATETIME      NOT NULL,
    [FechaEnvio]     DATETIME      NULL,
    CONSTRAINT [Envio_drm_Destinatario_Notificacion_PK] PRIMARY KEY CLUSTERED ([Id] ASC)
);

