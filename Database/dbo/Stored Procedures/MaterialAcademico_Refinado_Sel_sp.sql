
CREATE PROCEDURE [dbo].[MaterialAcademico_Refinado_Sel_sp]
--declare
@idMencionAutor int,
@buscar varchar(max),
@idEstado int,
@actividad int,
@contratoCesion int ,
@resguardoTitulo int ,
@resguardoObra int ,
@idAreaAcademica int,
@idTipoMaterial int,
@idOrigen int,
@idIdioma int,
@idIndustria int,
@idPersonaAutor int,
@buscarSoloTitulo bit,
@isIngles bit,
@soloTechingNote bit,
@idTMTeachingNote int,
@isDestacado bit,
@isNovedad bit,
@permiteVisualizarEstadoNoFinales bit,
@idOwner int,
@isPublishing bit
AS 

/*
-- descomentar para testear
SET @idMencionAutor = 9 
SET @buscar =''
SET @buscarSoloTitulo =0
SET @idEstado = 5
SET @actividad = 2
SET @contratoCesion = 2
SET @resguardoTitulo = 2
SET @resguardoObra = 2
SET @idAreaAcademica =0
SET @idTipoMaterial =0
SET @idOrigen =0
SET @idIdioma =0
SET @idIndustria =0
SET @idPersonaAutor =0
SET @isIngles = 0
SET @soloTechingNote =0
SET @idTMTeachingNote =9
SET @isDestacado =0
SET @isNovedad =0
SET @permiteVisualizarEstadoNoFinales = 1
SET @idOwner = 0
SET @isPublishing = 0
*/


DECLARE @MAIDs table
	(	
    	Id int,
    	TipoMaterial varchar(max),
    	Codigo varchar(max),
    	ISBN varchar(max),
       	Titulo varchar(max),
       	Version int, 
    	FechaVersion datetime,
		Estado varchar(50),
		Activo char(2),
		isTeachingNote bit,
		Abstract varchar(max),
		FechaPublicacion int,
		Imagen varBinary(max),
		URL varchar(max),
		NroPaginas int,
		Areas varchar(max),
		Autores varchar(max),
		Alfabetizacion smallint,
		id_TipoMaterial int,
		idTeachingNoteRelacionado int
    )

--------------------------------------------------------------------------------------------------------------------
--Seteo el parametro @buscar
--------------------------------------------------------------------------------------------------------------------
SET @buscar = '%' + @buscar + '%'
IF(@permiteVisualizarEstadoNoFinales IS NULL)
BEGIN
	SET @permiteVisualizarEstadoNoFinales = 0
END 

--------------------------------------------------------------------------------------------------------------------
--Filtro Material Academico e inserto en la varialble de table
--------------------------------------------------------------------------------------------------------------------
/*AGREGO GOK */
--Si es Lumini no filtra por TN
if @isPublishing=0
 begin
	set @idTMTeachingNote =0
end


