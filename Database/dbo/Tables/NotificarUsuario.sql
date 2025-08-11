CREATE TABLE [dbo].[NotificarUsuario] (
    [Id]         INT      IDENTITY (1, 1) NOT NULL,
    [Id_Usuario] INT      NOT NULL,
    [Enviado]    BIT      NULL,
    [FechaEnvio] DATETIME NULL,
    CONSTRAINT [PK__NotificarUsuario__740F363E] PRIMARY KEY CLUSTERED ([Id] ASC)
);

