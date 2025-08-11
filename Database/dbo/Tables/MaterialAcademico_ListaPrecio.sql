CREATE TABLE [dbo].[MaterialAcademico_ListaPrecio] (
    [Id]                   INT             IDENTITY (1, 1) NOT NULL,
    [Id_MaterialAcademico] INT             NOT NULL,
    [Id_TipoUsuario]       INT             NOT NULL,
    [Porcentaje]           DECIMAL (18, 2) NOT NULL,
    CONSTRAINT [PK__MaterialAcademic__4E1E9780] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_MATERIAL_LP_MATERIALACADEMICO] FOREIGN KEY ([Id_MaterialAcademico]) REFERENCES [dbo].[MaterialAcademico] ([Id]),
    CONSTRAINT [FK_MATERIAL_LP_TipoUsuario] FOREIGN KEY ([Id_TipoUsuario]) REFERENCES [dbo].[TipoUsuario] ([Id]),
    CONSTRAINT [IdMaterial_idTipoUsuario] UNIQUE NONCLUSTERED ([Id_MaterialAcademico] ASC, [Id_TipoUsuario] ASC)
);

