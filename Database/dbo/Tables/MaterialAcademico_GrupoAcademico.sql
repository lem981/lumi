CREATE TABLE [dbo].[MaterialAcademico_GrupoAcademico] (
    [Id_MaterialAcademico] INT NOT NULL,
    [Id_GrupoAcademico]    INT NOT NULL,
    CONSTRAINT [PK_MaterialAcademico_GrupoAcademico] PRIMARY KEY CLUSTERED ([Id_MaterialAcademico] ASC, [Id_GrupoAcademico] ASC),
    CONSTRAINT [FK_MaterialAcademico_GrupoAcademico_GrupoAcademico] FOREIGN KEY ([Id_GrupoAcademico]) REFERENCES [dbo].[GrupoAcademico] ([Id]),
    CONSTRAINT [FK_MaterialAcademico_GrupoAcademico_MaterialAcademico] FOREIGN KEY ([Id_MaterialAcademico]) REFERENCES [dbo].[MaterialAcademico] ([Id])
);

