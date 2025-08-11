CREATE TABLE [dbo].[Envio_GestionDeCambio] (
    [IdGestionDeCambio] INT      IDENTITY (1, 1) NOT NULL,
    [IdEnvio]           INT      NOT NULL,
    [IdSiplac]          INT      NULL,
    [Procesada]         BIT      NOT NULL,
    [Fecha]             DATETIME NULL,
    [IdBloqueSiplac]    INT      NULL,
    [TipoGC]            INT      NULL,
    CONSTRAINT [Envio_GestionDeCambio_PK] PRIMARY KEY CLUSTERED ([IdGestionDeCambio] ASC, [IdEnvio] ASC)
);

