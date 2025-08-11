CREATE TABLE [dbo].[Envio_Profesor] (
    [IdEnvio]       INT           NOT NULL,
    [IdActividad]   INT           NOT NULL,
    [IdBloque]      INT           NOT NULL,
    [IdProfesor]    INT           IDENTITY (1, 1) NOT NULL,
    [IdSiplac]      INT           NULL,
    [Apellido]      VARCHAR (100) NULL,
    [Nombre]        VARCHAR (100) NULL,
    [Titulo]        VARCHAR (200) NULL,
    [FechaAlta]     DATETIME      NULL,
    [Documento]     VARCHAR (50)  NULL,
    [TipoDocumento] VARCHAR (50)  NULL,
    [ADNickName]    VARCHAR (100) NULL,
    [Dedicacion]    VARCHAR (100) NULL,
    CONSTRAINT [Envio_Profesor_PK] PRIMARY KEY CLUSTERED ([IdProfesor] ASC, [IdEnvio] ASC, [IdBloque] ASC, [IdActividad] ASC),
    CONSTRAINT [Envio_Actividad_Envio_Profesor_FK1] FOREIGN KEY ([IdActividad], [IdBloque], [IdEnvio]) REFERENCES [dbo].[Envio_Actividad] ([IdActividad], [IdBloque], [IdEnvio])
);

