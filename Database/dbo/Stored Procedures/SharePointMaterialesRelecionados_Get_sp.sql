CREATE PROCEDURE [dbo].[SharePointMaterialesRelecionados_Get_sp]
@idTMTeachingNote int, 
@isIngles bit,
@idMencionAutor int, 
@idMaterialAcademicoPadre int,
@idEstado int,
@Activo bit

/*
set @idTMTeachingNote =9 
set @isIngles = 0
set @idMencionAutor = 1
set @idMaterialAcademicoPadre = 90228
set @idEstado = 5
set  @Activo = 1
*/

AS

SELECT MA.Id,TM.Descripcion TipoMaterial ,MA.Codigo, MA.ISBN ,MA.Titulo ,
MA.Version, MA.FechaCreacion FechaVersion, 
isnull(E.Descripcion,'Sin Estado') Estado, 
case when MA.Activo = 1 then 'Sí' else 'No' end Activo,
case when count(TN.idTeachingNoteRelacionado)>0 then 1 else 0 end isTeachingNote, 
MA.Abstract,
year(Ma.FechaCatalogacionCopyright) FechaPublicacion,
MA.Foto Imagen,MA.URL, MA.NroPaginas, 
	(select  replace(replace( replace(replace((select 
												case when @isIngles = 0 then DescripcionExterna 
												else DescripcionExtIngles end as DescripcionExterna	 
												from materialAcademico_areaAcademica mac
												inner join areaAcademica ac on mac.id_areaAcademica = ac.id
												where id_materialAcademico = Ma.id
												for xml path),'<DescripcionExterna>',''),'</row>',''),'<row>',''),'</DescripcionExterna>',', ') as aaDescripcion
												) Areas,
	(select  replace(replace( replace(replace((select 
												p.apellidos + ', ' + p.PrimerNombre + ' ' + p.SegundoNombre Autor
												from materialAcademico_Mencion mam
												inner join Persona p on mam.id_Persona = p.id
												where id_materialAcademico = Ma.id
												and id_mencion = @idMencionAutor
												ORDER BY Orden ASC
												for xml path),'<Autor>',''),'</row>',''),'<row>',''),'</Autor>','; ')) Autores, 
	MA.Alfabetizacion,
	tm.id id_TipoMaterial,
	idTeachingNoteRelacionado
	FROM MaterialAcademicoRelacionado marel with(NoLock)
	inner join MaterialAcademico MA on marel.id_MaterialAcademicoRelacion = ma.id
									and marel.id_materialAcademicoPrincipal = @idMaterialAcademicoPadre
	LEFT JOIN MaterialAcademico_AreaAcademica MAA ON MA.Id = MAA.Id_MaterialAcademico
	LEFT JOIN AreaAcademica AA ON MAA.Id_AreaAcademica = AA.Id
	LEFT JOIN TipoMaterial TM ON MA.Id_TipoMaterial = TM.Id
	LEFT JOIN Origen O ON MA.Id_Origen = O.Id
	LEFT JOIN Idioma IDI ON MA.Id_Idioma = IDI.Id
	LEFT JOIN Industria IND ON MA.Id_Industria = IND.Id
	LEFT JOIN MaterialAcademico_mencion MAM ON MA.Id = MAM.Id_MaterialAcademico
	LEFT JOIN Estado E ON MA.id_Estado = E.id
	LEFT JOIN Persona P ON P.Id = MAM.Id_Persona
	LEFT JOIN (select id_MaterialAcademicoPrincipal id, id_TipoMaterial idTM,max(_ma.id) idTeachingNoteRelacionado
				from MaterialAcademicoRelacionado MAR
				inner join MaterialAcademico _Ma on MAR.id_MaterialAcademicoRelacion = _ma.id				
				where id_tipoMaterial = @idTMTeachingNote
				group by id_MaterialAcademicoPrincipal, id_tipoMaterial
				) TN
				on Tn.id = Ma.id 	
	WHERE E.id = @idEstado	AND MA.Activo = @Activo	
	and TM.id <> @idTMTeachingNote
	and MA.Comercializable = 1
										
	GROUP BY MA.Id,TM.Descripcion,MA.Codigo,MA.ISBN,MA.Titulo,MA.Version, MA.FechaCreacion,E.Descripcion, MA.Activo,
	MA.Abstract,Ma.FechaCatalogacionCopyright,MA.Foto,MA.URL,MA.NroPaginas,MA.Alfabetizacion,tm.id,idTeachingNoteRelacionado
