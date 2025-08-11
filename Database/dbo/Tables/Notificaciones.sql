CREATE TABLE [dbo].[Notificaciones] (
    [Id]                     INT              IDENTITY (1, 1) NOT NULL,
    [IdDRM]                  UNIQUEIDENTIFIER NULL,
    [FechaAlta]              DATETIME         NOT NULL,
    [FechaEnvio]             DATETIME         NULL,
    [Enviado]                BIT              NULL,
    [email_RecuperoPassword] VARCHAR (MAX)    NULL,
    [ActualizarOPN]          BIT              NULL,
    CONSTRAINT [PK__Notificaciones__2F650636] PRIMARY KEY CLUSTERED ([Id] ASC)
);

