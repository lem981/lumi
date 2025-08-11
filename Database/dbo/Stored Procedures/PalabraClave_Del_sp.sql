CREATE PROCEDURE [dbo].[PalabraClave_Del_sp] @iId INT
AS 
        DELETE  PalabraClave
        WHERE   Id = @iId
