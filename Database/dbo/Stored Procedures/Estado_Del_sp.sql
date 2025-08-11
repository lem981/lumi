CREATE PROCEDURE [dbo].[Estado_Del_sp] @iId INT
AS 
        DELETE  Estado
        WHERE   Id = @iId
