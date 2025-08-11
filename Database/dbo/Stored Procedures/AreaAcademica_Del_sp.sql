CREATE PROCEDURE [dbo].[AreaAcademica_Del_sp] @iId INT
AS 
        DELETE  AreaAcademica
        WHERE   Id = @iId
