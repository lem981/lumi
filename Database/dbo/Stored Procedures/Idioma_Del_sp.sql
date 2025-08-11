CREATE PROCEDURE [dbo].[Idioma_Del_sp] @iId INT
AS 
        DELETE  Idioma
        WHERE   Id = @iId
