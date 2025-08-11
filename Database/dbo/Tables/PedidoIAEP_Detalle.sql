CREATE TABLE [dbo].[PedidoIAEP_Detalle] (
    [Id]                     INT        IDENTITY (1, 1) NOT NULL,
    [Id_PedidoIAEPublishing] INT        NOT NULL,
    [Id_MaterialAcademico]   INT        NOT NULL,
    [CantidadImpresiones]    INT        NOT NULL,
    [FechaVencimiento]       DATETIME   NOT NULL,
    [PrecioUnitarioUSD]      MONEY      NOT NULL,
    [PrecioUnitarioPesos]    MONEY      NOT NULL,
    [RelacionDRM_Analizar]   NCHAR (10) NULL,
    CONSTRAINT [PK__PedidoIAEP_Detal__6225902D] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_PEDIDOIAE_DETALLE_PEDIDOIAEP] FOREIGN KEY ([Id_PedidoIAEPublishing]) REFERENCES [dbo].[PedidoIAEPublishing] ([Id]),
    CONSTRAINT [FK_PEDIDOIAEPUBLISHING_MATERIALACADEMICO] FOREIGN KEY ([Id_MaterialAcademico]) REFERENCES [dbo].[MaterialAcademico] ([Id]),
    CONSTRAINT [UNQ_PEDIDO_MATERIAL] UNIQUE NONCLUSTERED ([Id_PedidoIAEPublishing] ASC, [Id_MaterialAcademico] ASC)
);

