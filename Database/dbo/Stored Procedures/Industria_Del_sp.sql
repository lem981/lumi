CREATE PROCEDURE [dbo].[Industria_Del_sp] @iId INT
AS 
        DELETE  Industria
        WHERE   Id = @iId
