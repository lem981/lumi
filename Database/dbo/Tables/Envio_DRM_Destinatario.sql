CREATE TABLE [dbo].[Envio_DRM_Destinatario] (
    [IdEnvio]             INT           NOT NULL,
    [IdUsuario]           INT           NOT NULL,
    [Activo]              BIT           NOT NULL,
    [Enviado]             BIT           NULL,
    [IdDestinatario]      INT           IDENTITY (1, 1) NOT NULL,
    [IdUsuarioPublishing] INT           NULL,
    [ParaUso]             VARCHAR (200) NULL,
    [Institucion]         VARCHAR (200) NULL,
    CONSTRAINT [PK_EnvioDRM_Destinatario] PRIMARY KEY CLUSTERED ([IdDestinatario] ASC),
    CONSTRAINT [Envios_DRM_Destinatarios] FOREIGN KEY ([IdEnvio]) REFERENCES [dbo].[Envio_DRM] ([IdEnvio]) ON DELETE CASCADE ON UPDATE CASCADE
);

