CREATE TABLE [dbo].[Envio_ModificacionBloque] (
    [IdCambio]   INT      IDENTITY (1, 1) NOT NULL,
    [TipoCambio] INT      NOT NULL,
    [IdBloque]   INT      NOT NULL,
    [IdSiplac]   INT      NOT NULL,
    [IdEnvio]    INT      NOT NULL,
    [Fecha]      DATETIME NULL,
    CONSTRAINT [PK_Envio_ModificacionBloque] PRIMARY KEY CLUSTERED ([IdCambio] ASC)
);

