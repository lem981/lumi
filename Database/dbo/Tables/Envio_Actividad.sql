CREATE TABLE [dbo].[Envio_Actividad] (
    [IdActividad] INT           IDENTITY (1, 1) NOT NULL,
    [IdBloque]    INT           NOT NULL,
    [IdEnvio]     INT           NOT NULL,
    [IdSiplac]    INT           NULL,
    [Horario]     VARCHAR (20)  NULL,
    [Titulo]      VARCHAR (255) NULL,
    [FechaAlta]   DATETIME      NULL,
    CONSTRAINT [Envio_Actividad_PK] PRIMARY KEY CLUSTERED ([IdActividad] ASC, [IdBloque] ASC, [IdEnvio] ASC),
    CONSTRAINT [Envio_Bloque_Envio_Actividad_FK1] FOREIGN KEY ([IdBloque], [IdEnvio]) REFERENCES [dbo].[Envio_Bloque] ([IdBloque], [IdEnvio])
);

