CREATE TABLE [dbo].[Pais] (
    [Id]          INT          IDENTITY (1, 1) NOT NULL,
    [Descripcion] VARCHAR (50) NOT NULL,
    [Id_Region]   INT          NOT NULL,
    [ts]          ROWVERSION   NOT NULL,
    CONSTRAINT [PK_Pais] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_Pais_Region] FOREIGN KEY ([Id_Region]) REFERENCES [dbo].[Region] ([Id])
);

