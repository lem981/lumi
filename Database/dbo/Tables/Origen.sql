CREATE TABLE [dbo].[Origen] (
    [Id]               INT           NOT NULL,
    [TieneConvenio]    BIT           NOT NULL,
    [Descripcion]      VARCHAR (100) NOT NULL,
    [DescripcionCorta] VARCHAR (50)  NOT NULL,
    [ts]               ROWVERSION    NOT NULL,
    CONSTRAINT [PK_OrigenEscuelaNegocio] PRIMARY KEY CLUSTERED ([Id] ASC)
);

