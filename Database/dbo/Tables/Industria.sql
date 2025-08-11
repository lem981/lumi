CREATE TABLE [dbo].[Industria] (
    [Id]                  INT           IDENTITY (1, 1) NOT NULL,
    [Codigo]              VARCHAR (50)  NOT NULL,
    [Descripcion]         VARCHAR (100) NOT NULL,
    [Id_SectorEspecifico] INT           NOT NULL,
    [ts]                  ROWVERSION    NOT NULL,
    CONSTRAINT [PK_Industria] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_Industria_SectorEspecifico] FOREIGN KEY ([Id_SectorEspecifico]) REFERENCES [dbo].[SectorEspecifico] ([Id])
);

