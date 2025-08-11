CREATE TABLE [dbo].[Envio_DRM_Material_Adjunto] (
    [IdMaterial]            INT             IDENTITY (1, 1) NOT NULL,
    [IdEnvio]               INT             NOT NULL,
    [Documento]             VARBINARY (MAX) NOT NULL,
    [NombreAdjunto]         VARCHAR (200)   NULL,
    [ReferenciaAlDocumento] VARCHAR (500)   NULL,
    [Enviado]               BIT             NULL,
    [EnCarpeta]             BIT             NULL,
    [IdSiplac]              INT             NOT NULL,
    [AdjuntoOriginal]       VARCHAR (200)   NULL,
    [LinkSingleClick]       VARCHAR (500)   NULL,
    [Comentario]            VARCHAR (200)   NULL,
    [Peso]                  BIGINT          NULL,
    CONSTRAINT [Envio_DRM_Material_Adjunto_PK] PRIMARY KEY CLUSTERED ([IdMaterial] ASC, [IdEnvio] ASC)
);

