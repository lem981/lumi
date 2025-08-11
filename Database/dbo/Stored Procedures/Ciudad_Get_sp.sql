CREATE PROCEDURE [dbo].[Ciudad_Get_sp] @iId INT
AS 
        SELECT  Id ,
                Descripcion ,
                Id_Pais ,
                ts
        FROM    Ciudad
        WHERE   Id = @iId
