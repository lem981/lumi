CREATE TABLE [dbo].[Envio_Material] (
    [IdMaterial]            INT           IDENTITY (1, 1) NOT NULL,
    [IdActividad]           INT           NOT NULL,
    [IdBloque]              INT           NOT NULL,
    [IdEnvio]               INT           NOT NULL,
    [NombreAdjunto]         VARCHAR (200) NULL,
    [ReferenciaAlDocumento] VARCHAR (500) NULL,
    [Enviado]               BIT           NULL,
    [EnCarpeta]             BIT           NULL,
    [IdSiplac]              INT           NOT NULL,
    [AdjuntoOriginal]       VARCHAR (200) NULL,
    [LinkSingleClick]       VARCHAR (500) NULL,
    [Comentario]            VARCHAR (200) NULL,
    [Peso]                  BIGINT        NULL,
    CONSTRAINT [Envio_Material_PK] PRIMARY KEY CLUSTERED ([IdMaterial] ASC, [IdEnvio] ASC, [IdBloque] ASC, [IdActividad] ASC),
    CONSTRAINT [Envio_Actividad_Envio_Material_FK1] FOREIGN KEY ([IdActividad], [IdBloque], [IdEnvio]) REFERENCES [dbo].[Envio_Actividad] ([IdActividad], [IdBloque], [IdEnvio])
);

