CREATE TABLE [dbo].[Encriptaciones] (
    [Id]          INT      IDENTITY (1, 1) NOT NULL,
    [IdMaterial]  INT      NOT NULL,
    [FechaAlta]   DATETIME NOT NULL,
    [FechaOPN]    DATETIME NULL,
    [FechaPDF]    DATETIME NULL,
    [OpnGenerado] INT      NOT NULL,
    [PdfGenerado] INT      NOT NULL,
    CONSTRAINT [PK_Encriptaciones] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_Encriptaciones_Materiales] FOREIGN KEY ([IdMaterial]) REFERENCES [dbo].[MaterialAcademico] ([Id])
);

