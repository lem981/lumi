CREATE TABLE [dbo].[Propiedad] (
    [Id]        INT          NOT NULL,
    [Id_Objeto] INT          NOT NULL,
    [Nombre]    VARCHAR (50) NOT NULL,
    CONSTRAINT [PK_Propiedad] PRIMARY KEY CLUSTERED ([Id] ASC)
);

