CREATE PROCEDURE [dbo].[Mencion_Del_sp] @iId INT
AS 
        DELETE  Mencion
        WHERE   Id = @iId
