CREATE TABLE [dbo].[MaterialAcademico_AreaAcademica] (
    [Id_MaterialAcademico] INT NOT NULL,
    [Id_AreaAcademica]     INT NOT NULL,
    CONSTRAINT [PK_MaterialAcademico_AreaAcademica] PRIMARY KEY CLUSTERED ([Id_MaterialAcademico] ASC, [Id_AreaAcademica] ASC),
    CONSTRAINT [FK_MaterialAcademico_AreaAcademica_AreaAcademica] FOREIGN KEY ([Id_AreaAcademica]) REFERENCES [dbo].[AreaAcademica] ([Id]),
    CONSTRAINT [FK_MaterialAcademico_AreaAcademica_MaterialAcademico] FOREIGN KEY ([Id_MaterialAcademico]) REFERENCES [dbo].[MaterialAcademico] ([Id])
);

