-----------------------------------------------------------------------------------------
-- Asigna o elimina las relaciones entre material academico y areas academicas
-----------------------------------------------------------------------------------------
CREATE PROCEDURE [dbo].[MaterialAcademico_AreasAcademicas_Ins_sp]
        @idMaterialAcademico INT ,
        @idsAreasAcademicas VARCHAR(8000)
AS 
        BEGIN TRANSACTION
-----------------------------------------------------------------------------------------
-- Elimino las areas academicas que se eliminaron del material
-----------------------------------------------------------------------------------------
        DELETE  MaterialAcademico_AreaAcademica
        WHERE   id_materialAcademico = @idMaterialAcademico
                AND NOT EXISTS ( SELECT *
                                 FROM   dbo.function_string_to_table(@idsAreasAcademicas, ',')
                                 WHERE  data = MaterialAcademico_AreaAcademica.Id_AreaAcademica )

-----------------------------------------------------------------------------------------
-- inserto las areas academicas que se insertaron del material
-----------------------------------------------------------------------------------------
        INSERT  INTO MaterialAcademico_AreaAcademica
                SELECT  @idMaterialAcademico ,
                        data
                FROM    dbo.function_string_to_table(@idsAreasAcademicas, ',')
                WHERE   NOT EXISTS ( SELECT     *
                                     FROM       MaterialAcademico_AreaAcademica
                                     WHERE      id_materialAcademico = @idMaterialAcademico
                                                AND data = MaterialAcademico_AreaAcademica.Id_AreaAcademica )

        IF ( @@ERROR > 0 ) 
                ROLLBACK TRANSACTION

        COMMIT TRANSACTION
