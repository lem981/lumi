CREATE TABLE [dbo].[Envio_DRM_Log_Error] (
    [Id]            INT           IDENTITY (1, 1) NOT NULL,
    [Fecha]         DATETIME      NOT NULL,
    [MensajeError]  VARCHAR (MAX) NOT NULL,
    [StackTrace]    VARCHAR (MAX) NOT NULL,
    [TipoExcepcion] INT           NOT NULL,
    [Mail]          VARCHAR (200) NULL,
    [UserName]      VARCHAR (50)  NULL,
    [IdEnvio]       INT           NULL,
    CONSTRAINT [PK_Enviodr_Log_Error] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_Envio_DRM_Log_Error_Envio_TipoExcepcion] FOREIGN KEY ([TipoExcepcion]) REFERENCES [dbo].[Envio_DRM_TipoExcepcion] ([Id])
);

