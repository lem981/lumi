CREATE TABLE [dbo].[ModuloMaterialExtracurricular] (
    [Id]         INT IDENTITY (1, 1) NOT NULL,
    [IdPrograma] INT NOT NULL,
    CONSTRAINT [PK_ModuloMaterialExtracurricular] PRIMARY KEY CLUSTERED ([Id] ASC)
);

