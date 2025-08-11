CREATE PROCEDURE [dbo].[MaterialAcademico_GrupoAcademico_Ins_sp]
        @idMaterialAcademico INT ,
        @idsGruposAcademicos VARCHAR(8000)
AS 
        BEGIN TRANSACTION

------------------------------------------------------------------------------------
-- Eliminino los grupos academicos desasignados
------------------------------------------------------------------------------------
        DELETE  MaterialAcademico_GrupoAcademico
        WHERE   MaterialAcademico_GrupoAcademico.Id_MaterialAcademico = @idMaterialAcademico
                AND NOT EXISTS ( SELECT *
                                 FROM   function_string_to_table(@idsGruposAcademicos, ',')
                                 WHERE  data = MaterialAcademico_GrupoAcademico.Id_GrupoAcademico )

------------------------------------------------------------------------------------
-- Inserto los grupos academicos asignados
------------------------------------------------------------------------------------
        INSERT  INTO MaterialAcademico_GrupoAcademico
                SELECT  @idMaterialAcademico ,
                        data
                FROM    function_string_to_table(@idsGruposAcademicos, ',')
                WHERE   NOT EXISTS ( SELECT     *
                                     FROM       MaterialAcademico_GrupoAcademico
                                     WHERE      MaterialAcademico_GrupoAcademico.Id_MaterialAcademico = @idMaterialAcademico
                                                AND MaterialAcademico_GrupoAcademico.Id_GrupoAcademico = data )

        IF ( @@ERROR > 0 ) 
                ROLLBACK TRANSACTION
    
        COMMIT TRANSACTION
