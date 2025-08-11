CREATE TABLE [dbo].[Envio_DRM_Material] (
    [IdMaterial]            INT             IDENTITY (1, 1) NOT NULL,
    [IdEnvio]               INT             NOT NULL,
    [NombreAdjunto]         VARCHAR (200)   NULL,
    [ReferenciaAlDocumento] VARCHAR (500)   NULL,
    [Enviado]               BIT             NULL,
    [EnCarpeta]             BIT             NULL,
    [IdSiplac]              INT             NOT NULL,
    [AdjuntoOriginal]       VARCHAR (200)   NULL,
    [LinkSingleClick]       VARCHAR (500)   NULL,
    [Comentario]            VARCHAR (200)   NULL,
    [Peso]                  BIGINT          NULL,
    [Documento]             VARBINARY (MAX) NULL,
    [IdPedidoDetalle]       INT             NULL,
    [Copias]                INT             NULL,
    CONSTRAINT [Envio_drm_Material_PK] PRIMARY KEY CLUSTERED ([IdMaterial] ASC, [IdEnvio] ASC),
    CONSTRAINT [Envio_DRM_Envio_Material_FK1] FOREIGN KEY ([IdEnvio]) REFERENCES [dbo].[Envio_DRM] ([IdEnvio])
);

