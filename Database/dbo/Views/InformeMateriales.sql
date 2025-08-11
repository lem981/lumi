CREATE view dbo.InformeMateriales
as
select 
p.primerNombre + ' ' + p.segundoNombre + ' ' + p.apellidos PersonaCreador,
tm.Descripcion TipoMaterial, 
ma.codigo, 
ma.titulo, 
ma.version, 
ma.FechaCreacion,
e.descripcion estado
from materialAcademico ma
inner join TipoMaterial tm on ma.id_TipoMaterial = tm.id
inner join persona p on ma.id_persona_Creacion = p.id
inner join estado e on ma.id_estado = e.id

where ma.FechaCreacion between '2011-01-06' and getdate()
and ma.activo = 1 and ma.activo = 1 and unidCasoteca is null





