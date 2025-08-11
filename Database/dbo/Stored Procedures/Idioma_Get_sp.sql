CREATE PROCEDURE [dbo].[Idioma_Get_sp] @iId INT
AS 
        SELECT  Id ,
                DescripcionCorta ,
                Descripcion ,
                ts
        FROM    Idioma
        WHERE   Id = @iId
