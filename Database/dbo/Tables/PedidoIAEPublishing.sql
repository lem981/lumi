CREATE TABLE [dbo].[PedidoIAEPublishing] (
    [Id]                INT           IDENTITY (1, 1) NOT NULL,
    [Id_UsuarioIAEP]    INT           NOT NULL,
    [Fecha]             DATETIME      NOT NULL,
    [Id_EstadoPedido]   INT           NOT NULL,
    [Id_TipoPago]       INT           NOT NULL,
    [MontoTotalUSD]     MONEY         NOT NULL,
    [MontoTotalPesos]   MONEY         NOT NULL,
    [CodigoTranzaccion] VARCHAR (500) NULL,
    [MensajeErrorPago]  VARCHAR (MAX) NULL,
    [Facturado]         BIT           NOT NULL,
    [NroFactura]        VARCHAR (200) NULL,
    CONSTRAINT [PK__PedidoIAEPublish__5D60DB10] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_PEDIDOIAEPUBLISHING_ESTADOPEDIDO] FOREIGN KEY ([Id_EstadoPedido]) REFERENCES [dbo].[EstadoPedido] ([Id]),
    CONSTRAINT [FK_PEDIDOIAEPUBLISHING_TIPOPAGO] FOREIGN KEY ([Id_TipoPago]) REFERENCES [dbo].[TipoPago] ([Id]),
    CONSTRAINT [FK_PEDIDOIAEPUBLISHING_USUARIOIAEP] FOREIGN KEY ([Id_UsuarioIAEP]) REFERENCES [dbo].[UsuarioIAEPublishing] ([Usuario_ID])
);

