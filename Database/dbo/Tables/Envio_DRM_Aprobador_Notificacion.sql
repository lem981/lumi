CREATE TABLE [dbo].[Envio_DRM_Aprobador_Notificacion] (
    [Id]          INT           IDENTITY (1, 1) NOT NULL,
    [IdAprobador] INT           NOT NULL,
    [IdEnvio]     INT           NOT NULL,
    [Enviado]     BIT           NULL,
    [email]       VARCHAR (200) NOT NULL,
    [FechaAlta]   DATETIME      NOT NULL,
    [FechaEnvio]  DATETIME      NULL,
    CONSTRAINT [Envio_DRM_Aprobador_Notificacion_PK] PRIMARY KEY CLUSTERED ([Id] ASC)
);

