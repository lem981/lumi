CREATE PROCEDURE [dbo].[Ciudad_Del_sp] @iId INT
AS 
        DELETE  Ciudad
        WHERE   Id = @iId
