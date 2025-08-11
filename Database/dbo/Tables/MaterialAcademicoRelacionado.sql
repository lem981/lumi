CREATE TABLE [dbo].[MaterialAcademicoRelacionado] (
    [Id_MaterialAcademicoPrincipal] INT NOT NULL,
    [Id_MAterialAcademicoRelacion]  INT NOT NULL,
    [Id]                            INT IDENTITY (1, 1) NOT NULL,
    CONSTRAINT [PK__MaterialAcademic__3469B275] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_MaterialAcademicoRelacionado_MaterialAcademico] FOREIGN KEY ([Id_MaterialAcademicoPrincipal]) REFERENCES [dbo].[MaterialAcademico] ([Id]),
    CONSTRAINT [FK_MaterialAcademicoRelacionado_MaterialAcademico1] FOREIGN KEY ([Id_MAterialAcademicoRelacion]) REFERENCES [dbo].[MaterialAcademico] ([Id])
);

