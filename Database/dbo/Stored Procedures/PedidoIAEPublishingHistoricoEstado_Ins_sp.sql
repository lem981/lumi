
CREATE PROCEDURE dbo.PedidoIAEPublishingHistoricoEstado_Ins_sp  
  @iId_PedidoIAEPublishing int,  
  @iId_EstadoPedido int,  
  @vsUsuario varchar (50),  
  @dtFecha datetime 
AS
INSERT INTO PedidoIAEPublishingHistoricoEstado
(
	Id_PedidoIAEPublishing,
	Id_EstadoPedido,
	Usuario,
	Fecha
)
VALUES
(
	@iId_PedidoIAEPublishing,
	@iId_EstadoPedido,
	@vsUsuario,
	@dtFecha
)

