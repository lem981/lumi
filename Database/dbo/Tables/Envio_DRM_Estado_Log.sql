CREATE TABLE [dbo].[Envio_DRM_Estado_Log] (
    [IdEstadoLog]   INT           IDENTITY (1, 1) NOT NULL,
    [IdEnvio]       INT           NOT NULL,
    [IdEstadoNuevo] INT           NOT NULL,
    [IdEstadoViejo] INT           NOT NULL,
    [Usuario]       VARCHAR (200) NOT NULL,
    [Fecha]         DATETIME      NOT NULL,
    CONSTRAINT [Envio_DRM_Estado_Log_PK] PRIMARY KEY CLUSTERED ([IdEstadoLog] ASC)
);

