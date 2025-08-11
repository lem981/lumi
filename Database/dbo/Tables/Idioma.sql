CREATE TABLE [dbo].[Idioma] (
    [Id]               INT          IDENTITY (1, 1) NOT NULL,
    [DescripcionCorta] VARCHAR (2)  NOT NULL,
    [Descripcion]      VARCHAR (50) NOT NULL,
    [ts]               ROWVERSION   NOT NULL,
    CONSTRAINT [PK_Idioma] PRIMARY KEY CLUSTERED ([Id] ASC)
);

