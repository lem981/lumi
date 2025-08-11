CREATE TABLE [dbo].[Envio_Log_Descargas] (
    [IdLog]          INT           IDENTITY (1, 1) NOT NULL,
    [IdEnvio]        INT           NOT NULL,
    [IdPrograma]     INT           NULL,
    [IdModulo]       INT           NULL,
    [FechaBloque]    DATETIME      NULL,
    [FechaGrilla]    DATETIME      NULL,
    [IdBloque]       INT           NULL,
    [IdMaterial]     INT           NULL,
    [FechaDescarga]  DATETIME      NOT NULL,
    [Usuario]        VARCHAR (100) NULL,
    [VersionCarpeta] INT           NOT NULL,
    CONSTRAINT [PK_Envio_Log_Descargas] PRIMARY KEY CLUSTERED ([IdLog] ASC)
);

