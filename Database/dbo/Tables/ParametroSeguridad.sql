CREATE TABLE [dbo].[ParametroSeguridad] (
    [ParametroSeguridad_Id]                         SMALLINT IDENTITY (1, 1) NOT NULL,
    [ParametroSeguridad_PasswordLongMinima]         SMALLINT NOT NULL,
    [ParametroSeguridad_CantReintentos]             SMALLINT NOT NULL,
    [ParametroSeguridad_PasswordExpiracion]         INT      NOT NULL,
    [ParametroSeguridad_HistoriaPasswordAnteriores] SMALLINT NOT NULL,
    CONSTRAINT [PK__ParametroSegurid__4C364F0E] PRIMARY KEY NONCLUSTERED ([ParametroSeguridad_Id] ASC)
);

