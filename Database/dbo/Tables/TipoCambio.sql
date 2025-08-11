CREATE TABLE [dbo].[TipoCambio] (
    [Id]      INT             IDENTITY (1, 1) NOT NULL,
    [Fecha]   DATETIME        NOT NULL,
    [Paridad] DECIMAL (18, 4) NOT NULL,
    [ts]      ROWVERSION      NULL,
    CONSTRAINT [PK__TipoCambio__589C25F3] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [UNQ_Fecha] UNIQUE NONCLUSTERED ([Fecha] ASC)
);