INSERT INTO @MAIDs
	SELECT MA.Id,TM.Descripcion ,MA.Codigo, MA.ISBN ,MA.Titulo ,MA.Version, MA.FechaCreacion FechaVersion, 
	isnull(E.Descripcion,'Sin Estado'), case when MA.Activo = 1 then 'Sí' else 'No' end Activo,
	case when count(TN.Id)>0 then 1 else 0 end TN, 
	MA.Abstract,
	year(Ma.FechaCatalogacionCopyright),
	MA.Foto,MA.URL, MA.NroPaginas, 
	(select  replace(replace( replace(replace((select 
												case when @isIngles = 0 then DescripcionExterna 
												else DescripcionExtIngles end as DescripcionExterna	 
												from materialAcademico_areaAcademica mac
												inner join areaAcademica ac on mac.id_areaAcademica = ac.id
												where id_materialAcademico = Ma.id
												for xml path),'<DescripcionExterna>',''),'</row>',''),'<row>',''),'</DescripcionExterna>',', ') as aaDescripcion
												),
	(select  replace(replace( replace(replace((select 
												p.apellidos + ', ' + p.PrimerNombre + ' ' + p.SegundoNombre Autor
												from materialAcademico_Mencion mam
												inner join Persona p on mam.id_Persona = p.id
												where id_materialAcademico = Ma.id
												and id_mencion = @idMencionAutor
												ORDER BY Orden ASC
												for xml path),'<Autor>',''),'</row>',''),'<row>',''),'</Autor>','; ')), 
	MA.Alfabetizacion,
	tm.id,
	idTeachingNoteRelacionado
	
	FROM MaterialAcademico MA with(NoLock)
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
				where id_tipoMaterial = @idTMTeachingNote --and @soloTechingNote = 1
				group by id_MaterialAcademicoPrincipal, id_tipoMaterial
				) TN
				on Tn.id = Ma.id 	
	
	WHERE (@buscar = '' OR (( @buscarSoloTitulo = 1 AND MA.Titulo LIKE  @buscar ) 
			OR (@buscarSoloTitulo = 0 AND(
				   MA.Codigo LIKE @buscar 
	        	OR MA.ISBN LIKE @buscar 
                OR MA.Titulo LIKE @buscar
				OR AA.DescripcionInterna LIKE @buscar 
				OR AA.DescripcionExterna LIKE @buscar
				OR AA.DescripcionExtIngles LIKE @buscar 
				OR TM.DescripcionIngles LIKE @buscar
				OR TM.Descripcion LIKE @buscar
				OR O.Descripcion LIKE @buscar
				OR IDI.Descripcion LIKE @buscar
                OR CAST(MA.Version AS varchar(100)) LIKE @buscar)
				OR P.PrimerNombre LIKE @buscar
				OR P.SegundoNombre LIKE @buscar
				OR P.Apellidos LIKE @buscar
				OR MA.Abstract LIKE @buscar
			)))
	
	AND (@idEstado = 0 OR (E.id = @idEstado) OR (E.id is null and @idEstado is null))			
	AND (@actividad =2    OR ( MA.Activo = @Actividad))
	AND (@contratoCesion = 2   OR ( MAM.ContratoFirmadoCheckPI = @contratoCesion))
	AND (@resguardoTitulo = 2  OR ( MA.ResguardoTitulo = @resguardoTitulo))
	AND (@resguardoObra = 2    OR ( MA.ResguardoObra = @resguardoObra))
	AND (@idAreaAcademica = 0  OR ( AA.id = @idAreaAcademica))
	AND (@idTipoMaterial = 0   OR ( MA.Id_TipoMaterial = @idTipoMaterial ))
	AND (@idOrigen = 0         OR ( MA.id_Origen = @idOrigen ))
	AND (@idIdioma = 0 	   OR ( MA.id_Idioma = @idIdioma ))
	AND (@idIndustria = 0 	   OR ( MA.Id_Industria = @idIndustria ))
	AND (@idPersonaAutor = 0   OR ( MAM.id_Persona = @idPersonaAutor )) 
	AND (@soloTechingNote = 0 OR (TN.id is not null )) 
	AND (@isDestacado = 0 OR ( MA.isDestacado = 1 )) 
	AND (@isNovedad = 0 OR ( MA.IsNoVedad = 1 ))
	AND (@isPublishing = 0   OR ( MA.Comercializable = 1 )) 
	AND ((MA.id_Persona_Creacion = @idOwner 
			or exists ( select * from materialAcademico_personasDelegados where id_materialAcademico = MA.id and id_persona = @idOwner ))
	 or((@permiteVisualizarEstadoNoFinales=1 OR (@permiteVisualizarEstadoNoFinales = 0 AND ((E.ID = 4 OR E.ID = 5 OR E.ID = 6))))))
	 
	-- if @isPublishing=1 
	-- begin
	--/*AGREGO GOK */AND  id_tipoMaterial != @idTMTeachingNote --sin teachingNote 
	AND  id_tipoMaterial != @idTMTeachingNote --sin teachingNote 
	--end
	
	GROUP BY MA.Id,TM.Descripcion,MA.Codigo,MA.ISBN,MA.Titulo,MA.Version, MA.FechaCreacion,E.Descripcion, MA.Activo,MA.id_estado,
	MA.Abstract,Ma.FechaCatalogacionCopyright,MA.Foto,MA.URL,MA.NroPaginas,MA.Alfabetizacion,tm.id,idTeachingNoteRelacionado
	
	


--------------------------------------------------------------------------------------------------------------------
--Retorno los datos para la grilla Materiales academicos
--------------------------------------------------------------------------------------------------------------------
SELECT * FROM @MAIDs  where (@isPublishing = 1 and (id_TipoMaterial <> @idTMTeachingNote))
or ((@soloTechingNote = 1 and idTeachingNoteRelacionado is not null) or (@soloTechingNote = 0  and idTeachingNoteRelacionado is null))


--------------------------------------------------------------------------------------------------------------------
--Retorno los datos para los filtros refinados
--------------------------------------------------------------------------------------------------------------------
--------------------------------------------------------------------------------------------------------------------
--Area Academica
--------------------------------------------------------------------------------------------------------------------
SELECT  AA.Id, case @isIngles when 0 then AA.DescripcionInterna else AA.DescripcionExtIngles end + ' (' + CAST(COUNT(MAA.Id_MaterialAcademico) as varchar(10)) + ')' Descripcion,
case when @idAreaAcademica = 0 then 0 else 1 end img
FROM MaterialAcademico_AreaAcademica MAA with(NoLock)
INNER JOIN AreaAcademica AA ON MAA.Id_AreaAcademica = AA.Id
WHERE EXISTS(SELECT * FROM @MAIDs WHERE id = MAA.Id_MaterialAcademico)
AND (@idAreaAcademica = 0  OR ( AA.id = @idAreaAcademica))
GROUP BY AA.Id, AA.DescripcionInterna, AA.DescripcionExtIngles order by AA.DescripcionInterna

