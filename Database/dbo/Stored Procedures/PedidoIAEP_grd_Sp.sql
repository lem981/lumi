
CREATE PROCEDURE [dbo].[PedidoIAEP_grd_Sp]
@fechaDesde		DATETIME,
@fechaHasta		DATETIME,
@idEstado		INT,
@isfacturado	BIT,
@idUsuario		INT,
@idTipoUsuario	INT
AS

SELECT
	P.Id,
	convert(varchar, Fecha, 103) Fecha,
	tu.Descripcion TipoUsuario,
	uIAE.Usuario_Apellido + ' ' + uIAE.Usuario_Nombre Usuario,
	ep.Descripcion Estado,
	Facturado,
	P.NroFactura
FROM PedidoIAEPublishing P
inner join UsuarioIAEPublishing uIAE ON P.Id_UsuarioIAEP = uIAE.Usuario_ID
inner join TipoUsuario tu ON uIAE.Id_TipoUsuario = tu.Id
inner join EstadoPedido ep ON P.Id_EstadoPedido = ep.Id
WHERE P.Fecha BETWEEN @fechaDesde AND @fechaHasta
AND ( @idEstado = 0 OR ( P.Id_EstadoPedido = @idEstado ))
AND ( @isfacturado = 0 OR ( P.Facturado = @isfacturado ))
AND ( @idUsuario = '' OR ( P.Id_UsuarioIAEP = @idUsuario ))
AND ( @idTipoUsuario = 0 OR ( uIAE.Id_TipoUsuario = @idTipoUsuario ))
order by p.fecha desc

