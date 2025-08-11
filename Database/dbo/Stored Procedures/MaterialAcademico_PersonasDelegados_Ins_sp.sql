CREATE PROCEDURE [dbo].[MaterialAcademico_PersonasDelegados_Ins_sp]
        @idMaterialAcademico INT ,
        @idsDelegados VARCHAR(8000)
AS 
        BEGIN TRANSACTION

-----------------------------------------------------------------------------------------
-- Elimino los delegados desasignados
-----------------------------------------------------------------------------------------
        DELETE  MaterialAcademico_PersonasDelegados
        WHERE   MaterialAcademico_PersonasDelegados.Id_MaterialAcademico = @idMaterialAcademico
                AND NOT EXISTS ( SELECT *
                                 FROM   function_string_to_table(@idsDelegados, ',')
                                 WHERE  data = MaterialAcademico_PersonasDelegados.Id_Persona )

-----------------------------------------------------------------------------------------
-- Inserto los delegados asignados
-----------------------------------------------------------------------------------------
        INSERT  INTO MaterialAcademico_PersonasDelegados
                SELECT  data ,
                        @idMaterialAcademico
                FROM    function_string_to_table(@idsDelegados, ',')
                WHERE   NOT EXISTS ( SELECT     *
                                     FROM       MaterialAcademico_PersonasDelegados
                                     WHERE      MaterialAcademico_PersonasDelegados.Id_MaterialAcademico = @idMaterialAcademico
                                                AND MaterialAcademico_PersonasDelegados.Id_Persona = data )

        IF ( @@ERROR > 0 ) 
                ROLLBACK TRANSACTION
    
        COMMIT TRANSACTION
