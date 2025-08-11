CREATE PROCEDURE [dbo].[MaterialAcademicoRelacionado_save_sp]
        @idMatarialPrincipal INT ,
        @idsMaterialesRelacionados VARCHAR(MAX)
AS 
        DELETE  MaterialAcademicoRelacionado
        WHERE   MaterialAcademicoRelacionado.Id_MaterialAcademicoPrincipal = @idMatarialPrincipal
                AND NOT EXISTS ( SELECT *
                                 FROM   dbo.function_string_to_table(@idsMaterialesRelacionados, '|')
                                 WHERE  data = MaterialAcademicoRelacionado.Id_MAterialAcademicoRelacion )


        INSERT  INTO MaterialAcademicoRelacionado
                SELECT  @idMatarialPrincipal ,
                        CAST(data AS INT)
                FROM    dbo.function_string_to_table(@idsMaterialesRelacionados,
                                                     '|') d
                WHERE   NOT EXISTS ( SELECT     *
                                     FROM       MaterialAcademicoRelacionado
                                     WHERE      Id_MaterialAcademicoPrincipal = @idMatarialPrincipal
                                                AND data = Id_MAterialAcademicoRelacion )
