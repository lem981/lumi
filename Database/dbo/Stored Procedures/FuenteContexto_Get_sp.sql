CREATE PROCEDURE [dbo].[FuenteContexto_Get_sp] @iId INT
AS 
        SELECT  Id ,
                Descripcion ,
                ts
        FROM    FuenteContexto
        WHERE   Id = @iId
