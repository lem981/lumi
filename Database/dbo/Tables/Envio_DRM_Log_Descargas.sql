CREATE TABLE [dbo].[Envio_DRM_Log_Descargas] (
    [IdLog]         INT           IDENTITY (1, 1) NOT NULL,
    [IdEnvio]       INT           NOT NULL,
    [FechaGrilla]   DATETIME      NULL,
    [IdMaterial]    INT           NULL,
    [FechaDescarga] DATETIME      NOT NULL,
    [Usuario]       VARCHAR (100) NULL,
    CONSTRAINT [PK_Envio_DRM_Log_Descargas] PRIMARY KEY CLUSTERED ([IdLog] ASC)
);

