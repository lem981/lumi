CREATE TABLE [dbo].[DecidirResultado] (
    [Id]                  INT             IDENTITY (1, 1) NOT NULL,
    [Moneda]              VARCHAR (50)    NULL,
    [ValidacionDomicilio] VARCHAR (100)   NULL,
    [FechaHora]           DATETIME        NULL,
    [CodAutorizacion]     VARCHAR (100)   NULL,
    [Cuotas]              INT             NOT NULL,
    [ValidaFechaNac]      VARCHAR (50)    NULL,
    [ValidaNroDoc]        VARCHAR (50)    NULL,
    [Titular]             VARCHAR (MAX)   NULL,
    [Monto]               DECIMAL (18, 4) NOT NULL,
    [EmailComprador]      VARCHAR (MAX)   NULL,
    [ValidaNroPuerta]     VARCHAR (50)    NULL,
    [ValidaTipoDoc]       VARCHAR (50)    NULL,
    [NroOperacion]        INT             NOT NULL,
    [Resultado]           VARCHAR (100)   NULL,
    [Tarjeta]             VARCHAR (50)    NULL,
    CONSTRAINT [PK__DecidirResultado__26CFC035] PRIMARY KEY CLUSTERED ([Id] ASC)
);

