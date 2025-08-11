CREATE PROCEDURE [dbo].[AuditoriaCabecera_Sel_sp]
@idObjeto int, @idMaterial int, @fecha datetime , @userName varchar(max)
AS
select ob.Objeto_Nombre + ' ' + ma.codigo as objeto_Nombre  ,id_DatoNegocio, fecha, usuarioNombre, id_objeto from auditoriaNegocio au
inner join objeto ob on au.id_objeto = ob.id
inner join materialAcademico ma on ma.id = au.id_datoNegocio
where id_objeto = @idObjeto and au.id_Datonegocio = @idMaterial
and (year(@fecha)=1900 or ( year(fecha) = year(@Fecha) and month(fecha)=month(@Fecha) and day(fecha)=day(@fecha)))
and ( @userName = ' ' or ( usuarioNombre like '%' + @userName + '%' ))
group by ob.Objeto_Nombre,id_DatoNegocio, ma.codigo, fecha, usuarioNombre, id_objeto
order by fecha, ma.codigo
