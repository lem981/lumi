CREATE PROCEDURE [dbo].[GrupoAcademico_Del_sp] @iId INT
AS 
        DELETE  GrupoAcademico
        WHERE   Id = @iId
