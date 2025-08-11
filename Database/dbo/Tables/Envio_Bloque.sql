CREATE TABLE [dbo].[Envio_Bloque] (
    [IdBloque]  INT           IDENTITY (1, 1) NOT NULL,
    [IdEnvio]   INT           NOT NULL,
    [Terminado] BIT           NOT NULL,
    [Titulo]    VARCHAR (255) NOT NULL,
    [Materia]   VARCHAR (255) NULL,
    [Area]      VARCHAR (255) NULL,
    [Turno]     INT           NULL,
    [Fecha]     DATETIME      NULL,
    [IdSiplac]  INT           NULL,
    [Horario]   VARCHAR (20)  NULL,
    [Aula]      VARCHAR (100) NULL,
    [Peso]      BIGINT        NULL,
    [Equipo] NVARCHAR(MAX) NULL, 
    [TipoBloque] VARCHAR(100) NULL, 
    CONSTRAINT [Envio_Bloque_PK] PRIMARY KEY CLUSTERED ([IdBloque] ASC, [IdEnvio] ASC),
    CONSTRAINT [Envio_Envio_Bloque_FK1] FOREIGN KEY ([IdEnvio]) REFERENCES [dbo].[Envio] ([IdEnvio])
);

