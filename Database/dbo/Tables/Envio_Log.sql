CREATE TABLE [dbo].[Envio_Log] (
    [NombreUsuario]   VARCHAR (50) NOT NULL,
    [IdEnvio]         INT          NOT NULL,
    [FechaAprobacion] DATETIME     NOT NULL,
    CONSTRAINT [Envio_Log_PK] PRIMARY KEY CLUSTERED ([NombreUsuario] ASC, [IdEnvio] ASC)
);

