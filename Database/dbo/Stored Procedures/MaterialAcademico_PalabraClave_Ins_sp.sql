CREATE PROCEDURE [dbo].[MaterialAcademico_PalabraClave_Ins_sp]
        @IdMaterialAcademico INT ,
        @idsPalabraClave VARCHAR(8000)
AS 
        BEGIN TRANSACTION
---------------------------------------------------------------------------------------------------------
-- Elimino las palabras claves desasignadas
---------------------------------------------------------------------------------------------------------
        DELETE  MaterialAcademico_PalabraClave
        WHERE   id_MaterialAcademico = @IdMaterialAcademico
                AND NOT EXISTS ( SELECT *
                                 FROM   dbo.function_string_to_table(@idsPalabraClave, ',')
                                 WHERE  data = MaterialAcademico_PalabraClave.Id_PalabraClave )

---------------------------------------------------------------------------------------------------------
-- Insert las palabras claves asignadas
---------------------------------------------------------------------------------------------------------
        INSERT  INTO MaterialAcademico_PalabraClave
                SELECT  @IdMaterialAcademico ,
                        P.data
                FROM    dbo.function_string_to_table(@idsPalabraClave, ',') P
                WHERE   NOT EXISTS ( SELECT     *
                                     FROM       PalabraClave PC
                                                INNER JOIN MaterialAcademico_PalabraClave MAPC
                                                ON PC.id = MAPC.Id_PalabraClave
                                     WHERE      MAPC.id_MaterialAcademico = @IdMaterialAcademico
                                                AND P.data = PC.id )

        IF ( @@ERROR > 0 ) 
                ROLLBACK TRANSACTION
    
        COMMIT TRANSACTION
