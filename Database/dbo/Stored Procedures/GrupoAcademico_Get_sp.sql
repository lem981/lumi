CREATE PROCEDURE [dbo].[GrupoAcademico_Get_sp] @iId INT
AS 
        SELECT  Id ,
                Descripcion ,
                ts
        FROM    GrupoAcademico
        WHERE   Id = @iId
