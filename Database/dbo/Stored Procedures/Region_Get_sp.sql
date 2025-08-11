CREATE PROCEDURE [dbo].[Region_Get_sp] @iId INT
AS 
        SELECT  Id ,
                Descripcion ,
                ts
        FROM    Region
        WHERE   Id = @iId
