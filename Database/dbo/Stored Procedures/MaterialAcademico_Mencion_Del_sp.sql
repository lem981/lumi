CREATE PROCEDURE [dbo].[MaterialAcademico_Mencion_Del_sp]
        @iId_MaterialAcademico INT ,
        @iId_Persona INT ,
        @iId_Mencion INT
AS 
        DELETE  MaterialAcademico_Mencion
        WHERE   Id_MaterialAcademico = @iId_MaterialAcademico
                AND Id_Persona = @iId_Persona
                AND Id_Mencion = @iId_Mencion
