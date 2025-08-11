CREATE PROCEDURE [dbo].[Pais_Get_sp] @iId INT
AS 
        SELECT  Id ,
                Descripcion ,
                Id_Region ,
                ts
        FROM    Pais
        WHERE   Id = @iId
