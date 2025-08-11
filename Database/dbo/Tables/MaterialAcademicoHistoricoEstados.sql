CREATE TABLE [dbo].[MaterialAcademicoHistoricoEstados] (
    [Id_MaterialAcademico] INT           NOT NULL,
    [FechaDesde]           DATETIME      NOT NULL,
    [id_Estado]            INT           NOT NULL,
    [Observaciones]        VARCHAR (200) NULL,
    CONSTRAINT [PK_MaterialAcademicoHistoricoEstados_1] PRIMARY KEY CLUSTERED ([Id_MaterialAcademico] ASC, [FechaDesde] ASC),
    CONSTRAINT [FK_MaterialAcademicoHistoricoEstados_MaterialAcademico] FOREIGN KEY ([Id_MaterialAcademico]) REFERENCES [dbo].[MaterialAcademico] ([Id])
);

