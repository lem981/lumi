CREATE TABLE [dbo].[FuenteContexto] (
    [Id]          INT          IDENTITY (1, 1) NOT NULL,
    [Descripcion] VARCHAR (50) NOT NULL,
    [ts]          ROWVERSION   NOT NULL,
    CONSTRAINT [PK_FuenteContexto] PRIMARY KEY CLUSTERED ([Id] ASC)
);

