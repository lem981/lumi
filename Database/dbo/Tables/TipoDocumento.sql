CREATE TABLE [dbo].[TipoDocumento] (
    [Id]                      INT          NOT NULL,
    [Nombre]                  VARCHAR (50) NOT NULL,
    [AcronimoActiveDirectory] VARCHAR (50) NULL,
    CONSTRAINT [PK_TipoDocumento] PRIMARY KEY CLUSTERED ([Id] ASC)
);

