CREATE PROCEDURE [dbo].[MaterialAcademico_Del_sp] @iId INT
AS 
        DELETE  MaterialAcademico
        WHERE   Id = @iId
