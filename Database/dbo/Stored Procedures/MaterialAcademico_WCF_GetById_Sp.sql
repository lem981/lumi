CREATE PROCEDURE [dbo].[MaterialAcademico_WCF_GetById_Sp] @Id INT
AS --------------------------------------------------------------------------------------------------
-- Retorno los datos del material Academico para el Servicio de MaterialAcademico_WCF
--------------------------------------------------------------------------------------------------
        SELECT  Ma.UNIDCasoteca Unid,
                Ma.Codigo,
                Ma.Titulo,
                Tm.Descripcion Tipo,
                O.Descripcion Origen,
                E.Descripcion Estado,
                Ma.ISBN,
                YEAR(Ma.FechaCatalogacionCopyright) Fecha_Publicacion,
                I.Descripcion Idioma,
                Ma.NroPaginas,
                Ma.FechaRevisionActualizacion Fecha_Actualizacion,
                Ma.Codigo Codigo_Origen,
                R.Descripcion Region,
                Ma.FechaUltimaModificacion Fecha_Ultima_Modificacion,
				Ma.MaterialProvisorio,
				Ma.FechaVto,
				Ma.Activo
        FROM    materialAcademico Ma
                INNER JOIN TipoMaterial Tm
					ON Ma.id_TipoMaterial = Tm.id
                LEFT JOIN Estado E
					ON Ma.id_estado = E.id
                INNER JOIN Idioma I
					ON Ma.id_Idioma = I.id
                INNER JOIN Origen O
					ON Ma.id_Origen = O.id
                LEFT JOIN Region R
					ON Ma.id_Region = R.id
        WHERE   Ma.id = @ID

--------------------------------------------------------------------------------------------------
-- Retorno las areas academicos relacionadas el MA para el Servicio de MaterialAcademico_WCF
--------------------------------------------------------------------------------------------------
        SELECT  AA.*
        FROM    MaterialAcademico_AreaAcademica MAAC
                INNER JOIN AreaAcademica AA
                ON MAAC.id_AreaAcademica = AA.id
        WHERE   MAAC.id_MaterialAcademico = @id

--------------------------------------------------------------------------------------------------
-- Retorno las Personal relacionadas el MA para el Servicio de MaterialAcademico_WCF
--------------------------------------------------------------------------------------------------
        SELECT  P.*
        FROM    MaterialAcademico_Mencion MAM
                INNER JOIN Persona P
                ON MAM.id_Persona = P.id
                INNER JOIN Mencion M
                ON MAM.id_Mencion = M.id
        WHERE   MAM.id_MaterialAcademico = @Id
                AND M.descripcion = 'Autor'
