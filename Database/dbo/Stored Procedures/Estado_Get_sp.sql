CREATE PROCEDURE [dbo].[Estado_Get_sp] @iId INT
AS 
        SELECT  Id ,
                Descripcion ,
                ts
        FROM    Estado
        WHERE   Id = @iId
