CREATE TABLE [dbo].[Mencion] (
    [Id]            INT          IDENTITY (1, 1) NOT NULL,
    [Descripcion]   VARCHAR (50) NOT NULL,
    [FirmaContrato] BIT          NOT NULL,
    [ts]            ROWVERSION   NOT NULL,
    [Orden]         INT          NOT NULL,
    CONSTRAINT [PK_Mencion] PRIMARY KEY CLUSTERED ([Id] ASC)
);

