CREATE TABLE [dbo].[SectorEspecifico] (
    [Id]                   INT           IDENTITY (1, 1) NOT NULL,
    [DescripcionSector]    VARCHAR (100) NOT NULL,
    [DescripcionDetallada] VARCHAR (100) NOT NULL,
    [Codigo]               VARCHAR (5)   NOT NULL,
    [ts]                   ROWVERSION    NOT NULL,
    CONSTRAINT [PK_SectorEspecifico] PRIMARY KEY CLUSTERED ([Id] ASC)
);

