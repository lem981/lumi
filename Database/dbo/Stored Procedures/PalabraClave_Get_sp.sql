CREATE PROCEDURE [dbo].[PalabraClave_Get_sp] @iId INT
AS 
        SELECT  Id ,
                Descripcion ,
                ts
        FROM    PalabraClave
        WHERE   Id = @iId
