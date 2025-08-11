CREATE TABLE [dbo].[Envio_Log_Error] (
    [Id]            INT           IDENTITY (1, 1) NOT NULL,
    [Fecha]         DATETIME      NOT NULL,
    [MensajeError]  VARCHAR (MAX) NOT NULL,
    [StackTrace]    VARCHAR (MAX) NOT NULL,
    [TipoExcepcion] INT           NOT NULL,
    [Mail]          VARCHAR (200) NULL,
    [TipoDocumento] VARCHAR (50)  NULL,
    [Documento]     VARCHAR (50)  NULL,
    [ADNickName]    VARCHAR (50)  NULL,
    [IdEnvio]       INT           NULL,
    [Programa]      VARCHAR (250) NULL,
    [Modulo]        VARCHAR (100) NULL,
    CONSTRAINT [PK_Envio_Log_Error] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_Envio_Log_Error_Envio_TipoExcepcion] FOREIGN KEY ([TipoExcepcion]) REFERENCES [dbo].[Envio_TipoExcepcion] ([Id])
);

