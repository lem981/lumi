CREATE TABLE [dbo].[PedidoIAEPublishingHistoricoEstado] (
    [id_PedidoIAEPublishing] INT          NOT NULL,
    [Id_EstadoPedido]        INT          NOT NULL,
    [Usuario]                VARCHAR (50) NULL,
    [Fecha]                  DATETIME     NULL,
    CONSTRAINT [FK_ESTADO] FOREIGN KEY ([Id_EstadoPedido]) REFERENCES [dbo].[EstadoPedido] ([Id]),
    CONSTRAINT [FK_PEDIDO_IAE_PUBLISHING] FOREIGN KEY ([id_PedidoIAEPublishing]) REFERENCES [dbo].[PedidoIAEPublishing] ([Id])
);

