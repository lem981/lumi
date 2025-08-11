CREATE TABLE [dbo].[DRM_Manual_Documentos] (
    [id]            INT             IDENTITY (1, 1) NOT NULL,
    [Documento]     VARBINARY (MAX) NOT NULL,
    [FechaCreacion] DATETIME        NOT NULL,
    [Descripcion]   VARCHAR (MAX)   NOT NULL,
    CONSTRAINT [PK__DRM_Manual_Docum__689D8392] PRIMARY KEY CLUSTERED ([id] ASC)
);

