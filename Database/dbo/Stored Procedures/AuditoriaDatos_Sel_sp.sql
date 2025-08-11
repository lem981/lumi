CREATE PROCEDURE [dbo].[AuditoriaDatos_Sel_sp]
@idObjeto int, @idDatoNegocio int, @fecha datetime
AS

select Propiedad, valorAnterior, valorNuevo
from auditoriaNegocio au
inner join objeto ob on au.id_objeto = ob.id
where id_objeto = @idObjeto and id_datoNegocio = @idDatoNegocio and fecha = @fecha
order by Propiedad