--------------------------------------------------------------------------------------------------------------------
--Tipo Material
--------------------------------------------------------------------------------------------------------------------
SELECT TM.Id, case @isIngles when 0 then TM.Descripcion else TM.DescripcionIngles end + ' (' + CAST(COUNT(MA.Id) as varchar(10)) + ')' Descripcion,
case when @idTipoMaterial = 0 then 0 else 1 end img
FROM TipoMaterial TM with(NoLock)
INNER JOIN MaterialAcademico MA on TM.Id = MA.Id_TipoMaterial
WHERE EXISTS(SELECT * FROM @MAIDs WHERE id = MA.Id)
AND (@idTipoMaterial = 0   OR ( MA.Id_TipoMaterial = @idTipoMaterial ))
GROUP BY TM.Id, TM.Descripcion,TM.DescripcionIngles

--------------------------------------------------------------------------------------------------------------------
--Origen
--------------------------------------------------------------------------------------------------------------------
SELECT O.Id, O.Descripcion + ' (' + CAST(COUNT(MA.Id) as varchar(10)) + ')' Descripcion,
case when @idOrigen = 0 then 0 else 1 end img
FROM Origen O with(NoLock)
INNER JOIN MaterialAcademico MA ON O.Id = MA.Id_Origen
WHERE EXISTS(SELECT * FROM @MAIDs WHERE id = MA.Id)
AND (@idOrigen = 0         OR ( MA.id_Origen = @idOrigen ))
GROUP BY O.Id, O.Descripcion
order by (COUNT(MA.Id)) desc

--------------------------------------------------------------------------------------------------------------------
--Idioma
--------------------------------------------------------------------------------------------------------------------
SELECT Idi.Id,  Idi.Descripcion + ' (' + CAST(COUNT(MA.Id) as varchar(10)) + ')' Descripcion,
case when @idIdioma = 0 then 0 else 1 end img
FROM Idioma Idi with(NoLock)
INNER JOIN MaterialAcademico MA on Idi.Id = MA.Id_Idioma
WHERE EXISTS(SELECT * FROM @MAIDs WHERE id = MA.Id)
AND (@idIdioma = 0 	   OR ( MA.id_Idioma = @idIdioma ))
GROUP BY Idi.Id, Idi.Descripcion

--------------------------------------------------------------------------------------------------------------------
--Industria sector
--------------------------------------------------------------------------------------------------------------------
SELECT IND.Id, IND.Descripcion + ' (' + CAST(COUNT(MA.Id) as varchar(10)) + ')' Descripcion,
case when @idIndustria = 0 then 0 else 1 end img
FROM Industria IND with(NoLock)
INNER JOIN MaterialAcademico MA ON IND.Id = MA.Id_Industria
WHERE EXISTS(SELECT * FROM @MAIDs WHERE id = MA.Id)
AND (@idIndustria = 0 	   OR ( MA.Id_Industria = @idIndustria ))
GROUP BY IND.Id, IND.Descripcion

--------------------------------------------------------------------------------------------------------------------
--Autores
--------------------------------------------------------------------------------------------------------------------
SELECT P.Id, (P.Apellidos + ',  '+  P.primerNombre)  + ' (' + CAST(COUNT(MAM.Id_MaterialAcademico) as varchar(10)) + ')' Descripcion,
case when @idPersonaAutor = 0 then 0 else 1 end img
FROM Persona P with(NoLock)
INNER JOIN MaterialAcademico_mencion MAM on P.id = MAM.id_Persona
INNER JOIN Mencion M on MAM.id_mencion = M.id
WHERE M.id = @idMencionAutor
AND (@isPublishing = 0 OR ( P.id_DEAR = 1))
AND EXISTS(SELECT * FROM @MAIDs WHERE id = MAM.Id_MaterialAcademico) and 
(
(@idPersonaAutor <> 0 and P.Id=@idPersonaAutor ) or 
(@idPersonaAutor = 0 )
)

--AND (@idPersonaAutor = 0   OR ( MAM.id_Persona = @idPersonaAutor ))
GROUP BY P.Id, P.Apellidos, P.primerNombre order by  apellidos


--------------------------------------------------------------------------------------------------------------------
--Retorna la tabla para la grilla novedades
--------------------------------------------------------------------------------------------------------------------
SELECT top(10) d.* FROM @MAIDs d
INNER JOIN MATERIALACADEMICO MA ON d.ID = MA.ID
order by MA.FechaCambioEstado desc
