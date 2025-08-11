CREATE TABLE [dbo].[Ciudad] (
    [Id]          INT          IDENTITY (1, 1) NOT NULL,
    [Descripcion] VARCHAR (50) NOT NULL,
    [Id_Pais]     INT          NOT NULL,
    [ts]          ROWVERSION   NOT NULL,
    CONSTRAINT [PK_Ciudad] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_Ciudad_Pais] FOREIGN KEY ([Id_Pais]) REFERENCES [dbo].[Pais] ([Id])
);

