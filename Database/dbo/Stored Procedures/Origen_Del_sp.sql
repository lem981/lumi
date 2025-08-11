CREATE PROCEDURE [dbo].[Origen_Del_sp] @iId INT
AS 
        DELETE  Origen
        WHERE   Id = @iId
