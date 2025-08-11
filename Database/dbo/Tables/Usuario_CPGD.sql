CREATE TABLE [dbo].[Usuario_CPGD] (
    [Id]       INT           IDENTITY (1, 1) NOT NULL,
    [Nombre]   VARCHAR (100) NOT NULL,
    [Apellido] VARCHAR (100) NOT NULL,
    [Loggin]   VARCHAR (100) NOT NULL,
    [Programa] VARCHAR (100) NOT NULL,
    [Anio]     INT           NOT NULL,
    [Email]    VARCHAR (500) NOT NULL,
    CONSTRAINT [PK__Usuario_CPGD__63D8CE75] PRIMARY KEY CLUSTERED ([Id] ASC)
);

