

CREATE PROCEDURE [dbo].[MaterialAcademico_SharePiont_Sel_Sp]
@idTMTeachingNote int, 
@isIngles bit,
@idMencionAutor int, 
@idMaterial int,
@idEstado int,
@Activo bit, 
@idUsuarioIAE INT

/*
set @idTMTeachingNote = 9
set @isIngles = 0
set @idMencionAutor =9
set @idMaterial = 90344
set @idEstado = 5
set @Activo = 1
*/
AS
SELECT 
	idMaterialAcademico,
	TipoMaterialDescripcion ,
	idTipoMaterial,
	areas,
	Titulo ,	
	case when len(Autores) >0 then substring(Autores,0,(len(Autores))) else Autores end Autores,												 
	imagen,
	Codigo, 
	Abstract,
	': ' + replace(case when len(palabrasClaves) >0 then substring((palabrasClaves + ' '),0,(len(palabrasClaves)))  else palabrasClaves end,'<','') palabrasClaves,		
	anioPublicacion ,
	id_idioma,
	idioma_Descripcion,
	id_industria,
	industria_descripcion,
	id_Sector,
	Sector_Descripcion,
	NroPaginas,
	id_region,
	Region_Descripcion,
	id_pais,
	pais_descripcion,
	id_ciudad,
	Ciudad_Descripcion,
	id_fuente,
	fuente_Descripcion,
	idTeachingNoteRelacionado,
	ISBN ,
	URL, 	
	Version1 as version, 
	Fecha_Version, 
	Estado,
	Activo,	 	
	Alfabetizacion,
	Origen,
	Id_Origen,
	PrecioUSD,
	PrecioPesos

FROM (
	SELECT 
	MA.Id idMaterialAcademico,
	TM.Descripcion TipoMaterialDescripcion ,
	tm.id idTipoMaterial,
	(select  replace(replace( replace(replace((select 
												case when @isIngles = 0 then DescripcionExterna 
												else DescripcionExtIngles end as DescripcionExterna	 
												from materialAcademico_areaAcademica mac
												inner join areaAcademica ac on mac.id_areaAcademica = ac.id
												where id_materialAcademico = Ma.id
												for xml path),'<DescripcionExterna>',''),'</row>',''),'<row>',''),'</DescripcionExterna>',', ') as aaDescripcion
												) areas,
	MA.Titulo ,	
	(select  replace(replace( replace(replace((select 
												p.apellidos + ', ' + p.PrimerNombre + ' ' + p.SegundoNombre Autor
												from materialAcademico_Mencion _mam
												inner join Persona p on _mam.id_Persona = p.id
												where id_materialAcademico = Ma.id
												and id_mencion = @idMencionAutor
												ORDER BY Orden ASC
												for xml path),'<Autor>',''),'</row>',''),'<row>',''),'</Autor>',' | ')) Autores,												 
	MA.Foto imagen,
	MA.Codigo, 
	MA.Abstract,
	(select  replace(replace( replace(replace((select descripcion
												from palabraClave pc
												inner join dbo.MaterialAcademico_PalabraClave mapc on mapc.id_palabraClave = pc.id
												where id_materialAcademico = Ma.id
												for xml path),'<Descripcion>',''),'</row>',''),'row>',''),'</Descripcion>',', ') as aaDescripcion
	)palabrasClaves,
	year(Ma.FechaCatalogacionCopyright) anioPublicacion ,
	idi.id id_idioma,
	idi.descripcion idioma_Descripcion,
	ind.id id_industria,
	ind.descripcion industria_descripcion,
	se.id id_Sector,
	se.DescripcionDetallada Sector_Descripcion,
	MA.NroPaginas,
	reg.id id_region,
	reg.descripcion Region_Descripcion,
	pais.id id_pais,
	pais.descripcion pais_descripcion,
	ciudad.id id_ciudad,
	ciudad.descripcion Ciudad_Descripcion,
	fc.id id_fuente,
	fc.Descripcion fuente_Descripcion,
	idTeachingNoteRelacionado,
	MA.ISBN ,
	MA.URL, 	
	MA.Version version1, 
	MA.FechaCreacion Fecha_Version, 
	isnull(E.Descripcion,'Sin Estado') estado, 
	case when MA.Activo = 1 then 'Sí' else 'No' end Activo,	 	
	MA.Alfabetizacion,
	o.Descripcion Origen,
	o.id Id_Origen,
	dbo.GetPrecioUSDMaterial(ma.id,@idUsuarioIAE) PrecioUSD,
	cast(round((dbo.GetPrecioUSDMaterial(ma.id,@idUsuarioIAE) * dbo.GetTipoCambio(getdate())),2)as decimal(18,2)) PrecioPesos
	
	FROM MaterialAcademico MA with(NoLock)
	LEFT JOIN TipoMaterial TM ON MA.Id_TipoMaterial = TM.Id
	LEFT JOIN Origen O ON MA.Id_Origen = O.Id
	LEFT JOIN Idioma IDI ON MA.Id_Idioma = IDI.Id
	LEFT JOIN Industria IND ON MA.Id_Industria = IND.Id
	LEFT JOIN Estado E ON MA.id_Estado = E.id	
	LEFT JOIN SectorEspecifico se on ind.id_sectorEspecifico = se.id
	LEFT JOIN Region reg on ma.id_region = reg.id
	LEFT JOIN pais on ma.id_pais = pais.id
	LEFT JOIN ciudad on ma.id_Ciudad = ciudad.id
	LEFT JOIN FuenteContexto fc on ma.id_fuenteContexto = fc.id
	LEFT JOIN (select id_MaterialAcademicoPrincipal id, id_TipoMaterial idTM,max(_ma.id) idTeachingNoteRelacionado
				from MaterialAcademicoRelacionado MAR
				inner join MaterialAcademico _Ma on MAR.id_MaterialAcademicoRelacion = _ma.id				
				where id_tipoMaterial = @idTMTeachingNote 
				group by id_MaterialAcademicoPrincipal, id_tipoMaterial
				) TN
				on Tn.id = Ma.id 	
				
	WHERE MA.id =@idMaterial 
	and MA.Activo = @Activo
	and MA.id_estado = @idEstado
	and MA.Comercializable = 1
)as T1
