CREATE TABLE [dbo].[Envio_Secretaria_Notificacion] (
    [Id]         INT           IDENTITY (1, 1) NOT NULL,
    [NombreAD]   VARCHAR (100) NOT NULL,
    [IdEnvio]    INT           NOT NULL,
    [Comentario] VARCHAR (500) NULL,
    [Enviado]    BIT           NULL,
    [email]      VARCHAR (200) NOT NULL,
    [FechaAlta]  DATETIME      NOT NULL,
    [FechaEnvio] DATETIME      NULL,
    CONSTRAINT [Envio_Secretaria_Notificacion_PK] PRIMARY KEY CLUSTERED ([Id] ASC)
);

