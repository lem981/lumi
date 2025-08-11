CREATE TABLE [dbo].[MaterialExtracurricularTrace] (
    [Id]         INT            IDENTITY (1, 1) NOT NULL,
    [IdPrograma] INT            NOT NULL,
    [IdModulo]   INT            NOT NULL,
    [IdEnvio]    INT            NOT NULL,
    [Nombre]     NVARCHAR (MAX) NOT NULL,
    [Path]       NVARCHAR (MAX) NOT NULL,
    CONSTRAINT [PK_MaterialExtracurricularTrace] PRIMARY KEY CLUSTERED ([Id] ASC)
);

