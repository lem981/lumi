CREATE PROCEDURE [dbo].[AuditoriaNegocio_Sel_sp]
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
