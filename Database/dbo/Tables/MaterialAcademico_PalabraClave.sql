CREATE TABLE [dbo].[MaterialAcademico_PalabraClave] (
    [Id_MaterialAcademico] INT NOT NULL,
    [Id_PalabraClave]      INT NOT NULL,
    CONSTRAINT [PK_MaterialAcademico_PalabraClave] PRIMARY KEY CLUSTERED ([Id_MaterialAcademico] ASC, [Id_PalabraClave] ASC),
    CONSTRAINT [FK_MaterialAcademico_PalabraClave_MaterialAcademico] FOREIGN KEY ([Id_MaterialAcademico]) REFERENCES [dbo].[MaterialAcademico] ([Id]),
    CONSTRAINT [FK_MaterialAcademico_PalabraClave_PalabraClave] FOREIGN KEY ([Id_PalabraClave]) REFERENCES [dbo].[PalabraClave] ([Id])
);

