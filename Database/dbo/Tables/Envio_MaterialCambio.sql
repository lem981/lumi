CREATE TABLE [dbo].[Envio_MaterialCambio] (
    [IdMaterialCambio]   INT           IDENTITY (1, 1) NOT NULL,
    [IdGestionDeCambio]  INT           NOT NULL,
    [IdSiplac]           INT           NOT NULL,
    [IdMaterial]         INT           NOT NULL,
    [IdActividad]        INT           NOT NULL,
    [IdBloque]           INT           NOT NULL,
    [IdEnvio]            INT           NOT NULL,
    [AdjuntoOriginal]    VARCHAR (200) NULL,
    [LinkSingleClick]    VARCHAR (500) NULL,
    [Titulo]             VARCHAR (150) NULL,
    [Agregado]           BIT           NULL,
    [Eliminado]          BIT           NULL,
    [FechaCreacion]      DATETIME      NULL,
    [AtributoModificado] BIT           NULL,
    [EnCarpeta]          BIT           NULL,
    CONSTRAINT [Envio_MaterialCambio_PK] PRIMARY KEY CLUSTERED ([IdMaterialCambio] ASC)
);

