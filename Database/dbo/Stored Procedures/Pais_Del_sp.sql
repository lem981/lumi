CREATE PROCEDURE [dbo].[Pais_Del_sp] @iId INT
AS 
        DELETE  Pais
        WHERE   Id = @iId
