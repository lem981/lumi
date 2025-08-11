CREATE TABLE [dbo].[PalabraClave] (
    [Id]          INT           IDENTITY (1, 1) NOT NULL,
    [Descripcion] VARCHAR (100) NOT NULL,
    [ts]          ROWVERSION    NOT NULL,
    CONSTRAINT [PK_TemaAcademico] PRIMARY KEY CLUSTERED ([Id] ASC)
);

