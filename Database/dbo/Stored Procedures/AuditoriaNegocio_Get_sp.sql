CREATE PROCEDURE [dbo].[AuditoriaNegocio_Get_sp]
@iId int 

AS

select
	Id,
	Id_Objeto,
	Id_DatoNegocio,
	Propiedad,
	Estado,
	Fecha,
	UsuarioNT,
	UsuarioNombre,
	ValorAnterior,
	ValorAnterior,
	ValorNuevo,
	ValorNuevo
from AuditoriaNegocio
where
	Id = @iId
