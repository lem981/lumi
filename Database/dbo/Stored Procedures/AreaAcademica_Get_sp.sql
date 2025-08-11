CREATE PROCEDURE [dbo].[AreaAcademica_Get_sp] @iId INT
AS 
        SELECT  *
        FROM    AreaAcademica
        WHERE   Id = @iId
